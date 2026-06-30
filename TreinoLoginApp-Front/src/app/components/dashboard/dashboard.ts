import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  // imports: [FormsModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})

export class DashboardComponent {
  nomeCompleto = localStorage.getItem('nomeCompleto');
  acessos = localStorage.getItem('acessos');

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  logoff() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
