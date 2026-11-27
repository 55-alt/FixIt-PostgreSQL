import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";

export interface NotificationItem {
  id: number;
  message: string;
  type: string;
  estLue: boolean;
  dateCreation: string;
  utilisateurId: number;
  signalementId?: number;
}

@Injectable({
  providedIn: "root",
})
export class NotificationService {
  private http = inject(HttpClient);
  private apiUrl = "http://localhost:5012/api/Notifications";

  // Récupérer les notifications de l'utilisateur connecté (GET /api/Notifications)
  getMesNotifications(): Observable<NotificationItem[]> {
    return this.http.get<NotificationItem[]>(this.apiUrl);
  }

  // Marquer une notification comme lue (PUT /api/Notifications/{id}/lire)
  marquerCommeLue(id: number): Observable<NotificationItem> {
    return this.http.put<NotificationItem>(`${this.apiUrl}/${id}/lire`, {});
  }

  // Marquer toutes les notifications comme lues (PUT /api/Notifications/tout-lire)
  marquerToutCommeLu(): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(`${this.apiUrl}/tout-lire`, {});
  }
}
