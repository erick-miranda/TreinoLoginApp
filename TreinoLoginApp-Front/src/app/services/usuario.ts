import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Usuario } from '../models/usuario';

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {
  private apiUrl = 'https://localhost:7010/api/Usuarios';

  constructor(private http: HttpClient) { }

  listar() {
    return this.http.get<Usuario[]>(this.apiUrl);
  }

  cadastrar(usuario: Usuario) {
    return this.http.post(this.apiUrl, usuario);
  }
}
