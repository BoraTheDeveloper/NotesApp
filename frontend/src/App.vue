<template>
  <div class="min-h-screen flex flex-col">
    <header class="border-b bg-white">
      <div class="max-w-5xl mx-auto px-4 py-3 flex items-center justify-between">
        <h1 class="text-xl font-semibold"><router-link to="/">Notes</router-link></h1>
        <nav class="flex items-center gap-3">
          <template v-if="isAuthed">
            <span class="text-sm text-gray-600">Hi, {{ username }}</span>
            <button class="text-sm text-red-600" @click="logout">Logout</button>
          </template>
          <template v-else>
            <router-link class="text-sm" to="/login">Login</router-link>
            <router-link class="text-sm" to="/register">Register</router-link>
          </template>
        </nav>
      </div>
    </header>
    <main class="flex-1 max-w-5xl mx-auto w-full px-4 py-6">
      <router-view />
    </main>
    <Toast />
  </div>
  
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia';
import { useAuthStore } from './stores/auth';
import Toast from './components/Toast.vue';
const auth = useAuthStore();
const { isAuthed, username } = storeToRefs(auth);
const logout = () => auth.logout();
</script>

<style scoped>
</style>
