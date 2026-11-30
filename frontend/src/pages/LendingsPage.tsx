import { useState } from "react";
import { api } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import { LendingsTable } from "../components/LendingsTable";
import { Muted, Title } from "../components/ui";
import type { Lending } from "../types";
import { useLoad } from "../useLoad";

export function LendingsPage() {
  const [activeOnly, setActiveOnly] = useState(true);
  const { data: lendings, error, loading, reload } = useLoad(
    () => api.get<Lending[]>(`/api/lendings?activeOnly=${activeOnly}`),
    [activeOnly],
  );
  const [actionError, setActionError] = useState<unknown>(null);

  async function returnBook(lending: Lending) {
    setActionError(null);
    try {
      await api.put(`/api/lendings/${lending.lendingId}/return`);
      reload();
    } catch (err) {
      setActionError(err);
    }
  }

  return (
    <>
      <Title>Видачі</Title>
      <label className="flex items-center gap-1.5">
        <input
          type="checkbox"
          className="accent-accent"
          checked={activeOnly}
          onChange={(e) => setActiveOnly(e.target.checked)}
        />
        тільки неповернуті
      </label>

      <ErrorBox error={error ?? actionError} />
      {loading && <Muted>Завантаження...</Muted>}
      {lendings && <LendingsTable lendings={lendings} showBook showReader onReturn={returnBook} />}
    </>
  );
}
