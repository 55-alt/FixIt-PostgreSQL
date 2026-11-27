import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Router } from "@angular/router";
import { BehaviorSubject, Observable, tap } from "rxjs";

export interface Utilisateur {
  id: number;
  nomComplet: string;
  email: string;
  role: "User" | "Technician" | "Admin" | string;
  specialite?: string;
  dateInscription?: string;
  actif?: boolean;
}

export interface AuthResponse {
  token: string;
  expiration: string;
  utilisateur: Utilisateur;
}

export interface LoginPayload {
  email: string;
  motDePasse: string;
}

export interface RegisterPayload {
  nomComplet: string;
  email: string;
  motDePasse: string;
  specialite?: string;
}

@Injectable({
  providedIn: "root",
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private apiUrl = "http://localhost:5012/api/Auth";
  private readonly TOKEN_KEY = "fixit_jwt_token";
  private readonly USER_KEY = "fixit_current_user";
  private readonly EXP_KEY = "fixit_token_exp";

  private currentUserSubject = new BehaviorSubject<Utilisateur | null>(
    this.chargerUtilisateurStocke()
  );
  public currentUser$ = this.currentUserSubject.asObservable();

  // Connexion (POST /api/Auth/login)
  login(payload: LoginPayload): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, payload).pipe(
      tap((res) => this.enregistrerSession(res))
    );
  }

  // Inscription (POST /api/Auth/register)
  register(payload: RegisterPayload): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiUrl}/register`, payload)
      .pipe(tap((res) => this.enregistrerSession(res)));
  }

  // Déconnexion
  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    localStorage.removeItem(this.EXP_KEY);
    this.currentUserSubject.next(null);
    this.router.navigate(["/accueil"]);
  }

  // Récupérer l'utilisateur actuellement connecté
  getCurrentUser(): Utilisateur | null {
    if (!this.estConnecte()) {
      return null;
    }
    return this.currentUserSubject.value;
  }

  // Récupérer le jeton JWT
  getToken(): string | null {
    const token = localStorage.getItem(this.TOKEN_KEY);
    const exp = localStorage.getItem(this.EXP_KEY);

    if (!token) return null;

    if (exp) {
      const expDate = new Date(exp);
      if (expDate.getTime() <= Date.now()) {
        this.logout();
        return null;
      }
    }

    return token;
  }

  // Vérifier si la session est active et non expirée
  estConnecte(): boolean {
    return this.getToken() !== null && this.currentUserSubject.value !== null;
  }

  // Vérifier le rôle de l'utilisateur
  aLeRole(rolesAutorises: string[]): boolean {
    const user = this.getCurrentUser();
    if (!user) return false;
    return rolesAutorises.includes(user.role);
  }

  // Libellé en français pour le rôle
  getRoleLabel(role?: string): string {
    switch (role) {
      case "Admin":
        return "Administrateur";
      case "Technician":
        return "Technicien";
      default:
        return "Utilisateur";
    }
  }

  private enregistrerSession(res: AuthResponse): void {
    localStorage.setItem(this.TOKEN_KEY, res.token);
    localStorage.setItem(this.USER_KEY, JSON.stringify(res.utilisateur));
    localStorage.setItem(this.EXP_KEY, res.expiration);
    this.currentUserSubject.next(res.utilisateur);
  }

  private chargerUtilisateurStocke(): Utilisateur | null {
    try {
      const token = localStorage.getItem(this.TOKEN_KEY);
      const exp = localStorage.getItem(this.EXP_KEY);
      const userJson = localStorage.getItem(this.USER_KEY);

      if (!token || !userJson) return null;

      if (exp && new Date(exp).getTime() <= Date.now()) {
        localStorage.removeItem(this.TOKEN_KEY);
        localStorage.removeItem(this.USER_KEY);
        localStorage.removeItem(this.EXP_KEY);
        return null;
      }

      return JSON.parse(userJson) as Utilisateur;
    } catch {
      return null;
    }
  }
}
