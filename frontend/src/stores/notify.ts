import { defineStore } from 'pinia';
import { ref } from 'vue';

export type NotifyType = 'success' | 'error' | 'info';

export const useNotifyStore = defineStore('notify', () => {
  const message = ref<string | null>(null);
  const type = ref<NotifyType>('info');
  const visible = ref(false);
  let timer: number | undefined;

  function show(msg: string, t: NotifyType = 'info', duration = 2500) {
    message.value = msg;
    type.value = t;
    visible.value = true;
    if (timer) window.clearTimeout(timer);
    timer = window.setTimeout(() => {
      visible.value = false;
      message.value = null;
    }, duration);
  }

  return { message, type, visible, show };
});
