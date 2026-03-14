import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { tap, catchError, map } from 'rxjs/operators';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  user: {
    username: string;
    role: string;
  };
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:8080/api/auth/login';
  private tokenSubject = new BehaviorSubject<string | null>(this.getToken());
  public token$ = this.tokenSubject.asObservable();

  // Hardcoded demo users
  private readonly demoUsers = {
    admin: { password: 'admin123', role: 'Admin' },
    customer: { password: 'customer123', role: 'Customer' }
  };

  constructor(private http: HttpClient) {}

  // Login user
  login(credentials: LoginRequest): Observable<AuthResponse> {
    // Try external API first
    return this.http.post<AuthResponse>(this.apiUrl, credentials).pipe(
      tap(response => {
        this.setToken(response.token);
        this.tokenSubject.next(response.token);
      }),
      catchError(() => {
        // Fallback to demo credentials if API is not available
        return this.loginWithDemoCredentials(credentials);
      })
    );
  }

  // Fallback login with demo credentials
  private loginWithDemoCredentials(credentials: LoginRequest): Observable<AuthResponse> {
    const user = this.demoUsers[credentials.username as keyof typeof this.demoUsers];

    if (user && user.password === credentials.password) {
      const token = this.generateDemoToken(credentials.username, user.role);
      const response: AuthResponse = {
        token,
        user: {
          username: credentials.username,
          role: user.role
        }
      };
      this.setToken(token);
      this.tokenSubject.next(token);
      return of(response);
    }

    return new Observable(observer => {
      observer.error({ message: 'Invalid credentials' });
    });
  }

  // Generate a simple JWT-like token for demo purposes
  private generateDemoToken(username: string, role: string): string {
    const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
    const payload = btoa(JSON.stringify({
      username,
      role,
      iat: Math.floor(Date.now() / 1000),
      exp: Math.floor(Date.now() / 1000) + 86400
    }));
    const signature = btoa('demo-secret');
    return `${header}.${payload}.${signature}`;
  }

  // Logout user
  logout(): void {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('user_role');
    this.tokenSubject.next(null);
  }

  // Get token from localStorage
  getToken(): string | null {
    return localStorage.getItem('auth_token');
  }

  // Set token in localStorage
  private setToken(token: string): void {
    localStorage.setItem('auth_token', token);
  }

  // Check if user is authenticated
  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  // Get current token as observable
  getTokenObservable(): Observable<string | null> {
    return this.token$;
  }

  // Get user role
  getUserRole(): string | null {
    try {
      const token = this.getToken();
      if (!token) return null;
      const parts = token.split('.');
      if (parts.length !== 3) return null;
      const payload = JSON.parse(atob(parts[1]));
      return payload.role || null;
    } catch {
      return null;
    }
  }

  // Get username
  getUsername(): string | null {
    try {
      const token = this.getToken();
      if (!token) return null;
      const parts = token.split('.');
      if (parts.length !== 3) return null;
      const payload = JSON.parse(atob(parts[1]));
      return payload.username || null;
    } catch {
      return null;
    }
  }
}

