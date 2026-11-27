import { Component, OnInit, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterLink, RouterLinkActive } from "@angular/router";
import {
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { AuthService, Utilisateur } from "../../services/auth";
import { UtilisateurService } from "../../services/utilisateur";

@Component({
  selector: "app-utilisateurs",
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    FormsModule,
    ReactiveFormsModule,
  ],
  templateUrl: "./utilisateurs.html",
  styleUrl: "./utilisateurs.css",
})
export class Utilisateurs implements OnInit {
  public authService = inject(AuthService);
  private utilisateurService = inject(UtilisateurService);

  utilisateurConnecte: Utilisateur | null = null;
  utilisateurs: Utilisateur[] = [];
  chargement = true;
  messageSucces = "";
  messageErreur = "";

  // Filtres de recherche
  recherche = "";
  filtreRole = "";

  // Formulaire de création d'un nouveau technicien / utilisateur
  afficherFormulaire = false;
  creationEnCours = false;

  nouveauCompteForm = new FormGroup({
    nomComplet: new FormControl("", [
      Validators.required,
      Validators.minLength(2),
    ]),
    email: new FormControl("", [Validators.required, Validators.email]),
    motDePasse: new FormControl("", [
      Validators.required,
      Validators.minLength(6),
    ]),
    role: new FormControl("Technician", [Validators.required]),
    specialite: new FormControl(""),
  });

  ngOnInit(): void {
    this.utilisateurConnecte = this.authService.getCurrentUser();
    this.chargerUtilisateurs();
  }

  seDeconnecter(): void {
    this.authService.logout();
  }

  getInitiales(nom?: string): string {
    const n = nom || this.utilisateurConnecte?.nomComplet || "A";
    return n.charAt(0).toUpperCase();
  }

  chargerUtilisateurs(): void {
    this.chargement = true;
    this.messageErreur = "";

    this.utilisateurService.getUtilisateurs().subscribe({
      next: (data) => {
        this.utilisateurs = data;
        this.chargement = false;
      },
      error: (err) => {
        this.chargement = false;
        this.messageErreur =
          err.error?.message ||
          "Impossible de récupérer la liste des utilisateurs.";
      },
    });
  }

  get utilisateursFiltres(): Utilisateur[] {
    return this.utilisateurs.filter((u) => {
      const matchRole = !this.filtreRole || u.role === this.filtreRole;
      const terme = this.recherche.trim().toLowerCase();
      const matchRecherche =
        !terme ||
        u.nomComplet.toLowerCase().includes(terme) ||
        u.email.toLowerCase().includes(terme) ||
        (u.specialite || "").toLowerCase().includes(terme);
      return matchRole && matchRecherche;
    });
  }

  get totalTechniciens(): number {
    return this.utilisateurs.filter((u) => u.role === "Technician").length;
  }

  get totalDemandeurs(): number {
    return this.utilisateurs.filter((u) => u.role === "User").length;
  }

  get totalAdmins(): number {
    return this.utilisateurs.filter((u) => u.role === "Admin").length;
  }

  creerCompte(): void {
    if (this.nouveauCompteForm.invalid) {
      this.nouveauCompteForm.markAllAsTouched();
      return;
    }

    this.creationEnCours = true;
    this.messageSucces = "";
    this.messageErreur = "";

    const payload = {
      nomComplet: (this.nouveauCompteForm.value.nomComplet ?? "").trim(),
      email: (this.nouveauCompteForm.value.email ?? "").trim(),
      motDePasse: this.nouveauCompteForm.value.motDePasse ?? "",
      role: this.nouveauCompteForm.value.role ?? "Technician",
      specialite: (this.nouveauCompteForm.value.specialite ?? "").trim(),
    };

    this.utilisateurService.creerUtilisateur(payload).subscribe({
      next: (cree) => {
        this.utilisateurs.unshift(cree);
        this.creationEnCours = false;
        this.afficherFormulaire = false;
        this.nouveauCompteForm.reset({
          nomComplet: "",
          email: "",
          motDePasse: "",
          role: "Technician",
          specialite: "",
        });
        this.afficherSucces(
          `Le compte de ${cree.nomComplet} (${this.authService.getRoleLabel(cree.role)}) a été créé avec succès.`
        );
      },
      error: (err) => {
        this.creationEnCours = false;
        this.messageErreur =
          err.error?.message || "Erreur lors de la création du compte.";
      },
    });
  }

  changerRoleUtilisateur(u: Utilisateur): void {
    this.messageSucces = "";
    this.messageErreur = "";

    this.utilisateurService
      .modifierRole(u.id, u.role, u.specialite)
      .subscribe({
        next: (maj) => {
          u.role = maj.role;
          u.specialite = maj.specialite;
          this.afficherSucces(
            `Rôle et spécialité de ${u.nomComplet} mis à jour.`
          );
        },
        error: (err) => {
          this.messageErreur =
            err.error?.message || "Impossible de modifier ce profil.";
        },
      });
  }

  basculerStatutActif(u: Utilisateur): void {
    const nouvelEtat = !u.actif;
    this.messageSucces = "";
    this.messageErreur = "";

    this.utilisateurService.modifierStatut(u.id, nouvelEtat).subscribe({
      next: (maj) => {
        u.actif = maj.actif;
        this.afficherSucces(
          `Le compte de ${u.nomComplet} est désormais ${maj.actif ? "actif" : "désactivé"}.`
        );
      },
      error: (err) => {
        this.messageErreur =
          err.error?.message || "Impossible de modifier l'état de ce compte.";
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
}
