// The only module that talks to the backend.
import type { Account, ProblemDetails, Transaction, TransferRequest, TransferResponse } from '@/types/api'

const baseUrl = import.meta.env.VITE_API_BASE_URL

/** Error with a message that can be shown to the user as is. */
export class ApiError extends Error {
  constructor(
    message: string,
    readonly status?: number,
  ) {
    super(message)
    this.name = 'ApiError'
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(`${baseUrl}${path}`, {
      ...init,
      headers: { 'Content-Type': 'application/json', ...init?.headers },
    })
  } catch {
    throw new ApiError('Could not reach the server. Please try again.')
  }

  if (!response.ok) {
    const problem = (await response.json().catch(() => ({}))) as ProblemDetails
    throw new ApiError(problem.detail ?? problem.title ?? 'Unexpected error.', response.status)
  }

  return (await response.json()) as T
}

const post = <T>(path: string, body: unknown) =>
  request<T>(path, { method: 'POST', body: JSON.stringify(body) })

export const atmApi = {
  getAccounts: () => request<Account[]>('/api/accounts'),
  getTransactions: (accountId: number) => request<Transaction[]>(`/api/accounts/${accountId}/transactions`),
  deposit: (accountId: number, amount: number) => post<Account>(`/api/accounts/${accountId}/deposits`, { amount }),
  withdraw: (accountId: number, amount: number) =>
    post<Account>(`/api/accounts/${accountId}/withdrawals`, { amount }),
  transfer: (transfer: TransferRequest) => post<TransferResponse>('/api/transfers', transfer),
}
