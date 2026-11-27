import { HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { catchError, throwError } from "rxjs";
import { AuthService } from "../services/auth";

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  let requeteModifiee = req;

  if (token) {
    requeteModifiee = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
  }

  return next(requeteModifiee).pipe(
    catchError((error) => {
      // Si le serveur renvoie 401 (jeton expiré ou invalide) hors page de login
      if (error.status === 401 && !req.url.includes("/api/Auth/login")) {
        authService.logout();
      }
      return throwError(() => error);
    })
  );
};
