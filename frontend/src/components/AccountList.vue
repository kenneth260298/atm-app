<script setup lang="ts">
import { useAtmStore } from '@/stores/atm'
import { formatMoney } from '@/format'

const store = useAtmStore()
</script>

<template>
  <section class="accounts">
    <button
      v-for="account in store.accounts"
      :key="account.id"
      type="button"
      class="card account"
      :class="{ selected: account.id === store.selectedAccountId }"
      :aria-pressed="account.id === store.selectedAccountId"
      :disabled="store.isLoading"
      @click="store.selectAccount(account.id)"
    >
      <span class="name">{{ account.name }}</span>
      <span class="balance">{{ formatMoney(account.balance) }}</span>
    </button>
  </section>
</template>

<style scoped>
.accounts {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1rem;
}

.account {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
  text-align: left;
  cursor: pointer;
  font: inherit;
}

.account.selected {
  border-color: var(--primary);
  box-shadow: 0 0 0 2px var(--primary);
}

.name {
  color: var(--muted);
}

.balance {
  font-size: 1.75rem;
  font-weight: 600;
}
</style>
