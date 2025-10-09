<template>
  <div class="max-w-2xl">
    <div class="flex items-center justify-between mb-4">
      <h2 class="text-xl font-semibold">{{ isNew ? 'New Note' : 'Edit Note' }}</h2>
      <router-link to="/notes" class="text-sm text-gray-600">Back</router-link>
    </div>
    <form @submit.prevent="onSubmit" class="space-y-4 bg-white p-4 border rounded">
      <div>
        <label class="block text-sm mb-1">Title</label>
        <input v-model="title" class="w-full border rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500" required maxlength="255" />
      </div>
      <div>
        <label class="block text-sm mb-1">Contents</label>
        <textarea v-model="contents" class="w-full border rounded px-3 py-2 min-h-[200px] focus:outline-none focus:ring-2 focus:ring-blue-500"></textarea>
      </div>
      <div class="flex gap-2">
        <button type="submit" class="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700">Save</button>
        <button v-if="!isNew" @click.prevent="onDelete" class="text-red-600 hover:underline">Delete</button>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import api from '../services/api';
import { useNotifyStore } from '../stores/notify';

const route = useRoute();
const router = useRouter();
const idParam = route.params.id as string | undefined;
const isNew = computed(() => !idParam);
const notify = useNotifyStore();

const title = ref('');
const contents = ref('');

const load = async () => {
  if (!idParam) return;
  const { data } = await api.get(`/notes/${idParam}`);
  title.value = data.title;
  contents.value = data.contents || '';
};

const onSubmit = async () => {
  if (isNew.value) {
    await api.post('/notes', { title: title.value, contents: contents.value || null });
    // Inform user that the note was created
    notify.show('Note created', 'success');
  } else {
    await api.put(`/notes/${idParam}` , { title: title.value, contents: contents.value });
    // Inform user that the note was updated
    notify.show('Note updated', 'success');
  }
  router.push('/notes');
};

const onDelete = async () => {
  if (!idParam) return;
  if (!confirm('Delete this note?')) return;
  await api.delete(`/notes/${idParam}`);
  // Inform user that the note was deleted
  notify.show('Note deleted', 'success');
  router.push('/notes');
};

onMounted(load);
</script>

<style scoped></style>
