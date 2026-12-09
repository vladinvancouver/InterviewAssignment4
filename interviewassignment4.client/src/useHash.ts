import { useSyncExternalStore } from 'react'

function subscribe(onChange: () => void) {
  window.addEventListener('hashchange', onChange)
  return () => window.removeEventListener('hashchange', onChange)
}

// The part of the address after '#' decides which screen is shown, so the browser's back button works.
export function useHash() {
  return useSyncExternalStore(subscribe, () => window.location.hash)
}
