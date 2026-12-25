import { useCallback, useEffect, useRef, useState } from 'react'
import { api } from './api.js'

// I merr te dhenat cdo 3 sekonda, reload i merr menjehere
export function usePolling(path) {
  const [data, setData] = useState(null)
  const [error, setError] = useState(null)
  const started = useRef(0)
  const shown = useRef(0)

  const reload = useCallback(() => {
    const call = ++started.current

    return api(path)
      .then((result) => {
        // Pergjigja e vjeter nuk e mbulon te rene
        if (call < shown.current) return
        shown.current = call
        setData(result)
        setError(null)
      })
      .catch(setError)
  }, [path])

  useEffect(() => {
    reload()
    const timer = setInterval(reload, 3000)
    return () => clearInterval(timer)
  }, [reload])

  return { data, error, reload }
}
