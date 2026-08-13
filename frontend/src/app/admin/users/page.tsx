"use client";

import { useState, FormEvent } from "react";
import { useFetch } from "@/hooks/useFetch";
import { usersApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";
import { Role } from "@/types/auth";

export default function UsersPage() {
  const { state, refetch } = useFetch(() => usersApi.getAll());

  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [role, setRole] = useState<Role>("Student");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    if (!fullName.trim() || !email.trim() || password.length < 6) {
      setError("Full name and a valid email are required; password must be at least 6 characters.");
      return;
    }

    setIsSubmitting(true);
    try {
      await usersApi.create({ fullName: fullName.trim(), email: email.trim(), password, role });
      setFullName("");
      setEmail("");
      setPassword("");
      setRole("Student");
      refetch();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not create the account.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">Create Account</h2>
        <form onSubmit={handleSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm font-medium">Full Name</label>
            <input
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium">Email</label>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium">Password</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium">Role</label>
            <select
              value={role}
              onChange={(e) => setRole(e.target.value as Role)}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            >
              <option value="Admin">Admin</option>
              <option value="Teacher">Teacher</option>
              <option value="Student">Student</option>
            </select>
          </div>

          {error && <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</p>}

          <button
            type="submit"
            disabled={isSubmitting}
            className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
          >
            {isSubmitting ? "Creating..." : "Create Account"}
          </button>
        </form>
      </div>

      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">All Users</h2>
        {state.status === "loading" && <p className="text-sm text-gray-500">Loading...</p>}
        {state.status === "error" && (
          <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{state.message}</p>
        )}
        {state.status === "success" && (
          <ul className="divide-y divide-gray-100">
            {state.data.map((user) => (
              <li key={user.id} className="py-2">
                <p className="text-sm font-medium">{user.fullName}</p>
                <p className="text-xs text-gray-500">
                  {user.email} · {user.role}
                </p>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
