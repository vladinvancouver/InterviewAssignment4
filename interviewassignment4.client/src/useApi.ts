import { useEffect, useState } from 'react'

// Loads JSON from the API. Pass null to load nothing.
export function useApi<T>(url: string | null) {
  const [data, setData] = useState<T | null>(null)
  const [hasFailed, setHasFailed] = useState(false)

  useEffect(() => {
    if (!url) {
      return
    }

    async function load(address: string) {
      try {
        const response = await fetch(address)
        if (!response.ok) {
          throw new Error(`Request failed with status ${response.status}`)
        }
        setData(await response.json())
      } catch {
        setHasFailed(true)
      }
    }

    load(url)
  }, [url])

  return { data, hasFailed }
}
