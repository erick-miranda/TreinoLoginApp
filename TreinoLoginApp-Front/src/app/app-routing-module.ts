import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { LoginComponent } from './components/login/login';
import { UsuariosListaComponent } from './components/usuarios-lista/usuarios-lista';
import { UsuarioCadastroComponent } from './components/usuario-cadastro/usuario-cadastro';
import { DashboardComponent } from './components/dashboard/dashboard';

import { authGuard } from './guards/auth-guard';

const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'usuarios', component: UsuariosListaComponent },
  { path: 'usuarios/novo', component: UsuarioCadastroComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [authGuard] },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
