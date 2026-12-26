import { TestBed } from "@angular/core/testing";
import { HttpClient, provideHttpClient, withInterceptors } from "@angular/common/http";
import { HttpTestingController, provideHttpClientTesting } from "@angular/common/http/testing";
import { authInterceptor } from "./auth.interceptor";
import { AuthService } from "../services/auth";

// Tests de l'intercepteur HTTP : il ajoute le jeton JWT à chaque requête
// et déconnecte l'utilisateur si le serveur répond 401 (jeton expiré ou invalide).
describe("authInterceptor", () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let authSpy: jasmine.SpyObj<AuthService>;

  beforeEach(() => {
    authSpy = jasmine.createSpyObj<AuthService>("AuthService", ["getToken", "logout"]);
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: authSpy },
      ],
    });
    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it("ajoute l'en-tête Authorization Bearer quand un jeton existe", () => {
    authSpy.getToken.and.returnValue("jeton-de-test");

    http.get("/api/Signalements").subscribe();

    const requete = httpMock.expectOne("/api/Signalements");
    expect(requete.request.headers.get("Authorization")).toBe("Bearer jeton-de-test");
    requete.flush([]);
  });

  it("n'ajoute aucun en-tête Authorization quand il n'y a pas de jeton", () => {
    authSpy.getToken.and.returnValue(null as unknown as string);

    http.get("/api/Signalements").subscribe();

    const requete = httpMock.expectOne("/api/Signalements");
    expect(requete.request.headers.has("Authorization")).toBeFalse();
    requete.flush([]);
  });

  it("déconnecte l'utilisateur quand le serveur répond 401", () => {
    authSpy.getToken.and.returnValue("jeton-expire");

    http.get("/api/Signalements").subscribe({ error: () => undefined });

    httpMock
      .expectOne("/api/Signalements")
      .flush("Non autorisé", { status: 401, statusText: "Unauthorized" });
    expect(authSpy.logout).toHaveBeenCalled();
  });

  it("ne déconnecte pas sur un 401 de la page de connexion (mauvais mot de passe)", () => {
    authSpy.getToken.and.returnValue(null as unknown as string);

    http.post("/api/Auth/login", {}).subscribe({ error: () => undefined });

    httpMock
      .expectOne("/api/Auth/login")
      .flush("Identifiants invalides", { status: 401, statusText: "Unauthorized" });
    expect(authSpy.logout).not.toHaveBeenCalled();
  });
});
