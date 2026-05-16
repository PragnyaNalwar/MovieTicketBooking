import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MovieService } from '../../services/movie';
import { Movie, Showtime } from '../../models/movie.model';

@Component({
  selector: 'app-movie-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './movie-detail.html',
  styleUrl: './movie-detail.css'
})
export class MovieDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private movieService = inject(MovieService);
  
  movie = signal<Movie | null>(null);
  showtimes = signal<Showtime[]>([]);
  loading = signal<boolean>(true);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.fetchDetails(id);
    }
  }

  fetchDetails(id: number) {
    this.movieService.getMovieById(id).subscribe({
      next: (data) => {
        this.movie.set(data);
        this.fetchShowtimes(id);
      },
      error: (err) => {
        console.error('Error fetching movie', err);
        this.loading.set(false);
      }
    });
  }

  fetchShowtimes(id: number) {
    this.movieService.getShowtimesByMovie(id).subscribe({
      next: (data) => {
        this.showtimes.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error fetching showtimes', err);
        this.loading.set(false);
      }
    });
  }

  getPosterUrl(): string {
    const movie = this.movie();
    if (!movie) return '';
    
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
