const storageKey = "otoservis.accessToken";
export const sessionEndedEvent = "otoservis:session-ended";

type Session = {
  accessToken: string;
  expiresAt: number;
};

function parseSession(accessToken: string): Session {
  const payload = accessToken.split(".")[1];
  const base64 = payload.replace(/-/g, "+").replace(/_/g, "/");
  const claims: unknown = JSON.parse(atob(base64));

  if (
    typeof claims !== "object" || claims === null ||
    !("exp" in claims) || typeof claims.exp !== "number" ||
    !Number.isFinite(claims.exp)
  ) {
    throw new Error("Oturumun bitiş zamanı bulunamadı.");
  }

  return { accessToken, expiresAt: claims.exp * 1000 };
}

export function saveSession(accessToken: string): void {
  const session = parseSession(accessToken);
  if (session.expiresAt <= Date.now()) {
    throw new Error("Oturumun süresi dolmuş.");
  }

  window.sessionStorage.setItem(storageKey, accessToken);
}

export function getSession(): Session | null {
  if (typeof window === "undefined") return null;

  try {
    const accessToken = window.sessionStorage.getItem(storageKey);
    if (!accessToken) return null;

    const session = parseSession(accessToken);
    return session.expiresAt > Date.now() ? session : null;
  } catch {
    return null;
  }
}

export function clearSession(): void {
  try {
    window.sessionStorage.removeItem(storageKey);
  } finally {
    window.dispatchEvent(new Event(sessionEndedEvent));
  }
}
