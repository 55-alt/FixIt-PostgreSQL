import { Injectable, inject } from "@angular/core";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { Utilisateur } from "./auth";

// Structure d'un commentaire de suivi sur un signalement
export interface Commentaire {
  id: number;
  contenu: string;
  dateCreation: string;
  signalementId: number;
  auteurId: number;
  auteur?: Utilisateur;
}

// Structure complète d'un signalement échangé avec l'API .NET
export interface Signalement {
  id?: number;
  titre: string;
  categorie: string;
  priorite: string;
  description: string;
  statut?: string;
  dateCreation?: string;
  dateMiseAJour?: string;
  commentaireResolution?: string;
  createurId?: number;
  createur?: Utilisateur;
  technicienId?: number | null;
  technicien?: Utilisateur | null;
  commentaires?: Commentaire[];
}

export interface FiltresSignalement {
  categorie?: string;
  priorite?: string;
  statut?: string;
  recherche?: string;
}

@Injectable({
  providedIn: "root",
})
export class SignalementService {
  // Utilisation de HttpClient pour communiquer avec ASP.NET Core
  private http = inject(HttpClient);

  // Adresse de notre API Backend
  private apiUrl = "http://localhost:5012/api/Signalements";

  // Récupérer tous les signalements avec filtres optionnels (GET /api/Signalements)
  getSignalements(filtres?: FiltresSignalement): Observable<Signalement[]> {
    let params = new HttpParams();
    if (filtres) {
      if (filtres.categorie) params = params.set("categorie", filtres.categorie);
      if (filtres.priorite) params = params.set("priorite", filtres.priorite);
      if (filtres.statut) params = params.set("statut", filtres.statut);
      if (filtres.recherche) params = params.set("recherche", filtres.recherche);
    }
    return this.http.get<Signalement[]>(this.apiUrl, { params });
  }

  // Récupérer un signalement détaillé par son identifiant (GET /api/Signalements/{id})
  getSignalementById(id: number): Observable<Signalement> {
    return this.http.get<Signalement>(`${this.apiUrl}/${id}`);
  }

  // Ajouter un nouveau signalement (POST /api/Signalements)
  ajouterSignalement(signalement: Signalement): Observable<Signalement> {
    return this.http.post<Signalement>(this.apiUrl, signalement);
  }

  // Modifier les informations d'un signalement (PUT /api/Signalements/{id})
  modifierSignalement(
    id: number,
    donnees: {
      titre: string;
      categorie: string;
      priorite: string;
      description: string;
    }
  ): Observable<Signalement> {
    return this.http.put<Signalement>(`${this.apiUrl}/${id}`, donnees);
  }

  // Changer le statut et/ou la note de résolution (PUT /api/Signalements/{id}/statut)
  changerStatut(
    id: number,
    statut: string,
    commentaireResolution?: string
  ): Observable<Signalement> {
    return this.http.put<Signalement>(`${this.apiUrl}/${id}/statut`, {
      statut,
      commentaireResolution,
    });
  }

  // Affecter un technicien à un signalement (PUT /api/Signalements/{id}/affecter)
  affecterTechnicien(
    id: number,
    technicienId: number | null
  ): Observable<Signalement> {
    return this.http.put<Signalement>(`${this.apiUrl}/${id}/affecter`, {
      technicienId,
    });
  }

  // Ajouter un commentaire de suivi (POST /api/Signalements/{id}/commentaires)
  ajouterCommentaire(id: number, contenu: string): Observable<Commentaire> {
    return this.http.post<Commentaire>(`${this.apiUrl}/${id}/commentaires`, {
      contenu,
    });
  }

  // Supprimer ou annuler un signalement (DELETE /api/Signalements/{id})
  supprimerSignalement(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/${id}`);
  }
}
