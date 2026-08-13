"use client";

import { useAuth } from "@/context/AuthContext";

export function DashboardHeader({ title }: { title: string }) {
  const { user, logout } = useAuth();

  return (
    <header className="flex items-center justify-between border-b border-gray-200 bg-white px-6 py-4">
      <div>
        <h1 className="text-lg font-semibold">{title}</h1>
        {user && (
          <p className="text-sm text-gray-500">
            {user.fullName} · {user.role}
          </p>
        )}
      </div>
      <button
        onClick={logout}
        className="rounded-md border border-gray-300 px-3 py-1.5 text-sm font-medium hover:bg-gray-50"
      >
        Log out
      </button>
    </header>
  );
}
