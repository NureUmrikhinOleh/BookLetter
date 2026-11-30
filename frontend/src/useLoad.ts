import { useEffect, useState } from 'react'

interface LoadState<T> {
  key: string | null
  data: T | null
  error: unknown
}

// Завантажує дані при відкритті сторінки та при зміні deps; reload() — щоб оновити після змін
export function useLoad<T>(load: () => Promise<T>, deps: unknown[]) {
  const [version, setVersion] = useState(0)
  const [state, setState] = useState<LoadState<T>>({ key: null, data: null, error: null })

  const key = JSON.stringify([...deps, version])

  useEffect(() => {
    let cancelled = false
    load().then(
      (data) => !cancelled && setState({ key, data, error: null }),
      (error) => !cancelled && setState((prev) => ({ key, data: prev.data, error })),
    )
    return () => {
      cancelled = true
    }
    // load залежить лише від deps, які вже враховані в key
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [key])

  return {
    data: state.data,
    error: state.error,
    loading: state.key !== key,
    reload: () => setVersion((v) => v + 1),
  }
}
