import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Probe,
  ProbeCreate,
  ProbenResponse
} from '../models/probe.model';

import { Status } from '../models/status.model';
import { Lagerplatz } from '../models/lagerplatz.model';
import { Statistik } from '../models/statistik.model';

@Injectable({
  providedIn: 'root'
})
export class ProbenService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'https://localhost:7179/api';

  getProben(
    q?: string,
    statusId?: number,
    probentyp?: string
  ): Observable<ProbenResponse> {

    let params = new HttpParams();

    if (q) {
      params = params.set('q', q);
    }

    if (statusId) {
      params = params.set('statusId', statusId);
    }

    if (probentyp) {
      params = params.set('probentyp', probentyp);
    }

    return this.http.get<ProbenResponse>(
      `${this.apiUrl}/proben`,
      { params }
    );
  }

  getProbe(id: number): Observable<Probe> {
    return this.http.get<Probe>(
      `${this.apiUrl}/proben/${id}`
    );
  }

  createProbe(probe: ProbeCreate): Observable<{ probeId: number }> {
    return this.http.post<{ probeId: number }>(
      `${this.apiUrl}/proben`,
      probe
    );
  }

  updateStatus(
    probeId: number,
    statusId: number
  ): Observable<any> {

    return this.http.patch(
      `${this.apiUrl}/proben/${probeId}/status`,
      {
        statusId,
        geaendertVon: 1
      }
    );
  }

  updateLagerplatz(
    probeId: number,
    lagerplatzId: number
  ): Observable<any> {

    return this.http.patch(
      `${this.apiUrl}/proben/${probeId}/lagerplatz`,
      {
        lagerplatzId,
        geaendertVon: 1
      }
    );
  }

  getStatus(): Observable<Status[]> {
    return this.http.get<Status[]>(
      `${this.apiUrl}/stammdaten/status`
    );
  }

  getLagerplaetze(): Observable<Lagerplatz[]> {
    return this.http.get<Lagerplatz[]>(
      `${this.apiUrl}/stammdaten/lagerplaetze`
    );
  }

  getStatistik(): Observable<Statistik> {
    return this.http.get<Statistik>(
      `${this.apiUrl}/statistik`
    );
  }
}
