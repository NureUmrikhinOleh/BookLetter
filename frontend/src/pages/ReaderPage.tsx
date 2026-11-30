import { useState } from "react";
import { useParams } from "react-router-dom";
import { api, formatDate } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import { LendingsTable } from "../components/LendingsTable";
import { BackLink, Card, Info, Muted, Subtitle, Title } from "../components/ui";
import type { Lending, ReaderDetails } from "../types";
import { useLoad } from "../useLoad";

export function ReaderPage() {
  const { id } = useParams();
  const { data: reader, error, loading, reload } = useLoad(
    () => api.get<ReaderDetails>(`/api/readers/${id}`),
    [id],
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

  if (loading && !reader) return <Muted>Завантаження...</Muted>;
  if (error) return <ErrorBox error={error} />;
  if (!reader) return null;

  const active = reader.lendings.filter((l) => !l.isReturned);
  const returned = reader.lendings.filter((l) => l.isReturned);

  return (
    <>
      <BackLink to="/readers">до списку читачів</BackLink>
      <Title>{reader.fullName}</Title>
      <Card>
        <Info label="Телефон">{reader.phone ?? "—"}</Info>
        <Info label="Зареєстрований">{formatDate(reader.registeredAt)}</Info>
      </Card>

      <ErrorBox error={actionError} />

      <Subtitle>Зараз на руках ({active.length})</Subtitle>
      <LendingsTable lendings={active} showBook onReturn={returnBook} emptyText="Усі книги повернено." />

      <Subtitle>Повернені ({returned.length})</Subtitle>
      <LendingsTable lendings={returned} showBook emptyText="Читач ще не повернув жодної книги." />
    </>
  );
}
