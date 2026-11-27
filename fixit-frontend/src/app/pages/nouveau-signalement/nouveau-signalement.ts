import { Component, inject } from "@angular/core";
import { Router, RouterLink } from "@angular/router";
import {
  FormGroup,
  FormControl,
  Validators,
  ReactiveFormsModule,
} from "@angular/forms";

// Importation de notre service
import { SignalementService } from "../../services/signalement";

@Component({
  selector: "app-nouveau-signalement",
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: "./nouveau-signalement.html",
  styleUrl: "./nouveau-signalement.css",
})
export class NouveauSignalement {
  // Utilisation du service et du routeur
  private signalementService = inject(SignalementService);
  private router = inject(Router);

  envoiEnCours = false;
  messageSucces = "";
  messageErreur = "";

  // Création du formulaire réactif avec validations
  signalementForm = new FormGroup({
    titre: new FormControl("", [Validators.required, Validators.minLength(3)]),
    categorie: new FormControl("", Validators.required),
    priorite: new FormControl("", Validators.required),
    description: new FormControl("", [
      Validators.required,
      Validators.minLength(5),
    ]),
  });

  // Fonction appelée lors de l'envoi du formulaire
  onSubmit(): void {
    this.messageSucces = "";
    this.messageErreur = "";

    // Vérifier si le formulaire est valide
    if (this.signalementForm.invalid) {
      this.signalementForm.markAllAsTouched();
      return;
    }

    this.envoiEnCours = true;

    // Récupérer les données du formulaire
    const signalement = {
      titre: (this.signalementForm.value.titre ?? "").trim(),
      categorie: this.signalementForm.value.categorie ?? "",
      priorite: this.signalementForm.value.priorite ?? "",
      description: (this.signalementForm.value.description ?? "").trim(),
    };

    // Envoyer les données au Backend avec POST
    this.signalementService.ajouterSignalement(signalement).subscribe({
      next: (response) => {
        console.log("Signalement enregistré :", response);
        this.envoiEnCours = false;
        this.messageSucces =
          "Votre signalement a été enregistré avec succès ! Redirection vers le Dashboard...";
        this.signalementForm.reset({
          titre: "",
          categorie: "",
          priorite: "",
          description: "",
        });

        setTimeout(() => {
          this.router.navigate(["/dashboard"]);
        }, 1200);
      },

      error: (error) => {
        console.error("Erreur :", error);
        this.envoiEnCours = false;
        this.messageErreur =
          "Erreur lors de l'enregistrement du signalement. Vérifiez que l'API Backend est démarrée.";
      },
    });
  }
}
