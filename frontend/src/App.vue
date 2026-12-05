<script setup lang="ts">
import { onMounted } from 'vue'
import { useAtmStore } from '@/stores/atm'
import AccountList from '@/components/AccountList.vue'
import OperationForm from '@/components/OperationForm.vue'
import TransactionHistory from '@/components/TransactionHistory.vue'

const store = useAtmStore()

onMounted(() => store.loadAccounts())
</script>

<template>
  <main class="container">
    <h1>ATM</h1>

    <p v-if="store.error" class="error" role="alert">{{ store.error }}</p>

    <AccountList />

    <div class="layout">
      <OperationForm />
      <TransactionHistory />
    </div>
  </main>
</template>

<style>
:root {
  --primary: #2563eb;
  --success: #15803d;
  --danger: #b91c1c;
  --muted: #6b7280;
  --border: #e5e7eb;
  font-family: system-ui, sans-serif;
  color: #111827;
  background: #f3f4f6;
}

body {
  margin: 0;
}

.container {
  max-width: 960px;
  margin: 0 auto;
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.layout {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1rem;
  align-items: start;
}

@media (min-width: 768px) {
  .layout {
    grid-template-columns: 1fr 2fr;
  }
}

.card {
  background: #fff;
  border: 1px solid var(--border);
  border-radius: 8px;
  padding: 1rem;
}

input,
select,
button {
  font: inherit;
  padding: 0.5rem;
}

button.primary {
  background: var(--primary);
  color: #fff;
  border: none;
  border-radius: 6px;
  cursor: pointer;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  margin: 0;
  padding: 0.75rem 1rem;
  border-radius: 6px;
  background: #fee2e2;
  color: var(--danger);
}

.visually-hidden {
  position: absolute;
  width: 1px;
  height: 1px;
  overflow: hidden;
  clip: rect(0 0 0 0);
}
</style>
