import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../services/auth";

// Guard vérifiant que l'utilisateur est authentifié
export const authGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.estConnecte()) {
    router.navigate(["/login"]);
    return false;
  }

  // Si la route exige certains rôles (ex: data: { roles: ['Admin'] })
  const rolesRequis = route.data?.["roles"] as string[] | undefined;
  if (rolesRequis && rolesRequis.length > 0) {
    if (!authService.aLeRole(rolesRequis)) {
      router.navigate(["/dashboard"]);
      return false;
    }
  }

  return true;
};

// Guard pour rediriger un utilisateur déjà connecté s'il va sur /login ou /register
export const guestGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.estConnecte()) {
    router.navigate(["/dashboard"]);
    return false;
  }

  return true;
};
