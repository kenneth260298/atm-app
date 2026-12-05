<script setup lang="ts">
import { computed, ref } from 'vue'
import { useAtmStore } from '@/stores/atm'

type Operation = 'deposit' | 'withdraw' | 'transfer'

const store = useAtmStore()

const operation = ref<Operation>('deposit')
const amount = ref<number | null>(null)
const toAccountId = ref<number | null>(null)
const successMessage = ref<string | null>(null)

const otherAccounts = computed(() => store.accounts.filter((a) => a.id !== store.selectedAccountId))
const destinationId = computed(() => toAccountId.value ?? otherAccounts.value[0]?.id ?? null)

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
    successMessage.value = 'Operation completed.'
    amount.value = null
  }
}
</script>

<template>
  <form class="card form" @submit.prevent="submit">
    <h2>{{ store.selectedAccount?.name ?? 'Account' }}</h2>

    <fieldset class="operations" :disabled="store.isLoading">
      <legend class="visually-hidden">Operation</legend>
      <label><input v-model="operation" type="radio" value="deposit" /> Deposit</label>
      <label><input v-model="operation" type="radio" value="withdraw" /> Withdraw</label>
      <label><input v-model="operation" type="radio" value="transfer" /> Transfer</label>
    </fieldset>

    <label v-if="operation === 'transfer'">
      To account
      <select v-model.number="toAccountId" :disabled="store.isLoading">
        <option v-for="account in otherAccounts" :key="account.id" :value="account.id">
          {{ account.name }}
        </option>
      </select>
    </label>

    <label>
      Amount
      <input
        v-model.number="amount"
        type="number"
        min="0.01"
        max="10000"
        step="0.01"
        placeholder="0.00"
        required
        :disabled="store.isLoading"
      />
    </label>

    <button type="submit" class="primary" :disabled="store.isLoading || store.selectedAccountId === null">
      {{ store.isLoading ? 'Processing…' : 'Confirm' }}
    </button>

    <p v-if="successMessage && !store.error" class="success" role="status">{{ successMessage }}</p>
  </form>
</template>

<style scoped>
.form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.form h2 {
  margin: 0;
}

.operations {
  display: flex;
  flex-wrap: wrap;
  gap: 1rem;
  border: none;
  padding: 0;
  margin: 0;
}

label {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.operations label {
  flex-direction: row;
  align-items: center;
}

.success {
  margin: 0;
  color: var(--success);
}
</style>
