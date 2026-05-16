import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ApiService } from './api';
import { tap } from 'rxjs';

export interface AuthResponse {
  token: string;
  name: string;
  email: string;
  role: string;
  creditBalance: number;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private api = inject(ApiService);
  
  public currentUser = signal<AuthResponse | null>(null);
  public token = signal<string | null>(localStorage.getItem('token'));

  constructor() {
    const savedUser = localStorage.getItem('user');
    if (savedUser) {
      try {
        this.currentUser.set(JSON.parse(savedUser));
      } catch (e) {
        localStorage.removeItem('user');
      }
    }
  }

  login(credentials: any) {
    return this.http.post<AuthResponse>(`${this.api.baseUrl}/auth/login`, credentials).pipe(
      tap(res => {
        this.token.set(res.token);
        this.currentUser.set(res);
        localStorage.setItem('token', res.token);
        localStorage.setItem('user', JSON.stringify(res));
      })
    );
  }

  register(userData: any) {
    return this.http.post<AuthResponse>(`${this.api.baseUrl}/auth/register`, userData);
  }

  logout() {
    this.token.set(null);
    this.currentUser.set(null);
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  }

  isAuthenticated(): boolean {
    return !!this.token();
  }

  isAdmin(): boolean {
    const user = this.currentUser();
    // Check both 'Admin' and 'admin' just in case
    return user?.role?.toLowerCase() === 'admin';
  }
}
