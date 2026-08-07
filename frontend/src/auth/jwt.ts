import { jwtDecode } from "jwt-decode";

// ASP.NET Identity writes System.Security.Claims.ClaimTypes.* claims into the
// JWT using their full XML-namespace URIs, since TokenService builds the
// token from a raw claims list rather than a mapped ClaimsIdentity.
const ROLE_CLAIM = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
const NAME_CLAIM = "http://schemas.microsoft.com/ws/2008/06/identity/claims/name";
const PRIVILEGE_CLAIM = "privilege";

interface RawTokenPayload {
  sub: string;
  email?: string;
  Name?: string;
  exp: number;
  [ROLE_CLAIM]?: string | string[];
  [NAME_CLAIM]?: string;
  [PRIVILEGE_CLAIM]?: string | string[];
}

export interface AuthClaims {
  accountId: number;
  userName: string;
  name: string;
  email: string;
  roles: string[];
  privileges: string[];
  expiresAt: number;
}

function toArray(value: string | string[] | undefined): string[] {
  if (!value) return [];
  return Array.isArray(value) ? value : [value];
}

export function decodeToken(token: string): AuthClaims {
  const payload = jwtDecode<RawTokenPayload>(token);
  return {
    accountId: Number(payload.sub),
    userName: payload[NAME_CLAIM] ?? "",
    name: payload.Name ?? "",
    email: payload.email ?? "",
    roles: toArray(payload[ROLE_CLAIM]),
    privileges: toArray(payload[PRIVILEGE_CLAIM]),
    expiresAt: payload.exp * 1000,
  };
}

export function isTokenExpired(claims: AuthClaims): boolean {
  return Date.now() >= claims.expiresAt;
}
