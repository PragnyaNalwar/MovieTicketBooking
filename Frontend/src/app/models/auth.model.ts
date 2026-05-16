export interface LoginResponse {
  token: string;
  user: {
    id: number;
    email: string;
    fullName: string;
    role: string;
  };
}

export interface AuthState {
  token: string | null;
  user: any | null;
  isAuthenticated: boolean;
}
