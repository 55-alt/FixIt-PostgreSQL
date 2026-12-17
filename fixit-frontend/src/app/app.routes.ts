import { Routes } from "@angular/router";

import { authGuard, guestGuard } from "./guards/auth.guard";

export const routes: Routes = [
  {
    path: "",
    loadComponent: () => import("./pages/accueil/accueil").then((m) => m.Accueil),
    pathMatch: "full",
  },
  {
    path: "accueil",
    loadComponent: () => import("./pages/accueil/accueil").then((m) => m.Accueil),
  },
  {
    path: "login",
    loadComponent: () => import("./pages/login/login").then((m) => m.Login),
    canActivate: [guestGuard],
  },
  {
    path: "register",
    loadComponent: () => import("./pages/register/register").then((m) => m.Register),
    canActivate: [guestGuard],
  },
  {
    path: "dashboard",
    loadComponent: () => import("./pages/dashboard/dashboard").then((m) => m.Dashboard),
    canActivate: [authGuard],
  },
  {
    path: "nouveau-signalement",
    loadComponent: () =>
      import("./pages/nouveau-signalement/nouveau-signalement").then((m) => m.NouveauSignalement),
    canActivate: [authGuard],
    data: { roles: ["User", "Admin"] },
  },
  {
    path: "signalements/:id",
    loadComponent: () =>
      import("./pages/detail-signalement/detail-signalement").then((m) => m.DetailSignalement),
    canActivate: [authGuard],
  },
  {
    path: "utilisateurs",
    loadComponent: () => import("./pages/utilisateurs/utilisateurs").then((m) => m.Utilisateurs),
    canActivate: [authGuard],
    data: { roles: ["Admin"] },
  },
  {
    path: "**",
    redirectTo: "",
  },
];