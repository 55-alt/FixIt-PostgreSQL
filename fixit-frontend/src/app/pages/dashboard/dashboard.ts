import { Component, OnInit, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import { Router, RouterLink, RouterLinkActive } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { Signalement, SignalementService } from "../../services/signalement";
import { AuthService, Utilisateur } from "../../services/auth";
import {
  NotificationItem,
  NotificationService,
} from "../../services/notification";

@Component({
  selector: "app-dashboard",
  imports: [CommonModule, RouterLink, RouterLinkActive, FormsModule],
  templateUrl: "./dashboard.html",
  styleUrl: "./dashboard.css",
})
export class Dashboard implements OnInit {
  private signalementService = inject(SignalementService);
  private notificationService = inject(NotificationService);
  private router = inject(Router);
  public authService = inject(AuthService);

  utilisateurConnecte: Utilisateur | null = null;
  signalements: Signalement[] = [];
  chargement = true;
  erreurChargement = "";

  // Recherche et filtres dynamiques
  rechercheTerme = "";
  filtreCategorie = "";
  filtrePriorite = "";
  filtreStatut = "";

  // Compteurs statistiques calculés dynamiquement depuis PostgreSQL
  totalSignalements = 0;
  enAttenteCount = 0;
  enCoursCount = 0;
  resolusCount = 0;

  // Répartition par catégorie
  materielCount = 0;
  reseauCount = 0;
  logicielCount = 0;
  autreCount = 0;

  // Répartition par priorité
  critiqueCount = 0;
  hauteCount = 0;
  moyenneCount = 0;
  basseCount = 0;

  // Notifications
  notifications: NotificationItem[] = [];
  afficherNotifications = false;

  ngOnInit(): void {
    this.utilisateurConnecte = this.authService.getCurrentUser();
    this.chargerSignalements();
    this.chargerNotifications();
  }

  estAdmin(): boolean {
    return this.utilisateurConnecte?.role === "Admin";
  }

  estTechnicien(): boolean {
    return this.utilisateurConnecte?.role === "Technician";
  }

  seDeconnecter(): void {
    this.authService.logout();
  }

  getInitiales(): string {
    const nom = this.utilisateurConnecte?.nomComplet || "U";
    return nom.charAt(0).toUpperCase();
  }

  chargerSignalements(): void {
    this.chargement = true;
    this.erreurChargement = "";

    this.signalementService.getSignalements().subscribe({
      next: (data) => {
        // Filtrage strict par rôle également côté Frontend pour une cohérence immédiate :
        // - Un Technicien ne voit QUE les signalements qui lui sont personnellement attribués
        // - Un Demandeur ("User") ne voit QUE ses propres signalements
        let listeFiltreeParRole = data;
        if (this.estTechnicien() && this.utilisateurConnecte) {
          listeFiltreeParRole = data.filter(
            (s) => s.technicienId === this.utilisateurConnecte!.id
          );
        } else if (
          this.utilisateurConnecte &&
          this.utilisateurConnecte.role === "User"
        ) {
          listeFiltreeParRole = data.filter(
            (s) => s.createurId === this.utilisateurConnecte!.id
          );
        }

        this.signalements = listeFiltreeParRole;
        this.calculerStatistiques(listeFiltreeParRole);
        this.chargement = false;
      },
      error: (err) => {
        console.error("Erreur lors du chargement des signalements :", err);
        this.erreurChargement =
          "Impossible de contacter le serveur Backend (vérifiez que FixIt.API est démarré sur le port 5012).";
        this.chargement = false;
      },
    });
  }

  chargerNotifications(): void {
    if (!this.authService.estConnecte()) return;

    this.notificationService.getMesNotifications().subscribe({
      next: (liste) => {
        this.notifications = liste;
      },
    });
  }

  get notificationsNonLuesCount(): number {
    return this.notifications.filter((n) => !n.estLue).length;
  }

  basculerNotifications(): void {
    this.afficherNotifications = !this.afficherNotifications;
    if (this.afficherNotifications) {
      this.chargerNotifications();
    }
  }

  ouvrirNotification(notif: NotificationItem): void {
    if (!notif.estLue) {
      this.notificationService.marquerCommeLue(notif.id).subscribe({
        next: () => {
          notif.estLue = true;
        },
      });
    }

    this.afficherNotifications = false;
    if (notif.signalementId) {
      this.router.navigate(["/signalements", notif.signalementId]);
    }
  }

  toutMarquerCommeLu(): void {
    this.notificationService.marquerToutCommeLu().subscribe({
      next: () => {
        this.notifications.forEach((n) => (n.estLue = true));
      },
    });
  }

  // Liste filtrée en temps réel selon la recherche et les sélecteurs
  get signalementsFiltres(): Signalement[] {
    return this.signalements.filter((s) => {
      const catNorm = this.formaterCategorie(s.categorie);
      const prioNorm = this.formaterPriorite(s.priorite);
      const statNorm = s.statut || "En attente";

      const matchCat =
        !this.filtreCategorie ||
        catNorm.toLowerCase() === this.filtreCategorie.toLowerCase();
      const matchPrio =
        !this.filtrePriorite ||
        prioNorm.toLowerCase() === this.filtrePriorite.toLowerCase();
      const matchStat =
        !this.filtreStatut ||
        statNorm.toLowerCase() === this.filtreStatut.toLowerCase();

      const terme = this.rechercheTerme.trim().toLowerCase();
      const matchRecherche =
        !terme ||
        s.titre.toLowerCase().includes(terme) ||
        s.description.toLowerCase().includes(terme) ||
        `#${s.id}`.includes(terme) ||
        (s.createur?.nomComplet || "").toLowerCase().includes(terme) ||
        (s.technicien?.nomComplet || "").toLowerCase().includes(terme);

      return matchCat && matchPrio && matchStat && matchRecherche;
    });
  }

  get aDesFiltresActifs(): boolean {
    return Boolean(
      this.rechercheTerme.trim() ||
        this.filtreCategorie ||
        this.filtrePriorite ||
        this.filtreStatut
    );
  }

  reinitialiserFiltres(): void {
    this.rechercheTerme = "";
    this.filtreCategorie = "";
    this.filtrePriorite = "";
    this.filtreStatut = "";
  }

  peutSupprimerSignalement(s: Signalement): boolean {
    if (!this.utilisateurConnecte) return false;
    if (this.estAdmin()) return true;
    if (this.estTechnicien()) return false;

    const estCreateur =
      s.createurId === this.utilisateurConnecte.id || s.createurId == null;
    const estEnAttente =
      (s.statut || "En attente").toLowerCase() === "en attente";
    return estCreateur && estEnAttente;
  }

  supprimerSignalementDepuisTableau(s: Signalement): void {
    if (!s.id) return;

    this.signalementService.supprimerSignalement(s.id).subscribe({
      next: () => {
        this.signalements = this.signalements.filter((item) => item.id !== s.id);
        this.calculerStatistiques(this.signalements);
      },
      error: (err) => {
        this.erreurChargement =
          err.error?.message || "Impossible de supprimer ce signalement.";
      },
    });
  }


  private calculerStatistiques(liste: Signalement[]): void {
    // Initialiser tous les compteurs
    this.totalSignalements = liste.length;

    this.enAttenteCount = 0;
    this.enCoursCount = 0;
    this.resolusCount = 0;

    this.materielCount = 0;
    this.reseauCount = 0;
    this.logicielCount = 0;
    this.autreCount = 0;

    this.critiqueCount = 0;
    this.hauteCount = 0;
    this.moyenneCount = 0;
    this.basseCount = 0;

    // Parcourir chaque signalement une seule fois
    for (const s of liste) {
      const statut = s.statut?.toLowerCase();
      const categorie = this.formaterCategorie(s.categorie);
      const priorite = this.formaterPriorite(s.priorite);

      // Statistiques par statut
      if (statut === "en attente" || statut === "en attente d'information") {
        this.enAttenteCount++;
      } else if (statut === "en cours") {
        this.enCoursCount++;
      } else if (
        statut === "résolu" ||
        statut === "resolu" ||
        statut === "fermé"
      ) {
        this.resolusCount++;
      }

      // Statistiques par catégorie
      switch (categorie) {
        case "Matériel": this.materielCount++; break;
        case "Réseau": this.reseauCount++; break;
        case "Logiciel": this.logicielCount++; break;
        case "Autre": this.autreCount++; break;
      }

      // Statistiques par priorité
      switch (priorite) {
        case "Critique": this.critiqueCount++; break;
        case "Haute": this.hauteCount++; break;
        case "Moyenne": this.moyenneCount++; break;
        case "Basse": this.basseCount++; break;
      }
    }
  }

  // Normalisation de l'affichage de la catégorie (pour gérer les anciennes données en minuscules)
  formaterCategorie(categorie: string): string {
    const map: Record<string, string> = {
      materiel: "Matériel",
      "matériel": "Matériel",
      reseau: "Réseau",
      "réseau": "Réseau",
      logiciel: "Logiciel",
      autre: "Autre",
    };
    return map[categorie?.toLowerCase()] || categorie;
  }

  // Normalisation de l'affichage de la priorité
  formaterPriorite(priorite: string): string {
    const map: Record<string, string> = {
      basse: "Basse",
      moyenne: "Moyenne",
      haute: "Haute",
      critique: "Critique",
    };
    return map[priorite?.toLowerCase()] || priorite;
  }

  // Classe CSS dynamique pour le badge de priorité
  getClassePriorite(priorite: string): string {
    const p = priorite?.toLowerCase() || "";
    if (p === "haute" || p === "critique") return "high";
    if (p === "moyenne") return "medium";
    return "low";
  }

  // Classe CSS dynamique pour le badge de statut
  getClasseStatut(statut?: string): string {
    const s = statut?.toLowerCase() || "en attente";
    if (s.includes("cours")) return "progress";
    if (s.includes("résolu") || s.includes("resolu") || s.includes("fermé"))
      return "resolved";
    if (s.includes("rejeté")) return "rejected";
    return "pending";
  }
}
