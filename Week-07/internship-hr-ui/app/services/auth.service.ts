import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly key = 'hr_token';

  login(email: string, password: string): boolean {
    // TODO: replace with real /api/auth/login call later
    if (!email || !password) return false;
    try {
      localStorage.setItem(this.key, 'intern-demo-token');
    } catch {
      // SSR fallback
    }
    return true;
  }

  logout(): void {
    try {
      localStorage.removeItem(this.key);
    } catch {
      // SSR fallback
    }
  }

  isLoggedIn(): boolean {
    try {
      return !!localStorage.getItem(this.key);
    } catch {
      return false;
    }
  }
}
