import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface LoginResponse {
  token?: string;
  accessToken?: string;
  access_token?: string;
  data?: {
    token?: string;
    accessToken?: string;
  };
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5008/api/Auth';
  private tokenKey = 'hr_token';

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, { email, password }).pipe(
      tap((res) => {
        const token =
          res?.token ||
          res?.accessToken ||
          res?.access_token ||
          res?.data?.token ||
          res?.data?.accessToken ||
          '';
        if (token) {
          try {
            localStorage.setItem(this.tokenKey, token);
          } catch {}
        }
      })
    );
  }

  logout(): void {
    try {
      localStorage.removeItem(this.tokenKey);
    } catch {}
  }

  getToken(): string {
    try {
      return localStorage.getItem(this.tokenKey) || '';
    } catch {
      return '';
    }
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}