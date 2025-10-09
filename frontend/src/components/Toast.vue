<template>
  <transition name="fade">
    <div v-if="visible" class="fixed top-4 right-4 z-50">
      <div :class="boxClass" class="px-4 py-3 rounded shadow text-white min-w-[220px]">
        <span>{{ message }}</span>
      </div>
    </div>
  </transition>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { storeToRefs } from 'pinia';
import { useNotifyStore } from '../stores/notify';

const notify = useNotifyStore();
const { visible, message, type } = storeToRefs(notify);

const boxClass = computed(() => ({
  'bg-green-600': type.value === 'success',
  'bg-red-600': type.value === 'error',
  'bg-gray-800': type.value === 'info',
}));
</script>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity .2s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
