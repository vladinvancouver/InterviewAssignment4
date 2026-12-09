import { useState, type FormEvent } from 'react'

import type { User } from './types'

type Props = {
  // undefined while the app is still checking who is signed in
  user: User | null | undefined
  onSignedIn: (user: User) => void
  onSignedOut: () => void
}

export default function Banner({ user, onSignedIn, onSignedOut }: Props) {
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [userName, setUserName] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')

  function closeForm() {
    setIsFormOpen(false)
    setUserName('')
    setPassword('')
    setError('')
  }

  async function signIn(event: FormEvent) {
    event.preventDefault()
    setError('')
    setIsSubmitting(true)
    try {
      const response = await fetch('/api/v2/account/SignIn', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ userName, password }),
      })
      if (response.status === 401) {
        setError('Incorrect user name or password.')
        return
      }
      if (!response.ok) {
        throw new Error(`Request failed with status ${response.status}`)
      }
      onSignedIn(await response.json())
      closeForm()
    } catch {
      setError('Could not sign in. Please try again.')
    } finally {
      setIsSubmitting(false)
    }
  }

  async function signOut() {
    setError('')
    try {
      const response = await fetch('/api/v2/account/SignOut', { method: 'POST' })
      if (!response.ok) {
        throw new Error(`Request failed with status ${response.status}`)
      }
      onSignedOut()
    } catch {
      setError('Could not sign out.')
    }
  }

  return (
    <header className="banner">
      <h1>Interview Assignment</h1>

      <div className="account">
        {user && (
          <>
            {error && <span role="alert">{error}</span>}
            <span>{user.displayName}</span>
            <button type="button" className="link" onClick={signOut}>
              Sign out
            </button>
          </>
        )}

        {user === null && (
          <button
            type="button"
            className="link"
            aria-expanded={isFormOpen}
            onClick={() => (isFormOpen ? closeForm() : setIsFormOpen(true))}
          >
            Sign in
          </button>
        )}

        {!user && isFormOpen && (
          <form className="sign-in" onSubmit={signIn}>
            <label>
              User name
              <input
                value={userName}
                onChange={(event) => setUserName(event.target.value)}
                autoComplete="username"
                autoFocus
                required
              />
            </label>
            <label>
              Password
              <input
                type="password"
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                autoComplete="current-password"
                required
              />
            </label>
            {error && <p role="alert">{error}</p>}
            <button type="submit" disabled={isSubmitting}>
              Sign in
            </button>
          </form>
        )}
      </div>
    </header>
  )
}
