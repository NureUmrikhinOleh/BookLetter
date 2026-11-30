// Простий клієнт для REST API бекенду

interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  sqlErrorNumber?: number
  errors?: Record<string, string[]>
}

// Помилка, яку повернув бекенд (зокрема виключення, згенероване в SQL Server)
export class ApiError extends Error {
  status: number
  title: string
  sqlErrorNumber?: number

  constructor(status: number, problem: ProblemDetails) {
    const validation = problem.errors ? Object.values(problem.errors).flat().join(' ') : undefined
    super(problem.detail ?? validation ?? problem.title ?? `Помилка ${status}`)
    this.status = status
    this.title = problem.title ?? 'Помилка'
    this.sqlErrorNumber = problem.sqlErrorNumber
  }
}

async function request<T>(method: string, url: string, body?: unknown): Promise<T> {
  const response = await fetch(url, {
    method,
    headers: body !== undefined ? { 'Content-Type': 'application/json' } : undefined,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  })

  if (!response.ok) {
    let problem: ProblemDetails = {}
    try {
      problem = await response.json()
    } catch {
      // відповідь без JSON (наприклад, бекенд не запущено)
    }
    throw new ApiError(response.status, problem)
  }

  return response.json() as Promise<T>
}

export const api = {
  get: <T>(url: string) => request<T>('GET', url),
  post: <T>(url: string, body?: unknown) => request<T>('POST', url, body ?? {}),
  put: <T>(url: string, body?: unknown) => request<T>('PUT', url, body),
}

export function formatDate(value: string | null): string {
  if (!value) return '—'
  const [year, month, day] = value.split('-')
  return `${day}.${month}.${year}`
}
