import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-booking-success',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="container success-container animate-fade-in">
      <div class="success-card glass-panel">
        <div class="icon-wrapper">
          <i class="fas fa-check-circle"></i>
        </div>
        <h1>Booking Successful!</h1>
        <p>Your seats have been reserved. You will receive a confirmation email shortly.</p>
        <div class="actions">
          <a routerLink="/" class="btn-primary">Back to Home</a>
          
        </div>
      </div>
    </div>
  `,
  styles: [`
    .success-container {
      height: 70vh;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .success-card {
      text-align: center;
      padding: 4rem;
      max-width: 600px;
    }
    .icon-wrapper {
      font-size: 5rem;
      color: var(--success);
      margin-bottom: 2rem;
    }
    h1 {
      font-size: 3rem;
      margin-bottom: 1rem;
    }
    p {
      color: var(--text-secondary);
      font-size: 1.1rem;
      margin-bottom: 3rem;
    }
    .actions {
      display: flex;
      gap: 1.5rem;
      justify-content: center;
    }
    .btn-outline {
      padding: 0.75rem 1.5rem;
      border: 2px solid var(--primary-color);
      border-radius: 0.5rem;
      font-weight: 600;
      background: transparent;
      color: white;
    }
  `]
})
export class BookingSuccessComponent {}
