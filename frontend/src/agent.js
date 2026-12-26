// The id of the signed-in agent. App sets it, and every import sees the new value.
export let agentId = null

export function setAgentId(id) {
  agentId = id
}
