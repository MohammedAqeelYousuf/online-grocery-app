import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';

export interface LoginRequest {
  username: string;
  password: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Simple hardcoded demo users
  private readonly demoUsers: { [key: string]: string } = {
    admin: 'admin123',
    customer: 'customer123'
  };

  login(credentials: LoginRequest): Observable<{ username: string }> {
    const { username, password } = credentials;

    // Validate against demo users
    if (this.demoUsers[username] === password) {
      localStorage.setItem('currentUser', username);
      return of({ username });
    }

    return throwError(() => ({ message: 'Invalid credentials' }));
  }

  logout(): void {
    localStorage.removeItem('currentUser');
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('currentUser');
  }

  getUsername(): string | null {
    return localStorage.getItem('currentUser');
  }
}

