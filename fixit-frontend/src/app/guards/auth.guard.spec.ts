import { TestBed } from "@angular/core/testing";
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from "@angular/router";
import { authGuard, guestGuard } from "./auth.guard";
import { AuthService } from "../services/auth";

// Tests des gardes de navigation : ils protègent les pages privées et réservent
// certaines pages à un rôle (ex. la page Utilisateurs est réservée à l'Admin).
describe("Gardes de navigation", () => {
  let routerSpy: jasmine.SpyObj<Router>;
  let authSpy: jasmine.SpyObj<AuthService>;

  // Exécute authGuard comme le ferait le routeur, avec les données de la route (ex. { roles: ["Admin"] })
  const executerAuthGuard = (data: Record<string, unknown> = {}) => {
    const route = { data } as unknown as ActivatedRouteSnapshot;
    return TestBed.runInInjectionContext(() => authGuard(route, {} as RouterStateSnapshot));
  };

  const executerGuestGuard = () =>
    TestBed.runInInjectionContext(() =>
      guestGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot),
    );

  beforeEach(() => {
    routerSpy = jasmine.createSpyObj<Router>("Router", ["navigate"]);
    authSpy = jasmine.createSpyObj<AuthService>("AuthService", ["estConnecte", "aLeRole"]);
    TestBed.configureTestingModule({
      providers: [
        { provide: Router, useValue: routerSpy },
        { provide: AuthService, useValue: authSpy },
      ],
    });
  });

  it("authGuard refuse un visiteur non connecté et le redirige vers /login", () => {
    authSpy.estConnecte.and.returnValue(false);

    expect(executerAuthGuard()).toBeFalse();
    expect(routerSpy.navigate).toHaveBeenCalledWith(["/login"]);
  });

  it("authGuard refuse un utilisateur connecté sans le rôle requis et le renvoie au dashboard", () => {
    authSpy.estConnecte.and.returnValue(true);
    authSpy.aLeRole.and.returnValue(false);

    expect(executerAuthGuard({ roles: ["Admin"] })).toBeFalse();
    expect(authSpy.aLeRole).toHaveBeenCalledWith(["Admin"]);
    expect(routerSpy.navigate).toHaveBeenCalledWith(["/dashboard"]);
  });

  it("authGuard laisse passer un utilisateur connecté qui a le rôle requis", () => {
    authSpy.estConnecte.and.returnValue(true);
    authSpy.aLeRole.and.returnValue(true);

    expect(executerAuthGuard({ roles: ["Admin"] })).toBeTrue();
    expect(routerSpy.navigate).not.toHaveBeenCalled();
  });

  it("guestGuard renvoie un utilisateur déjà connecté vers /dashboard", () => {
    authSpy.estConnecte.and.returnValue(true);

    expect(executerGuestGuard()).toBeFalse();
    expect(routerSpy.navigate).toHaveBeenCalledWith(["/dashboard"]);
  });
});
