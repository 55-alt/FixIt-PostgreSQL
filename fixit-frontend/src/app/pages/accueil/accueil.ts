import { Component, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterLink } from "@angular/router";
import { AuthService } from "../../services/auth";

@Component({
  selector: "app-accueil",
  imports: [CommonModule, RouterLink],
  templateUrl: "./accueil.html",
  styleUrl: "./accueil.css",
})
export class Accueil {
  public authService = inject(AuthService);
}
