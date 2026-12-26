import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { NouveauSignalement } from './nouveau-signalement';

describe('NouveauSignalement', () => {
  let component: NouveauSignalement;
  let fixture: ComponentFixture<NouveauSignalement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NouveauSignalement],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(NouveauSignalement);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
