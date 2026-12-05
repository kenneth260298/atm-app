<script setup lang="ts">
import { useAtmStore } from '@/stores/atm'
import { formatDate, formatMoney } from '@/format'
import type { Transaction } from '@/types/api'

const store = useAtmStore()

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
  <section class="card">
    <h2>History</h2>
    <p v-if="store.transactions.length === 0" class="empty">No transactions yet.</p>
    <div v-else class="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>Date</th>
            <th>Description</th>
            <th class="number">Amount</th>
            <th class="number">Balance</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="t in store.transactions" :key="t.id">
            <td>{{ formatDate(t.createdAtUtc) }}</td>
            <td>{{ describe(t) }}</td>
            <td class="number" :class="isCredit(t) ? 'credit' : 'debit'">
              {{ isCredit(t) ? '+' : '−' }}{{ formatMoney(t.amount) }}
            </td>
            <td class="number">{{ formatMoney(t.balanceAfter) }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>

<style scoped>
h2 {
  margin-top: 0;
}

.table-wrapper {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th,
td {
  padding: 0.5rem;
  border-bottom: 1px solid var(--border);
  text-align: left;
  white-space: nowrap;
}

.number {
  text-align: right;
}

.credit {
  color: var(--success);
}

.debit {
  color: var(--danger);
}

.empty {
  color: var(--muted);
}
</style>
