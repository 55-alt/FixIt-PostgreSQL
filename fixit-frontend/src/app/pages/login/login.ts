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
  selector: "app-login",
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: "./login.html",
  styleUrl: "./login.css",
})
export class Login {
  private authService = inject(AuthService);
  private router = inject(Router);

  chargement = false;
  messageErreur = "";

  loginForm = new FormGroup({
    email: new FormControl("", [Validators.required, Validators.email]),
    motDePasse: new FormControl("", [Validators.required]),
  });

  onSubmit(): void {
    this.messageErreur = "";

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.chargement = true;

    const payload = {
      email: (this.loginForm.value.email ?? "").trim(),
      motDePasse: this.loginForm.value.motDePasse ?? "",
    };

    this.authService.login(payload).subscribe({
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
            err.error?.message || "Adresse email ou mot de passe incorrect.";
        }
      },
    });
  }

  // Connexion rapide de démonstration pour faciliter les tests par rôle devant le jury
  remplirCompteDemo(email: string, mdp: string): void {
    this.loginForm.setValue({
      email,
      motDePasse: mdp,
    });
    this.onSubmit();
  }
}
