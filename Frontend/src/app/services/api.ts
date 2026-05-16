import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  // Hardcoded for development as per backend launchSettings.json
  public baseUrl = 'http://localhost:5081/api';

  constructor() { }
}
