import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MovieService } from '../../services/movie';
import { Movie } from '../../models/movie.model';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class HomeComponent implements OnInit {
  private movieService = inject(MovieService);
  movies = signal<Movie[]>([]);
  loading = signal<boolean>(true);

  ngOnInit() {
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

  getPosterUrl(movie: Movie): string {
    const title = movie.title.toLowerCase();
    if (title.includes('interstellar')) {
      return 'https://substackcdn.com/image/fetch/$s_!7B_m!,f_auto,q_auto:good,fl_progressive:steep/https%3A%2F%2Fsubstack-post-media.s3.amazonaws.com%2Fpublic%2Fimages%2F4e914015-c791-48c7-865c-6c495968dcfb_957x535.png';
    }
    if (title.includes('rrr')) {
      return 'https://upload.wikimedia.org/wikipedia/en/d/d7/RRR_Poster.jpg';
    }
    if (title.includes('oppenheimer')) {
      return 'https://upload.wikimedia.org/wikipedia/en/4/4a/Oppenheimer_%28film%29.jpg';
    }
    return movie.posterUrl || 'https://images.unsplash.com/photo-1485846234645-a62644f84728?auto=format&fit=crop&q=80&w=500';
  }
}
