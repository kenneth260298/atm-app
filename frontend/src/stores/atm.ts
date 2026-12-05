import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { ApiError, atmApi } from '@/api/atmApi'
import type { Account, Transaction } from '@/types/api'

export const useAtmStore = defineStore('atm', () => {
  const accounts = ref<Account[]>([])
  const selectedAccountId = ref<number | null>(null)
  const transactions = ref<Transaction[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  const selectedAccount = computed(() => accounts.value.find((a) => a.id === selectedAccountId.value) ?? null)

  /** Runs an API call with a shared loading flag and error message. Returns false if it failed. */
  async function run(action: () => Promise<void>): Promise<boolean> {
    isLoading.value = true
    error.value = null
    try {
      await action()
      return true
    } catch (e) {
      error.value = e instanceof ApiError ? e.message : 'Unexpected error.'
      return false
    } finally {
      isLoading.value = false
    }
  }

  function updateAccount(updated: Account) {
    accounts.value = accounts.value.map((a) => (a.id === updated.id ? updated : a))
  }

  async function refreshTransactions() {
    if (selectedAccountId.value !== null) {
      transactions.value = await atmApi.getTransactions(selectedAccountId.value)
    }
  }

  function loadAccounts() {
    return run(async () => {
      accounts.value = await atmApi.getAccounts()
      selectedAccountId.value ??= accounts.value[0]?.id ?? null
      await refreshTransactions()
    })
  }

  function selectAccount(accountId: number) {
    selectedAccountId.value = accountId
    return run(refreshTransactions)
  }

  function deposit(accountId: number, amount: number) {
    return run(async () => {
      updateAccount(await atmApi.deposit(accountId, amount))
      await refreshTransactions()
    })
  }

  function withdraw(accountId: number, amount: number) {
    return run(async () => {
      updateAccount(await atmApi.withdraw(accountId, amount))
      await refreshTransactions()
    })
  }

  function transfer(fromAccountId: number, toAccountId: number, amount: number) {
    return run(async () => {
      const result = await atmApi.transfer({ fromAccountId, toAccountId, amount })
      updateAccount(result.fromAccount)
      updateAccount(result.toAccount)
      await refreshTransactions()
    })
  }

  return {
    accounts,
    selectedAccountId,
    selectedAccount,
    transactions,
    isLoading,
    error,
    loadAccounts,
    selectAccount,
    deposit,
    withdraw,
    transfer,
  }
})
