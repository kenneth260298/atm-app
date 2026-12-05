<script setup lang="ts">
import { useAtmStore } from '@/stores/atm'
import { formatMoney } from '@/format'

const store = useAtmStore()

const maskedNumber = (id: number) => `•••• ${String(id).padStart(4, '0')}`
</script>

<template>
  <section class="accounts" aria-label="Accounts">
    <button
      v-for="(account, index) in store.accounts"
      :key="account.id"
      type="button"
      class="account"
      :class="[`variant-${index % 2}`, { selected: account.id === store.selectedAccountId }]"
      :aria-pressed="account.id === store.selectedAccountId"
      :disabled="store.isLoading"
      @click="store.selectAccount(account.id)"
    >
      <span class="top">
        <span class="name">{{ account.name }}</span>
        <span v-if="account.id === store.selectedAccountId" class="badge">Selected</span>
      </span>
      <span class="label">Available balance</span>
      <span class="balance">{{ formatMoney(account.balance) }}</span>
      <span class="number">{{ maskedNumber(account.id) }}</span>
    </button>
  </section>
</template>

<style scoped>
.accounts {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
  gap: 1rem;
}

.account {
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
  min-height: 170px;
  padding: 1.25rem 1.5rem;
  border: none;
  border-radius: 16px;
  color: #fff;
  text-align: left;
  cursor: pointer;
  overflow: hidden;
  box-shadow: 0 10px 25px -10px rgb(15 23 42 / 0.5);
  transition:
    transform 0.15s ease,
    box-shadow 0.15s ease,
    opacity 0.15s ease;
  opacity: 0.75;
}

/* Decorative circle, like the shine on a bank card. */
.account::after {
  content: '';
  position: absolute;
  right: -60px;
  top: -60px;
  width: 180px;
  height: 180px;
  border-radius: 50%;
  background: rgb(255 255 255 / 0.12);
}

.variant-0 {
  background: linear-gradient(135deg, #1e3a8a, #4f46e5);
}

.variant-1 {
  background: linear-gradient(135deg, #065f46, #0d9488);
}

.account:hover:not(:disabled),
.account.selected {
  opacity: 1;
  transform: translateY(-2px);
}

.account.selected {
  box-shadow:
    0 0 0 3px var(--bg),
    0 0 0 5px var(--accent),
    0 14px 30px -12px rgb(15 23 42 / 0.6);
}

.top {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.name {
  font-size: 1.1rem;
  font-weight: 600;
}

.badge {
  font-size: 0.7rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  padding: 0.2rem 0.5rem;
  border-radius: 999px;
  background: rgb(255 255 255 / 0.2);
}

.label {
  margin-top: auto;
  font-size: 0.8rem;
  opacity: 0.8;
}

.balance {
  font-size: 2rem;
  font-weight: 700;
  font-variant-numeric: tabular-nums;
}

.number {
  font-family: ui-monospace, monospace;
  letter-spacing: 0.1em;
  opacity: 0.8;
}
</style>
