import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: '../login/login.css'
})
export class RegisterComponent {
  private auth = inject(AuthService);
  private router = inject(Router);

  userData = {
    name: '',
    email: '',
    password: ''
  };
  
  loading = signal<boolean>(false);
  error = signal<string>('');

  register() {
    this.loading.set(true);
    this.error.set('');
    
    this.auth.register(this.userData).subscribe({
      next: () => {
        this.loading.set(false);
        alert('Registration successful! Please login.');
        this.router.navigate(['/login']);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Registration failed');
        this.loading.set(false);
      }
    });
  }
}
