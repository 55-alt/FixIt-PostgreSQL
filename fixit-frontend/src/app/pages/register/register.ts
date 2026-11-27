import { Component, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import { Router, RouterLink } from "@angular/router";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { AuthService } from "../../services/auth";

@Component({
  selector: "app-register",
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: "./register.html",
  styleUrl: "./register.css",
})
export class Register {
  private authService = inject(AuthService);
  private router = inject(Router);

  chargement = false;
  messageErreur = "";

  registerForm = new FormGroup({
    nomComplet: new FormControl("", [
      Validators.required,
      Validators.minLength(2),
    ]),
    email: new FormControl("", [Validators.required, Validators.email]),
    specialite: new FormControl(""),
    motDePasse: new FormControl("", [
      Validators.required,
      Validators.minLength(6),
    ]),
    confirmationMotDePasse: new FormControl("", [Validators.required]),
  });

  onSubmit(): void {
    this.messageErreur = "";

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const mdp = this.registerForm.value.motDePasse ?? "";
    const confirm = this.registerForm.value.confirmationMotDePasse ?? "";

    if (mdp !== confirm) {
      this.messageErreur = "Les deux mots de passe ne correspondent pas.";
      return;
    }

    this.chargement = true;

    const payload = {
      nomComplet: (this.registerForm.value.nomComplet ?? "").trim(),
      email: (this.registerForm.value.email ?? "").trim(),
      specialite: (this.registerForm.value.specialite ?? "").trim(),
      motDePasse: mdp,
    };

    this.authService.register(payload).subscribe({
      next: () => {
        this.chargement = false;
        this.router.navigate(["/dashboard"]);
      },
      error: (err) => {
        this.chargement = false;
        if (err.status === 0) {
          this.messageErreur =
            "Impossible de joindre le serveur Backend (vérifiez que FixIt.API est démarré sur le port 5012).";
        } else {
          this.messageErreur =
            err.error?.message || "Erreur lors de la création du compte.";
        }
      },
    });
  }
}
