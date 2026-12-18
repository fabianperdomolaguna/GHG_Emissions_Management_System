import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { API_BASE_URL } from '@core/config/api.config';
import { toApiError } from '@core/http/api-error';

export interface Company {
  id: number;
  name: string;
  country: string | null;
  description: string | null;
}

export interface CompanyPayload {
  name: string;
  country: string | null;
  description: string | null;
}

@Injectable({ providedIn: 'root' })
export class CompaniesApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL).replace(/\/$/, '');

  list(): Promise<Company[]> {
    return this.run(this.http.get<Company[]>(`${this.baseUrl}/api/companies`));
  }

  create(payload: CompanyPayload): Promise<Company> {
    return this.run(this.http.post<Company>(`${this.baseUrl}/api/companies`, payload));
  }

  update(id: number, payload: CompanyPayload): Promise<Company> {
    return this.run(this.http.put<Company>(`${this.baseUrl}/api/companies/${id}`, payload));
  }

  remove(id: number): Promise<void> {
    return this.run(this.http.delete<void>(`${this.baseUrl}/api/companies/${id}`));
  }

  private async run<T>(request: Observable<T>): Promise<T> {
    try {
      return await firstValueFrom(request);
    } catch (error) {
      throw toApiError(error);
    }
  }
}
