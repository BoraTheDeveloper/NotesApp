<template>
  <div>
    <div class="flex items-center justify-between mb-4">
      <h2 class="text-xl font-semibold">Your Notes</h2>
      <router-link to="/notes/new" class="bg-green-600 text-white px-3 py-2 rounded">New Note</router-link>
    </div>

    <form @submit.prevent="onApplyFilters" class="mb-4 grid gap-2 md:grid-cols-3 items-center">
      <div class="flex gap-2 md:col-span-1">
        <input v-model="search" placeholder="Search title..." class="border px-3 py-2 rounded w-full focus:outline-none focus:ring-2 focus:ring-blue-500" />
        <button type="submit" class="border px-3 py-2 rounded bg-blue-600 text-white hover:bg-blue-700">Apply</button>
      </div>
      <div class="flex gap-2 md:justify-end">
        <select v-model="sortBy" class="border rounded px-2 py-2">
          <option value="createdAt">Newest</option>
          <option value="updatedAt">Recently Updated</option>
          <option value="title">Title</option>
        </select>
        <select v-model="order" class="border rounded px-2 py-2">
          <option value="desc">Desc</option>
          <option value="asc">Asc</option>
        </select>
      </div>
      <div class="flex gap-2 md:justify-end md:col-span-1">
        <button type="button" @click="prevPage" :disabled="page===1" class="border px-3 py-2 rounded disabled:opacity-50">Prev</button>
        <span class="self-center text-sm text-gray-600">Page {{ page }}</span>
        <button type="button" @click="nextPage" :disabled="!hasMore" class="border px-3 py-2 rounded disabled:opacity-50">Next</button>
      </div>
    </form>

    <div v-if="loading">Loading...</div>
    <div v-else-if="notes.length === 0" class="text-gray-600">No notes yet.</div>
    <ul class="grid md:grid-cols-2 gap-3">
      <li v-for="n in notes" :key="n.id" class="bg-white border rounded p-4 hover:shadow-sm">
        <router-link :to="`/notes/${n.id}`" class="font-medium hover:underline">{{ n.title }}</router-link>
        <div class="text-xs text-gray-500 mt-1">Created: {{ format(n.createdAt) }}</div>
        <div class="mt-3 flex gap-2">
          <router-link :to="`/notes/${n.id}`" class="text-blue-600 text-sm hover:underline">Edit</router-link>
          <button @click="onDelete(n.id)" class="text-red-600 text-sm hover:underline">Delete</button>
        </div>
      </li>
    </ul>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue';
import api from '../services/api';
import { useNotifyStore } from '../stores/notify';

interface NoteListItem { id: number; title: string; createdAt: string }

const notes = ref<NoteListItem[]>([]);
const loading = ref(false);
const search = ref('');
const notify = useNotifyStore();
// Sorting & pagination state
const sortBy = ref<'title'|'createdAt'|'updatedAt'>('createdAt');
const order = ref<'asc'|'desc'>('desc');
const page = ref(1);
const pageSize = ref(8);
const hasMore = ref(false); // naive hasMore: true if received pageSize items

// Fetch notes from backend with filters/sort/paging
const load = async () => {
  loading.value = true;
  try {
    const { data } = await api.get('/notes', {
      params: {
        search: search.value || undefined,
        sortBy: sortBy.value,
        order: order.value,
        page: page.value,
        pageSize: pageSize.value,
      },
    });
    notes.value = data || [];
    hasMore.value = (Array.isArray(notes.value) && notes.value.length === pageSize.value);
  } finally { loading.value = false; }
};

const onApplyFilters = async () => {
  // Reset to first page when filters/sort change
  page.value = 1;
  await load();
};

const nextPage = async () => {
  if (!hasMore.value) return;
  page.value += 1;
  await load();
};

const prevPage = async () => {
  if (page.value === 1) return;
  page.value -= 1;
  await load();
};

const onDelete = async (id: number) => {
  if (!confirm('Delete this note?')) return;
  await api.delete(`/notes/${id}`);
  await load();
  notify.show('Note deleted', 'success');
};

const format = (d: string) => new Date(d).toLocaleString();

onMounted(load);
</script>

<style scoped></style>
