import { Routes } from "@angular/router";

import { Accueil } from "./pages/accueil/accueil";
import { Dashboard } from "./pages/dashboard/dashboard";
import { NouveauSignalement } from "./pages/nouveau-signalement/nouveau-signalement";
import { DetailSignalement } from "./pages/detail-signalement/detail-signalement";
import { Utilisateurs } from "./pages/utilisateurs/utilisateurs";
import { Login } from "./pages/login/login";
import { Register } from "./pages/register/register";
import { authGuard, guestGuard } from "./guards/auth.guard";

export const routes: Routes = [
  {
    path: "",
    component: Accueil,
    pathMatch: "full",
  },
  {
    path: "accueil",
    component: Accueil,
  },
  {
    path: "login",
    component: Login,
    canActivate: [guestGuard],
  },
  {
    path: "register",
    component: Register,
    canActivate: [guestGuard],
  },
  {
    path: "dashboard",
    component: Dashboard,
    canActivate: [authGuard],
  },
  {
    path: "nouveau-signalement",
    component: NouveauSignalement,
    canActivate: [authGuard],
    data: { roles: ["User", "Admin"] },
  },
  {
    path: "signalements/:id",
    component: DetailSignalement,
    canActivate: [authGuard],
  },
  {
    path: "utilisateurs",
    component: Utilisateurs,
    canActivate: [authGuard],
    data: { roles: ["Admin"] },
  },
  {
    path: "**",
    redirectTo: "",
  },
];
