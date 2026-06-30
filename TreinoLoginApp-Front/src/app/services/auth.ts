import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7010/api/Auth';
                  //https://localhost:7010/api/Auth/login

  constructor(private http: HttpClient) { }

  login(login: string, senha: string) {
    return this.http.post<any>(`${this.apiUrl}/login`, { login, senha });
  }

  salvarToken(token: string) {
    localStorage.setItem('token', token);
  }

  getToken() {
    return localStorage.getItem('token');
  }

  logout() {
    localStorage.removeItem('token');
  }

  estaAutenticado(): boolean {
    return !!this.getToken();
  }
}
