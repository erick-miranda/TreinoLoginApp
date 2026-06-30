import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: false,
  // imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})

export class LoginComponent {
  usuario = '';
  senha = '';

  constructor(private authService: AuthService, private router: Router) { }

  executarLogin() {
    this.authService.login(this.usuario, this.senha).subscribe({
      next: (res) => {
        localStorage.setItem('token', res.token);
        localStorage.setItem('nomeCompleto', res.nomeCompleto);
        localStorage.setItem('acessos', res.acessos);
        this.router.navigate(['/dashboard']);
      },
      error: (err) => alert('Erro: ' + err.error.mensagem)
    });
  }
}
