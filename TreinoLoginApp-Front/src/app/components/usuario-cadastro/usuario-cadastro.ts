import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';
import { UsuarioService } from '../../services/usuario';

@Component({
  selector: 'app-usuario-cadastro',
  standalone: false,
  // imports: [FormsModule],
  templateUrl: './usuario-cadastro.html',
  styleUrl: './usuario-cadastro.css',
})

export class UsuarioCadastroComponent {
  form: FormGroup;

  constructor(
    private fb: FormBuilder,
    private usuarioService: UsuarioService,
    private router: Router
  ) {
    this.form = this.fb.group({
      login: [''],
      senha: [''],
      nomeCompleto: [''],
      email: ['', [Validators.email]]
    });
  }

  salvar() {
    if (this.form.invalid) return;

    this.usuarioService.cadastrar(this.form.value).subscribe({
      next: () => {
        alert('Registro incluído com sucesso.');
        this.router.navigate(['/login']);
      },
      error: err => alert('Erro: ' + err.error.mensagem)
    });
  }
}


