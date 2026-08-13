import { NextRequest, NextResponse } from "next/server";
import { jwtDecode } from "jwt-decode";
import { JwtPayload, Role } from "@/types/auth";

const ROLE_HOME: Record<Role, string> = {
  Admin: "/admin",
  Teacher: "/teacher",
  Student: "/student"
};

const ROLE_PREFIXES: Record<string, Role> = {
  "/admin": "Admin",
  "/teacher": "Teacher",
  "/student": "Student"
};

export function middleware(request: NextRequest) {
  const token = request.cookies.get("token")?.value;
  const { pathname } = request.nextUrl;

  let payload: JwtPayload | null = null;
  if (token) {
    try {
      payload = jwtDecode<JwtPayload>(token);
      if (payload.exp * 1000 < Date.now()) {
        payload = null; // expired
      }
    } catch {
      payload = null; // malformed token
    }
  }

  const isAuthenticated = payload !== null;

  // Logged-in users shouldn't see the login page again — send them home.
  if (pathname === "/login" && isAuthenticated) {
    return NextResponse.redirect(new URL(ROLE_HOME[payload!.role], request.url));
  }

  const matchedPrefix = Object.keys(ROLE_PREFIXES).find((prefix) => pathname.startsWith(prefix));
  if (matchedPrefix) {
    if (!isAuthenticated) {
      return NextResponse.redirect(new URL("/login", request.url));
    }
    const requiredRole = ROLE_PREFIXES[matchedPrefix];
    if (payload!.role !== requiredRole) {
      // Authenticated, but the wrong role for this section — send them to
      // their own dashboard rather than showing a raw 403.
      return NextResponse.redirect(new URL(ROLE_HOME[payload!.role], request.url));
    }
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/admin/:path*", "/teacher/:path*", "/student/:path*", "/login"]
};
