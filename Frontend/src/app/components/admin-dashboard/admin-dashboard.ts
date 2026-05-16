import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MovieService } from '../../services/movie';
import { Movie } from '../../models/movie.model';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboardComponent implements OnInit {
  private movieService = inject(MovieService);
  
  movies = signal<Movie[]>([]);
  loading = signal<boolean>(true);
  isEditing = signal<boolean>(false);
  
  currentMovie = {
    id: 0,
    title: '',
    description: '',
    durationMinutes: 120,
    language: 'English',
    posterUrl: ''
  };

  ngOnInit() {
    this.fetchMovies();
  }

  fetchMovies() {
    this.loading.set(true);
    this.movieService.getMovies().subscribe({
      next: (data) => {
        this.movies.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error fetching movies', err);
        this.loading.set(false);
      }
    });
  }

  resetForm() {
    this.currentMovie = {
      id: 0,
      title: '',
      description: '',
      durationMinutes: 120,
      language: 'English',
      posterUrl: ''
    };
    this.isEditing.set(false);
  }

  editMovie(movie: Movie) {
    this.currentMovie = { ...movie };
    this.isEditing.set(true);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  saveMovie() {
    if (this.isEditing()) {
      this.movieService.updateMovie(this.currentMovie.id, this.currentMovie).subscribe({
        next: () => {
          this.fetchMovies();
          this.resetForm();
          alert('Movie updated successfully!');
        }
      });
    } else {
      this.movieService.createMovie(this.currentMovie).subscribe({
        next: () => {
          this.fetchMovies();
          this.resetForm();
          alert('Movie created successfully!');
        }
      });
    }
  }

  deleteMovie(id: number) {
    if (confirm('Are you sure you want to delete this movie?')) {
      this.movieService.deleteMovie(id).subscribe({
        next: () => {
          this.fetchMovies();
          alert('Movie deleted successfully!');
        }
      });
    }
  }
}
