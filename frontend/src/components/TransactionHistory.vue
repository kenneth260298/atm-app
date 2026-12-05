<script setup lang="ts">
import { useAtmStore } from '@/stores/atm'
import { formatDate, formatMoney } from '@/format'
import type { Transaction, TransactionType } from '@/types/api'

const store = useAtmStore()

const icons: Record<TransactionType, string> = {
  Deposit: '↓',
  Withdrawal: '↑',
  TransferIn: '⇄',
  TransferOut: '⇄',
}

const accountName = (id: number | null) => store.accounts.find((a) => a.id === id)?.name ?? `#${id}`

function describe(t: Transaction): string {
  switch (t.type) {
    case 'Deposit':
      return 'Deposit'
    case 'Withdrawal':
      return 'Withdrawal'
    case 'TransferIn':
      return `Transfer from ${accountName(t.counterpartyAccountId)}`
    case 'TransferOut':
      return `Transfer to ${accountName(t.counterpartyAccountId)}`
  }
}

const isCredit = (t: Transaction) => t.type === 'Deposit' || t.type === 'TransferIn'
</script>

<template>
  <section class="card history">
    <header>
      <h2>Activity</h2>
      <span class="count">{{ store.transactions.length }} transactions</span>
    </header>

    <div v-if="store.transactions.length === 0" class="empty">
      <span class="empty-icon">◎</span>
      <p>No transactions yet.</p>
      <p class="hint">Your deposits, withdrawals and transfers will appear here.</p>
    </div>

    <ul v-else>
      <li v-for="t in store.transactions" :key="t.id">
        <span class="icon" :class="isCredit(t) ? 'credit' : 'debit'" aria-hidden="true">{{ icons[t.type] }}</span>
        <span class="details">
          <span class="description">{{ describe(t) }}</span>
          <span class="date">{{ formatDate(t.createdAtUtc) }}</span>
        </span>
        <span class="amounts">
          <span class="amount" :class="isCredit(t) ? 'credit' : 'debit'">
            {{ isCredit(t) ? '+' : '−' }}{{ formatMoney(t.amount) }}
          </span>
          <span class="balance-after">Balance {{ formatMoney(t.balanceAfter) }}</span>
        </span>
      </li>
    </ul>
  </section>
</template>

<style scoped>
header {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
  margin-bottom: 0.5rem;
}

h2 {
  margin: 0;
  font-size: 1.1rem;
}

.count {
  color: var(--muted);
  font-size: 0.85rem;
}

ul {
  list-style: none;
  margin: 0;
  padding: 0;
  max-height: 480px;
  overflow-y: auto;
}

li {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem 0;
  border-bottom: 1px solid var(--border);
}

li:last-child {
  border-bottom: none;
}

.icon {
  flex-shrink: 0;
  display: grid;
  place-items: center;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  font-size: 1.1rem;
  font-weight: 700;
}

.icon.credit {
  background: #dcfce7;
}

.icon.debit {
  background: #fee2e2;
}

.details,
.amounts {
  display: flex;
  flex-direction: column;
  gap: 0.15rem;
}

.details {
  flex: 1;
  min-width: 0;
}

.description {
  font-weight: 500;
}

.date,
.balance-after {
  color: var(--muted);
  font-size: 0.8rem;
}

.amounts {
  align-items: flex-end;
  font-variant-numeric: tabular-nums;
}

.amount {
  font-weight: 600;
}

.credit {
  color: var(--success);
}

.debit {
  color: var(--danger);
}

.empty {
  padding: 2.5rem 1rem;
  text-align: center;
  color: var(--muted);
}

.empty p {
  margin: 0.25rem 0;
}

.empty-icon {
  font-size: 2rem;
}

.hint {
  font-size: 0.85rem;
}
</style>
