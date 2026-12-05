import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { ApiError, atmApi } from '@/api/atmApi'
import { useAtmStore } from '@/stores/atm'
import type { Account, Transaction } from '@/types/api'

// Replace only the HTTP calls; keep the real ApiError class.
vi.mock('@/api/atmApi', async (importOriginal) => {
  const original = await importOriginal<typeof import('@/api/atmApi')>()
  return {
    ...original,
    atmApi: {
      getAccounts: vi.fn(),
      getTransactions: vi.fn(),
      deposit: vi.fn(),
      withdraw: vi.fn(),
      transfer: vi.fn(),
    },
  }
})

const api = vi.mocked(atmApi)

const checking: Account = { id: 1, name: 'Checking', balance: 1000 }
const savings: Account = { id: 2, name: 'Savings', balance: 5000 }

const deposit: Transaction = {
  id: 1,
  accountId: 1,
  type: 'Deposit',
  amount: 100,
  balanceAfter: 1100,
  counterpartyAccountId: null,
  createdAtUtc: '2026-01-01T10:00:00Z',
}

describe('atm store', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.resetAllMocks()
    api.getAccounts.mockResolvedValue([checking, savings])
    api.getTransactions.mockResolvedValue([])
  })

  it('loads accounts and selects the first one with its history', async () => {
    api.getTransactions.mockResolvedValue([deposit])
    const store = useAtmStore()

    await store.loadAccounts()

    expect(store.accounts).toEqual([checking, savings])
    expect(store.selectedAccountId).toBe(1)
    expect(store.transactions).toEqual([deposit])
    expect(api.getTransactions).toHaveBeenCalledWith(1)
  })

  it('updates the balance and refreshes the history after a deposit', async () => {
    const store = useAtmStore()
    await store.loadAccounts()
    api.deposit.mockResolvedValue({ ...checking, balance: 1100 })
    api.getTransactions.mockResolvedValue([deposit])

    const succeeded = await store.deposit(1, 100)

    expect(succeeded).toBe(true)
    expect(store.accounts[0]?.balance).toBe(1100)
    expect(store.transactions).toEqual([deposit])
  })

  it('updates both accounts after a transfer', async () => {
    const store = useAtmStore()
    await store.loadAccounts()
    api.transfer.mockResolvedValue({
      fromAccount: { ...checking, balance: 700 },
      toAccount: { ...savings, balance: 5300 },
    })

    await store.transfer(1, 2, 300)

    expect(api.transfer).toHaveBeenCalledWith({ fromAccountId: 1, toAccountId: 2, amount: 300 })
    expect(store.accounts.map((a) => a.balance)).toEqual([700, 5300])
  })

  it('exposes the API error message and leaves balances untouched', async () => {
    const store = useAtmStore()
    await store.loadAccounts()
    api.withdraw.mockRejectedValue(new ApiError('Account 1 has insufficient funds.', 422))

    const succeeded = await store.withdraw(1, 5000)

    expect(succeeded).toBe(false)
    expect(store.error).toBe('Account 1 has insufficient funds.')
    expect(store.accounts[0]?.balance).toBe(1000)
    expect(store.isLoading).toBe(false)
  })

  it('sets isLoading while a request is in flight', async () => {
    const store = useAtmStore()
    await store.loadAccounts()
    let resolve!: (account: Account) => void
    api.deposit.mockReturnValue(new Promise((r) => (resolve = r)))

    const pending = store.deposit(1, 10)
    expect(store.isLoading).toBe(true)

    resolve({ ...checking, balance: 1010 })
    await pending
    expect(store.isLoading).toBe(false)
  })

  it('clears the previous error when a new request starts', async () => {
    const store = useAtmStore()
    api.getAccounts.mockRejectedValueOnce(new ApiError('Could not reach the server. Please try again.'))
    await store.loadAccounts()
    expect(store.error).not.toBeNull()

    await store.loadAccounts()

    expect(store.error).toBeNull()
  })
})
