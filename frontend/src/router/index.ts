import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore } from '../stores/auth';

const LoginView = () => import('../views/LoginView.vue');
const RegisterView = () => import('../views/RegisterView.vue');
const NotesListView = () => import('../views/NotesListView.vue');
const NoteEditorView = () => import('../views/NoteEditorView.vue');

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/notes' },
    { path: '/login', component: LoginView, meta: { guestOnly: true } },
    { path: '/register', component: RegisterView, meta: { guestOnly: true } },
    { path: '/notes', component: NotesListView, meta: { requiresAuth: true } },
    { path: '/notes/new', component: NoteEditorView, meta: { requiresAuth: true } },
    { path: '/notes/:id', component: NoteEditorView, meta: { requiresAuth: true } },
  ],
});

router.beforeEach(async (to) => {
  const auth = useAuthStore();
  if (!auth.initialized) await auth.init();
  if (to.meta.requiresAuth && !auth.isAuthed) return { path: '/login' };
  if (to.meta.guestOnly && auth.isAuthed) return { path: '/notes' };
});

export default router;
