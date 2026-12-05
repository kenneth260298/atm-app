const currency = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' })

export const formatMoney = (value: number) => currency.format(value)

export const formatDate = (isoUtc: string) => new Date(isoUtc).toLocaleString()
