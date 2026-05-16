export interface Movie {
  id: number;
  title: string;
  description: string;
  durationMinutes: number;
  language: string;
  posterUrl: string;
  createdAt: string;
}

export interface Showtime {
  id: number;
  movieId: number;
  movieTitle: string;
  showDate: string;
  startTime: string;
  hallName: string;
  basePrice: number;
}

export interface SeatLayout {
  rowNumber: string;
  seatNumber: number;
  seatType: string;
  status: string; // "Available" or "Sold"
}
