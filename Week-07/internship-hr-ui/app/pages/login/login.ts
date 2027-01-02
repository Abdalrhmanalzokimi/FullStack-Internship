import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);

  email = '';
  password = '';
  errorMsg = '';

  onSubmit(): void {
    const ok = this.auth.login(this.email, this.password);
    if (!ok) {
      this.errorMsg = 'Please enter email and password.';
      return;
    }
    this.errorMsg = '';
    this.router.navigate(['/dashboard']);
  }
}
