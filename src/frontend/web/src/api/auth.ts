import { apiFetch } from './client';

export interface RegisterResponse {
  id: string;
  username: string;
}

export interface AuthResponse {
  token: string;
}

export interface UserProfile {
  id: string;
  username: string;
  createdAtUtc: string;
}

export function register(username: string, password: string): Promise<RegisterResponse> {
  return apiFetch<RegisterResponse>('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
}

export function login(username: string, password: string): Promise<AuthResponse> {
  return apiFetch<AuthResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
}

export function getMe(): Promise<UserProfile> {
  return apiFetch<UserProfile>('/api/auth/me');
}
