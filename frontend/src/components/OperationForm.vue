<script setup lang="ts">
import { computed, ref } from 'vue'
import { useAtmStore } from '@/stores/atm'
import { formatMoney } from '@/format'

type Operation = 'deposit' | 'withdraw' | 'transfer'

const operations: { value: Operation; label: string }[] = [
  { value: 'deposit', label: 'Deposit' },
  { value: 'withdraw', label: 'Withdraw' },
  { value: 'transfer', label: 'Transfer' },
]

const quickAmounts = [20, 50, 100, 500]

const store = useAtmStore()

const operation = ref<Operation>('deposit')
const amount = ref<number | null>(null)
const toAccountId = ref<number | null>(null)
const successMessage = ref<string | null>(null)

const otherAccounts = computed(() => store.accounts.filter((a) => a.id !== store.selectedAccountId))
const destinationId = computed(() => toAccountId.value ?? otherAccounts.value[0]?.id ?? null)

const submitLabel = computed(() => {
  const label = operations.find((o) => o.value === operation.value)!.label
  return amount.value ? `${label} ${formatMoney(amount.value)}` : label
})

async function submit() {
  const accountId = store.selectedAccountId
  if (accountId === null || amount.value === null) return

  successMessage.value = null
  let succeeded: boolean

  if (operation.value === 'deposit') {
    succeeded = await store.deposit(accountId, amount.value)
  } else if (operation.value === 'withdraw') {
    succeeded = await store.withdraw(accountId, amount.value)
  } else {
    if (destinationId.value === null) return
    succeeded = await store.transfer(accountId, destinationId.value, amount.value)
  }

  if (succeeded) {
    successMessage.value = `${submitLabel.value} completed.`
    amount.value = null
  }
}
</script>

<template>
  <form class="card form" @submit.prevent="submit">
    <header>
      <h2>New operation</h2>
      <p class="subtitle">From {{ store.selectedAccount?.name ?? '…' }}</p>
    </header>

    <fieldset class="segmented" :disabled="store.isLoading">
      <legend class="visually-hidden">Operation</legend>
      <label v-for="op in operations" :key="op.value" :class="{ active: operation === op.value }">
        <input v-model="operation" type="radio" name="operation" :value="op.value" class="visually-hidden" />
        {{ op.label }}
      </label>
    </fieldset>

    <label v-if="operation === 'transfer'" class="field">
      <span class="field-label">To account</span>
      <select v-model.number="toAccountId" :disabled="store.isLoading">
        <option v-for="account in otherAccounts" :key="account.id" :value="account.id">
          {{ account.name }} · {{ formatMoney(account.balance) }}
        </option>
      </select>
    </label>

    <label class="field">
      <span class="field-label">Amount</span>
      <span class="amount-input">
        <span class="currency">$</span>
        <input
          v-model.number="amount"
          type="number"
          inputmode="decimal"
          min="0.01"
          max="10000"
          step="0.01"
          placeholder="0.00"
          required
          :disabled="store.isLoading"
        />
      </span>
    </label>

    <div class="quick-amounts">
      <button
        v-for="value in quickAmounts"
        :key="value"
        type="button"
        class="chip"
        :class="{ active: amount === value }"
        :disabled="store.isLoading"
        @click="amount = value"
      >
        ${{ value }}
      </button>
    </div>

    <button type="submit" class="primary" :disabled="store.isLoading || store.selectedAccountId === null">
      {{ store.isLoading ? 'Processing…' : submitLabel }}
    </button>

    <p v-if="successMessage && !store.error" class="success" role="status">✓ {{ successMessage }}</p>
  </form>
</template>

<style scoped>
.form {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

h2 {
  margin: 0;
  font-size: 1.1rem;
}

.subtitle {
  margin: 0.25rem 0 0;
  color: var(--muted);
  font-size: 0.9rem;
}

.segmented {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 4px;
  margin: 0;
  padding: 4px;
  border: none;
  border-radius: 10px;
  background: var(--surface-muted);
}

.segmented label {
  padding: 0.5rem;
  border-radius: 8px;
  text-align: center;
  font-weight: 500;
  color: var(--muted);
  cursor: pointer;
  transition: background 0.15s ease;
}

.segmented label.active {
  background: var(--surface);
  color: var(--text);
  box-shadow: 0 1px 3px rgb(15 23 42 / 0.15);
}

/* Keyboard users still need to see which option has focus. */
.segmented label:has(input:focus-visible) {
  outline: 2px solid var(--accent);
}

.field {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
}

.field-label {
  font-size: 0.8rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  color: var(--muted);
}

.amount-input {
  display: flex;
  align-items: center;
  border: 1px solid var(--border);
  border-radius: 10px;
  padding: 0 0.75rem;
  background: var(--surface);
}

.amount-input:focus-within {
  border-color: var(--accent);
  box-shadow: 0 0 0 3px rgb(79 70 229 / 0.2);
}

.currency {
  font-size: 1.5rem;
  color: var(--muted);
}

.amount-input input {
  flex: 1;
  min-width: 0;
  border: none;
  outline: none;
  background: transparent;
  font-size: 1.75rem;
  font-weight: 600;
  font-variant-numeric: tabular-nums;
}

/* Hide the browser's number spinners; quick amounts replace them. */
.amount-input input::-webkit-inner-spin-button,
.amount-input input::-webkit-outer-spin-button {
  -webkit-appearance: none;
  margin: 0;
}

.amount-input input[type='number'] {
  -moz-appearance: textfield;
  appearance: textfield;
}

.quick-amounts {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 0.5rem;
}

.chip {
  border: 1px solid var(--border);
  border-radius: 999px;
  background: var(--surface);
  cursor: pointer;
  font-weight: 500;
}

.chip:hover:not(:disabled),
.chip.active {
  border-color: var(--accent);
  color: var(--accent);
}

.primary {
  padding: 0.85rem;
  font-weight: 600;
}

.success {
  margin: 0;
  padding: 0.6rem 0.75rem;
  border-radius: 8px;
  background: #dcfce7;
  color: var(--success);
  font-size: 0.9rem;
}
</style>
