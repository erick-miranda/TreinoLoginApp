import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { LoginComponent } from './components/login/login';
import { DashboardComponent } from './components/dashboard/dashboard';
import { UsuariosListaComponent } from './components/usuarios-lista/usuarios-lista';
import { UsuarioCadastroComponent } from './components/usuario-cadastro/usuario-cadastro';

@NgModule({
  declarations: [App, LoginComponent, DashboardComponent, UsuariosListaComponent, UsuarioCadastroComponent],
  imports: [BrowserModule, AppRoutingModule, FormsModule, ReactiveFormsModule],
  providers: [provideBrowserGlobalErrorListeners()],
  bootstrap: [App],
})
export class AppModule {}
