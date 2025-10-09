import { defineStore } from 'pinia';
import api from '../services/api';

export interface User { id: number; username: string }

interface State {
  user: User | null;
  initialized: boolean;
  loading: boolean;
  error: string | null;
}

export const useAuthStore = defineStore('auth', {
  state: (): State => ({ user: null, initialized: false, loading: false, error: null }),
  getters: {
    isAuthed: (s) => !!s.user,
    username: (s) => s.user?.username || '',
  },
  actions: {
    async init() {
      // restore from localStorage; cookie is HttpOnly so we can't read token
      const raw = localStorage.getItem('auth_user');
      if (raw) this.user = JSON.parse(raw);
      this.initialized = true;
    },
    setUser(user: User | null) {
      this.user = user;
      if (user) localStorage.setItem('auth_user', JSON.stringify(user));
      else localStorage.removeItem('auth_user');
    },
    async register(username: string, password: string, confirmPassword: string) {
      this.loading = true; this.error = null;
      try {
        const { data } = await api.post('/auth/register', { username, password, confirmPassword });
        if (data?.user) this.setUser(data.user);
        return true;
      } catch (e: any) {
        this.error = e?.response?.data?.message || 'Registration failed';
        return false;
      } finally { this.loading = false; }
    },
    async login(username: string, password: string) {
      this.loading = true; this.error = null;
      try {
        const { data } = await api.post('/auth/login', { username, password });
        if (data?.user) this.setUser(data.user);
        return true;
      } catch (e: any) {
        this.error = e?.response?.data?.message || 'Login failed';
        return false;
      } finally { this.loading = false; }
    },
    async logout() {
      try { await api.post('/auth/logout'); } catch {}
      this.setUser(null);
      window.location.href = '/login';
    },
  },
});
