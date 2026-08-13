"use client";

import { createContext, useContext, useEffect, useState, ReactNode } from "react";
import Cookies from "js-cookie";
import { useRouter } from "next/navigation";
import { apiRequest, TOKEN_COOKIE_NAME } from "@/lib/api-client";
import { decodeToken, isTokenExpired } from "@/lib/jwt";
import { AuthResponse, LoginRequest, Role } from "@/types/auth";

interface CurrentUser {
  id: number;
  fullName: string;
  email: string;
  role: Role;
}

interface AuthContextValue {
  user: CurrentUser | null;
  isLoading: boolean;
  login: (credentials: LoginRequest) => Promise<CurrentUser>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const router = useRouter();

  // Hydrate from the cookie on first load (e.g. after a page refresh) instead
  // of forcing a fresh login every time.
  useEffect(() => {
    const token = Cookies.get(TOKEN_COOKIE_NAME);
    if (token && !isTokenExpired(token)) {
      const payload = decodeToken(token);
      if (payload) {
        setUser({
          id: Number(payload.sub),
          role: payload.role,
          fullName: payload.name,
          email: payload.email
        });
      }
    } else {
      Cookies.remove(TOKEN_COOKIE_NAME);
    }
    setIsLoading(false);
  }, []);

  async function login(credentials: LoginRequest): Promise<CurrentUser> {
    const response = await apiRequest<AuthResponse>("/auth/login", {
      method: "POST",
      body: credentials
    });

    Cookies.set(TOKEN_COOKIE_NAME, response.token, {
      expires: new Date(response.expiresAt),
      sameSite: "strict"
    });

    const currentUser: CurrentUser = {
      id: response.userId,
      fullName: response.fullName,
      email: response.email,
      role: response.role
    };
    setUser(currentUser);
    return currentUser;
  }

  function logout() {
    Cookies.remove(TOKEN_COOKIE_NAME);
    setUser(null);
    router.push("/login");
  }

  return (
    <AuthContext.Provider value={{ user, isLoading, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
}
