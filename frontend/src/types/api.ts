// Mirrors the backend contracts (Atm.Api.Contracts).

export interface Account {
  id: number
  name: string
  balance: number
}

export type TransactionType = 'Deposit' | 'Withdrawal' | 'TransferIn' | 'TransferOut'

export interface Transaction {
  id: number
  accountId: number
  type: TransactionType
  amount: number
  balanceAfter: number
  counterpartyAccountId: number | null
  createdAtUtc: string
}

export interface TransferRequest {
  fromAccountId: number
  toAccountId: number
  amount: number
}

export interface TransferResponse {
  fromAccount: Account
  toAccount: Account
}

/** RFC 9457 error body returned by the API. */
export interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
}
