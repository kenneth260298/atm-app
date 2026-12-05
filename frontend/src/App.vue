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
  <header class="app-header">
    <div class="container header-content">
      <span class="logo" aria-hidden="true">◆</span>
      <div>
        <h1>ATM</h1>
        <p>Personal banking</p>
      </div>
    </div>
  </header>

  <main class="container main">
    <p v-if="store.error" class="error" role="alert">
      <span aria-hidden="true">!</span>
      {{ store.error }}
    </p>

    <AccountList />

    <div class="layout">
      <OperationForm />
      <TransactionHistory />
    </div>
  </main>
</template>

<style>
:root {
  --bg: #f1f5f9;
  --surface: #ffffff;
  --surface-muted: #e2e8f0;
  --text: #0f172a;
  --muted: #64748b;
  --border: #e2e8f0;
  --accent: #4f46e5;
  --success: #15803d;
  --danger: #b91c1c;
  font-family:
    'Segoe UI',
    system-ui,
    -apple-system,
    sans-serif;
  color: var(--text);
  background: var(--bg);
}

body {
  margin: 0;
}

.container {
  max-width: 1040px;
  margin: 0 auto;
  padding: 0 1rem;
}

.app-header {
  background: linear-gradient(90deg, #0f172a, #1e293b);
  color: #fff;
  padding: 1.25rem 0 4.5rem;
}

.header-content {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.logo {
  display: grid;
  place-items: center;
  width: 42px;
  height: 42px;
  border-radius: 12px;
  background: var(--accent);
  font-size: 1.25rem;
}

.app-header h1 {
  margin: 0;
  font-size: 1.25rem;
  letter-spacing: 0.05em;
}

.app-header p {
  margin: 0;
  color: #94a3b8;
  font-size: 0.85rem;
}

/* Cards overlap the dark header band. */
.main {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
  margin-top: -3.5rem;
  padding-bottom: 2rem;
}

.layout {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1.5rem;
  align-items: start;
}

@media (min-width: 820px) {
  .layout {
    grid-template-columns: 2fr 3fr;
  }
}

.card {
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: 16px;
  padding: 1.5rem;
  box-shadow: 0 1px 3px rgb(15 23 42 / 0.06);
}

input,
select,
button {
  font: inherit;
  color: inherit;
}

select {
  padding: 0.6rem 0.75rem;
  border: 1px solid var(--border);
  border-radius: 10px;
  background: var(--surface);
}

button.primary {
  border: none;
  border-radius: 10px;
  background: var(--accent);
  color: #fff;
  cursor: pointer;
  transition: background 0.15s ease;
}

button.primary:hover:not(:disabled) {
  background: #4338ca;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin: 0;
  padding: 0.85rem 1rem;
  border-radius: 12px;
  background: #fef2f2;
  border: 1px solid #fecaca;
  color: var(--danger);
  box-shadow: 0 4px 12px -6px rgb(185 28 28 / 0.4);
}

.error span {
  display: grid;
  place-items: center;
  flex-shrink: 0;
  width: 24px;
  height: 24px;
  border-radius: 50%;
  background: var(--danger);
  color: #fff;
  font-weight: 700;
}

.visually-hidden {
  position: absolute;
  width: 1px;
  height: 1px;
  overflow: hidden;
  clip: rect(0 0 0 0);
  white-space: nowrap;
}
</style>
