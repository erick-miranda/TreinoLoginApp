import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Usuario } from '../../models/usuario';
import { UsuarioService } from '../../services/usuario';

@Component({
  selector: 'app-usuarios-lista',
  standalone: false,
  templateUrl: './usuarios-lista.html',
  styleUrl: './usuarios-lista.css',
})

export class UsuariosListaComponent implements OnInit {
  usuarios: Usuario[] = [];

  // Injetando o ChangeDetectorRef no construtor
  constructor(private usuarioService: UsuarioService,
    private cdr: ChangeDetectorRef) { }

  ngOnInit(): void {
    this.usuarioService.listar().subscribe({
      next: dados =>
      {
          this.usuarios = dados,
          this.cdr.detectChanges();   // Forçando o Angular a redesenhar a tela
      },
      error: () => alert('Erro ao carregar usuários.')
    });
  }
}
