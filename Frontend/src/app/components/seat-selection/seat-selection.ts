import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MovieService } from '../../services/movie';
import { BookingService } from '../../services/booking';
import { AuthService } from '../../services/auth';
import { SeatLayout } from '../../models/movie.model';

@Component({
  selector: 'app-seat-selection',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './seat-selection.html',
  styleUrl: './seat-selection.css'
})
export class SeatSelectionComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private movieService = inject(MovieService);
  private bookingService = inject(BookingService);
  private auth = inject(AuthService);

  showId = signal<number>(0);
  seats = signal<SeatLayout[]>([]);
  selectedSeats = signal<SeatLayout[]>([]);
  loading = signal<boolean>(true);
  bookingInProgress = signal<boolean>(false);

  totalPrice = computed(() => this.selectedSeats().length * 10);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('showId'));
    if (id) {
      this.showId.set(id);
      this.fetchLayout();
    }
  }

  fetchLayout() {
    this.movieService.getSeatLayout(this.showId()).subscribe({
      next: (data) => {
        this.seats.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error fetching layout', err);
        this.loading.set(false);
      }
    });
  }

  toggleSeat(seat: SeatLayout) {
    if (seat.status === 'Sold') return;

    const current = this.selectedSeats();
    const index = current.findIndex(s => s.rowNumber === seat.rowNumber && s.seatNumber === seat.seatNumber);
    
    if (index > -1) {
      this.selectedSeats.set(current.filter((_, i) => i !== index));
    } else {
      this.selectedSeats.set([...current, seat]);
    }
  }

  isSelected(seat: SeatLayout): boolean {
    return this.selectedSeats().some(s => s.rowNumber === seat.rowNumber && s.seatNumber === seat.seatNumber);
  }

  getRows() {
    const rows = [...new Set(this.seats().map(s => s.rowNumber))];
    return rows.sort();
  }

  getSeatsByRow(row: string) {
    return this.seats().filter(s => s.rowNumber === row).sort((a, b) => a.seatNumber - b.seatNumber);
  }

  bookNow() {
    if (!this.auth.token()) {
      this.router.navigate(['/login']);
      return;
    }

    if (this.selectedSeats().length === 0) return;

    this.bookingInProgress.set(true);
    const bookingData = {
      showtimeId: this.showId(),
      seats: this.selectedSeats().map(s => ({
        rowNumber: s.rowNumber,
        seatNumber: s.seatNumber
      }))
    };

    this.bookingService.createBooking(bookingData).subscribe({
      next: (res) => {
        this.router.navigate(['/booking-success']);
      },
      error: (err) => {
        console.error('Booking failed', err);
        alert(err.error?.message || 'Booking failed. Please try again.');
        this.bookingInProgress.set(false);
      }
    });
  }
}
