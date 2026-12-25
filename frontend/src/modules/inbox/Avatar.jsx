function Avatar({ name }) {
  const words = name.replace(/[^\p{L} ]/gu, '').trim().split(/\s+/)
  const initials = words.map((word) => word.charAt(0)).join('').slice(0, 2).toUpperCase()

  return <div className="avatar">{initials || '#'}</div>
}

export default Avatar
