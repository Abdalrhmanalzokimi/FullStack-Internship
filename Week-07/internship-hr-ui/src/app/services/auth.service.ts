import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5000/api/Auth';
  private tokenKey = 'hr_token';

  login(email: string, password: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, { email, password }).pipe(
      tap((res) => {
        const token = res?.token || res?.accessToken || '';
        if (token) {
          try { localStorage.setItem(this.tokenKey, token); } catch {}
        }
      })
    );
  }

  logout(): void {
    try { localStorage.removeItem(this.tokenKey); } catch {}
  }

  getToken(): string {
    try { return localStorage.getItem(this.tokenKey) || ''; } catch { return ''; }
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
