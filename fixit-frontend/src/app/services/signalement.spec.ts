import { TestBed } from "@angular/core/testing";
import { provideHttpClient } from "@angular/common/http";
import {
  HttpTestingController,
  provideHttpClientTesting,
} from "@angular/common/http/testing";
import { SignalementService } from "./signalement";

describe("SignalementService", () => {
  let service: SignalementService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(SignalementService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it("envoie une requête GET pour récupérer les signalements", () => {
    service.getSignalements().subscribe();

    const requete = httpMock.expectOne(
      "http://localhost:5012/api/Signalements"
    );

    expect(requete.request.method).toBe("GET");
    requete.flush([]);
  });

  it("retourne les signalements reçus depuis l'API", () => {
    const donnees = [
      {
        id: 1,
        titre: "Panne réseau",
        categorie: "Réseau",
        priorite: "Haute",
        description: "Connexion indisponible",
      },
    ];

    service.getSignalements().subscribe((resultat) => {
      expect(resultat).toEqual(donnees);
    });

    const requete = httpMock.expectOne(
      "http://localhost:5012/api/Signalements"
    );

    requete.flush(donnees);
  });
});
