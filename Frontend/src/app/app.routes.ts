import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home';
import { MovieDetailComponent } from './components/movie-detail/movie-detail';
import { SeatSelectionComponent } from './components/seat-selection/seat-selection';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { BookingSuccessComponent } from './components/booking-success/booking-success';
import { AdminDashboardComponent } from './components/admin-dashboard/admin-dashboard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'movie/:id', component: MovieDetailComponent },
  { path: 'booking/:showId', component: SeatSelectionComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'booking-success', component: BookingSuccessComponent },
  { path: 'admin', component: AdminDashboardComponent },
  { path: '**', redirectTo: '' }
];
