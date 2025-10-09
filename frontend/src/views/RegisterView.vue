<template>
  <div class="max-w-md mx-auto bg-white shadow p-6 rounded">
    <h2 class="text-lg font-medium mb-4">Register</h2>
    <form @submit.prevent="onSubmit" class="space-y-3">
      <div>
        <label class="block text-sm mb-1">Username</label>
        <input v-model="username" class="w-full border rounded px-3 py-2" autocomplete="username" />
      </div>
      <div>
        <label class="block text-sm mb-1">Password</label>
        <input v-model="password" type="password" class="w-full border rounded px-3 py-2" autocomplete="new-password" />
      </div>
      <div>
        <label class="block text-sm mb-1">Confirm Password</label>
        <input v-model="confirmPassword" type="password" class="w-full border rounded px-3 py-2" autocomplete="new-password" />
      </div>
      <p v-if="auth.error" class="text-sm text-red-600">{{ auth.error }}</p>
      <button :disabled="auth.loading" class="w-full bg-blue-600 text-white py-2 rounded">Create account</button>
      <p class="text-sm text-center">Have an account? <router-link to="/login" class="text-blue-600">Login</router-link></p>
    </form>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '../stores/auth';

const auth = useAuthStore();
const router = useRouter();
const username = ref('');
const password = ref('');
const confirmPassword = ref('');

const onSubmit = async () => {
  if (await auth.register(username.value.trim(), password.value, confirmPassword.value)) {
    router.push('/notes');
  }
};
</script>

<style scoped></style>
