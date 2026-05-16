import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { ApiService } from './api';
import { AuthService } from './auth';
import { Movie, Showtime, SeatLayout } from '../models/movie.model';

@Injectable({
  providedIn: 'root'
})
export class MovieService {
  private http = inject(HttpClient);
  private api = inject(ApiService);
  private auth = inject(AuthService);

  private getHeaders() {
    return new HttpHeaders({
      'Authorization': `Bearer ${this.auth.token()}`
    });
  }

  getMovies() {
    return this.http.get<Movie[]>(`${this.api.baseUrl}/movies`);
  }

  getMovieById(id: number) {
    return this.http.get<Movie>(`${this.api.baseUrl}/movies/${id}`);
  }

  createMovie(movie: any) {
    return this.http.post<Movie>(`${this.api.baseUrl}/movies`, movie, { headers: this.getHeaders() });
  }

  updateMovie(id: number, movie: any) {
    return this.http.put<Movie>(`${this.api.baseUrl}/movies/${id}`, movie, { headers: this.getHeaders() });
  }

  deleteMovie(id: number) {
    return this.http.delete(`${this.api.baseUrl}/movies/${id}`, { headers: this.getHeaders() });
  }

  getShowtimesByMovie(movieId: number) {
    return this.http.get<Showtime[]>(`${this.api.baseUrl}/shows/movie/${movieId}`);
  }

  getSeatLayout(showId: number) {
    return this.http.get<SeatLayout[]>(`${this.api.baseUrl}/seats/show/${showId}`);
  }
}
