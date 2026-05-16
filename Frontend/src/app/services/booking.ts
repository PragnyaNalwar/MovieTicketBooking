import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { ApiService } from './api';
import { AuthService } from './auth';

@Injectable({
  providedIn: 'root'
})
export class BookingService {
  private http = inject(HttpClient);
  private api = inject(ApiService);
  private auth = inject(AuthService);

  private getHeaders() {
    return new HttpHeaders({
      'Authorization': `Bearer ${this.auth.token()}`
    });
  }

  createBooking(bookingData: any) {
    return this.http.post(`${this.api.baseUrl}/bookings`, bookingData, {
      headers: this.getHeaders()
    });
  }
}
