import { Component, OnInit, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import {
  ActivatedRoute,
  Router,
  RouterLink,
  RouterLinkActive,
} from "@angular/router";
import {
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { Signalement, SignalementService } from "../../services/signalement";
import { AuthService, Utilisateur } from "../../services/auth";
import { UtilisateurService } from "../../services/utilisateur";

@Component({
  selector: "app-detail-signalement",
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    FormsModule,
    ReactiveFormsModule,
  ],
  templateUrl: "./detail-signalement.html",
  styleUrl: "./detail-signalement.css",
})
export class DetailSignalement implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private signalementService = inject(SignalementService);
  private utilisateurService = inject(UtilisateurService);
  public authService = inject(AuthService);

  utilisateurConnecte: Utilisateur | null = null;
  signalement: Signalement | null = null;
  techniciens: Utilisateur[] = [];

  chargement = true;
  messageSucces = "";
  messageErreur = "";

  // Mode édition des informations du signalement
  modeEdition = false;
  sauvegardeEnCours = false;

  editionForm = new FormGroup({
    titre: new FormControl("", [Validators.required, Validators.minLength(3)]),
    categorie: new FormControl("", [Validators.required]),
    priorite: new FormControl("", [Validators.required]),
    description: new FormControl("", [
      Validators.required,
      Validators.minLength(5),
    ]),
  });

  // Gestion du statut et de l'affectation (Technicien / Admin)
  statutSelectionne = "En attente";
  noteResolution = "";
  technicienSelectionneId: number | null = null;

  // Formulaire de nouveau commentaire
  nouveauCommentaire = "";
  envoiCommentaire = false;

  ngOnInit(): void {
    this.utilisateurConnecte = this.authService.getCurrentUser();
    const idParam = this.route.snapshot.paramMap.get("id");
    const id = Number(idParam);

    if (!id || isNaN(id)) {
      this.router.navigate(["/dashboard"]);
      return;
    }

    this.chargerDetail(id);

    if (this.peutGererTicket()) {
      this.chargerTechniciens();
    }
  }

  seDeconnecter(): void {
    this.authService.logout();
  }

  getInitiales(nom?: string): string {
    const n = nom || this.utilisateurConnecte?.nomComplet || "U";
    return n.charAt(0).toUpperCase();
  }

  chargerDetail(id: number): void {
    this.chargement = true;
    this.messageErreur = "";

    this.signalementService.getSignalementById(id).subscribe({
      next: (data) => {
        this.signalement = data;
        this.statutSelectionne = data.statut || "En attente";
        this.noteResolution = data.commentaireResolution || "";
        this.technicienSelectionneId = data.technicienId ?? null;
        this.chargement = false;
      },
      error: () => {
        this.chargement = false;
        this.messageErreur = "Impossible de charger ce signalement.";
      },
    });
  }

  chargerTechniciens(): void {
    this.utilisateurService.getTechniciens().subscribe({
      next: (liste) => {
        this.techniciens = liste;
      },
    });
  }

  // Droits d'accès métier selon le rôle
  estAdmin(): boolean {
    return this.utilisateurConnecte?.role === "Admin";
  }

  estTechnicien(): boolean {
    return this.utilisateurConnecte?.role === "Technician";
  }

  peutGererTicket(): boolean {
    return this.estAdmin() || this.estTechnicien();
  }

  peutModifierOuSupprimer(): boolean {
    if (!this.signalement || !this.utilisateurConnecte) return false;
    if (this.estAdmin()) return true;

    const estCreateur =
      this.signalement.createurId === this.utilisateurConnecte.id ||
      this.signalement.createurId == null;
    const estEnAttente =
      (this.signalement.statut || "En attente").toLowerCase() === "en attente";

    return estCreateur && estEnAttente;
  }

  // Activer le formulaire de modification
  ouvrirEdition(): void {
    if (!this.signalement) return;
    this.editionForm.setValue({
      titre: this.signalement.titre,
      categorie: this.formaterCategorie(this.signalement.categorie),
      priorite: this.formaterPriorite(this.signalement.priorite),
      description: this.signalement.description,
    });
    this.modeEdition = true;
  }

  annulerEdition(): void {
    this.modeEdition = false;
  }

  enregistrerModifications(): void {
    if (!this.signalement?.id || this.editionForm.invalid) {
      this.editionForm.markAllAsTouched();
      return;
    }

    this.sauvegardeEnCours = true;
    this.messageSucces = "";
    this.messageErreur = "";

    const donnees = {
      titre: (this.editionForm.value.titre ?? "").trim(),
      categorie: this.editionForm.value.categorie ?? "Matériel",
      priorite: this.editionForm.value.priorite ?? "Moyenne",
      description: (this.editionForm.value.description ?? "").trim(),
    };

    this.signalementService
      .modifierSignalement(this.signalement.id, donnees)
      .subscribe({
        next: (maj) => {
          this.signalement = maj;
          this.modeEdition = false;
          this.sauvegardeEnCours = false;
          this.afficherSucces("Signalement mis à jour avec succès.");
        },
        error: (err) => {
          this.sauvegardeEnCours = false;
          this.messageErreur =
            err.error?.message || "Erreur lors de la modification.";
        },
      });
  }

  // Changement du statut et de la note de résolution (Technicien / Admin)
  mettreAJourStatut(): void {
    if (!this.signalement?.id) return;

    this.sauvegardeEnCours = true;
    this.messageSucces = "";
    this.messageErreur = "";

    this.signalementService
      .changerStatut(
        this.signalement.id,
        this.statutSelectionne,
        this.noteResolution
      )
      .subscribe({
        next: (maj) => {
          this.signalement = maj;
          this.technicienSelectionneId = maj.technicienId ?? null;
          this.sauvegardeEnCours = false;
          this.afficherSucces(
            `Le statut a été passé à « ${maj.statut} » avec succès.`
          );
        },
        error: (err) => {
          this.sauvegardeEnCours = false;
          this.messageErreur =
            err.error?.message || "Impossible de modifier le statut.";
        },
      });
  }

  // Affecter un technicien (Admin)
  attribuerTechnicien(): void {
    if (!this.signalement?.id) return;

    this.sauvegardeEnCours = true;
    this.messageSucces = "";
    this.messageErreur = "";

    this.signalementService
      .affecterTechnicien(this.signalement.id, this.technicienSelectionneId)
      .subscribe({
        next: (maj) => {
          this.signalement = maj;
          this.statutSelectionne = maj.statut || "En cours";
          this.sauvegardeEnCours = false;
          this.afficherSucces("Affectation du technicien enregistrée.");
        },
        error: (err) => {
          this.sauvegardeEnCours = false;
          this.messageErreur =
            err.error?.message || "Erreur lors de l'affectation.";
        },
      });
  }

  // Prise en charge directe par le technicien connecté
  prendreEnCharge(): void {
    if (!this.signalement?.id || !this.utilisateurConnecte) return;

    this.technicienSelectionneId = this.utilisateurConnecte.id;
    this.attribuerTechnicien();
  }

  // Ajout d'un commentaire de suivi
  envoyerCommentaire(): void {
    if (!this.signalement?.id || this.nouveauCommentaire.trim().length < 2) {
      return;
    }

    this.envoiCommentaire = true;
    this.messageErreur = "";

    this.signalementService
      .ajouterCommentaire(this.signalement.id, this.nouveauCommentaire.trim())
      .subscribe({
        next: (commentaireCree) => {
          if (!this.signalement!.commentaires) {
            this.signalement!.commentaires = [];
          }
          this.signalement!.commentaires.push(commentaireCree);
          this.nouveauCommentaire = "";
          this.envoiCommentaire = false;
          this.afficherSucces("Commentaire ajouté au suivi.");
        },
        error: (err) => {
          this.envoiCommentaire = false;
          this.messageErreur =
            err.error?.message || "Impossible d'envoyer le commentaire.";
        },
      });
  }

  // Suppression / Annulation du signalement
  supprimerTicket(): void {
    if (!this.signalement?.id) return;

    this.sauvegardeEnCours = true;
    this.signalementService.supprimerSignalement(this.signalement.id).subscribe({
      next: () => {
        this.sauvegardeEnCours = false;
        this.router.navigate(["/dashboard"]);
      },
      error: (err) => {
        this.sauvegardeEnCours = false;
        this.messageErreur =
          err.error?.message || "Impossible de supprimer ce signalement.";
      },
    });
  }

  private afficherSucces(msg: string): void {
    this.messageSucces = msg;
    setTimeout(() => {
      if (this.messageSucces === msg) {
        this.messageSucces = "";
      }
    }, 4000);
  }

  formaterCategorie(categorie?: string): string {
    const map: Record<string, string> = {
      materiel: "Matériel",
      "matériel": "Matériel",
      reseau: "Réseau",
      "réseau": "Réseau",
      logiciel: "Logiciel",
      autre: "Autre",
    };
    return map[(categorie || "").toLowerCase()] || categorie || "Autre";
  }

  formaterPriorite(priorite?: string): string {
    const map: Record<string, string> = {
      basse: "Basse",
      moyenne: "Moyenne",
      haute: "Haute",
      critique: "Critique",
    };
    return map[(priorite || "").toLowerCase()] || priorite || "Moyenne";
  }

  getClassePriorite(priorite?: string): string {
    const p = (priorite || "").toLowerCase();
    if (p === "haute" || p === "critique") return "high";
    if (p === "moyenne") return "medium";
    return "low";
  }

  getClasseStatut(statut?: string): string {
    const s = (statut || "en attente").toLowerCase();
    if (s.includes("cours")) return "progress";
    if (s.includes("résolu") || s.includes("resolu") || s.includes("fermé"))
      return "resolved";
    if (s.includes("rejeté")) return "rejected";
    return "pending";
  }
}
