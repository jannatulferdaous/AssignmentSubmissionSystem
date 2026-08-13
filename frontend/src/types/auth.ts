export type Role = "Admin" | "Teacher" | "Student";

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  userId: number;
  fullName: string;
  email: string;
  role: Role;
  expiresAt: string;
}

export interface JwtPayload {
  sub: string;
  email: string;
  name: string;
  role: Role;
  exp: number;
}
