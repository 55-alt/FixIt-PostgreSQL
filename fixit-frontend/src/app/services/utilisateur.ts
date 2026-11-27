import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { Utilisateur } from "./auth";

export interface CreerUtilisateurPayload {
  nomComplet: string;
  email: string;
  motDePasse: string;
  role: string;
  specialite?: string;
}

@Injectable({
  providedIn: "root",
})
export class UtilisateurService {
  private http = inject(HttpClient);
  private apiUrl = "http://localhost:5012/api/Utilisateurs";

  // Récupérer la liste des techniciens actifs (GET /api/Utilisateurs/techniciens)
  getTechniciens(): Observable<Utilisateur[]> {
    return this.http.get<Utilisateur[]>(`${this.apiUrl}/techniciens`);
  }

  // Récupérer tous les utilisateurs pour l'Admin (GET /api/Utilisateurs)
  getUtilisateurs(): Observable<Utilisateur[]> {
    return this.http.get<Utilisateur[]>(this.apiUrl);
  }

  // Créer un nouveau compte utilisateur / technicien par l'Admin (POST /api/Utilisateurs)
  creerUtilisateur(payload: CreerUtilisateurPayload): Observable<Utilisateur> {
    return this.http.post<Utilisateur>(this.apiUrl, payload);
  }

  // Modifier le rôle et la spécialité d'un utilisateur (PUT /api/Utilisateurs/{id}/role)
  modifierRole(
    id: number,
    role: string,
    specialite?: string
  ): Observable<Utilisateur> {
    return this.http.put<Utilisateur>(`${this.apiUrl}/${id}/role`, {
      role,
      specialite,
    });
  }

  // Activer ou désactiver un compte utilisateur (PUT /api/Utilisateurs/{id}/statut)
  modifierStatut(id: number, actif: boolean): Observable<Utilisateur> {
    return this.http.put<Utilisateur>(`${this.apiUrl}/${id}/statut`, {
      actif,
    });
  }
}
