"use client";

import { useEffect, useState, useCallback } from "react";
import { ApiError } from "@/lib/api-client";

export type FetchState<T> =
  | { status: "loading" }
  | { status: "success"; data: T }
  | { status: "error"; message: string };

/**
 * Fetches on mount (and whenever `deps` changes) and exposes a typed
 * loading/success/error state, matching the FetchState<T> pattern from the
 * curriculum. `refetch` lets a component re-run the same fetch after a
 * mutation (e.g. reloading the assignment list after submitting).
 */
export function useFetch<T>(fetchFn: () => Promise<T>, deps: unknown[] = []) {
  const [state, setState] = useState<FetchState<T>>({ status: "loading" });

  const run = useCallback(() => {
    setState({ status: "loading" });
    fetchFn()
      .then((data) => setState({ status: "success", data }))
      .catch((error: unknown) => {
        const message = error instanceof ApiError ? error.message : "Something went wrong.";
        setState({ status: "error", message });
      });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps);

  useEffect(() => {
    run();
  }, [run]);

  return { state, refetch: run };
}
