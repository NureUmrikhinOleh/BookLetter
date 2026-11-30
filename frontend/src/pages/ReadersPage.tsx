import { api, formatDate } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import { AppLink, Muted, Table, Td, Title } from "../components/ui";
import type { ReaderListItem } from "../types";
import { useLoad } from "../useLoad";

export function ReadersPage() {
  const { data: readers, error, loading } = useLoad(() => api.get<ReaderListItem[]>("/api/readers"), []);

  return (
    <>
      <Title>Читачі</Title>
      <ErrorBox error={error} />
      {loading && <Muted>Завантаження...</Muted>}

      {readers && (
        <Table headers={["ПІБ", "Телефон", "Зареєстровано", "Книг на руках", "Прострочено"]}>
          {readers.map((r) => (
            <tr key={r.readerId}>
              <Td>
                <AppLink to={`/readers/${r.readerId}`}>{r.fullName}</AppLink>
              </Td>
              <Td>{r.phone ?? "—"}</Td>
              <Td>{formatDate(r.registeredAt)}</Td>
              <Td>{r.activeLendings}</Td>
              <Td className={r.overdueLendings > 0 ? "font-bold text-red-700" : ""}>{r.overdueLendings}</Td>
            </tr>
          ))}
        </Table>
      )}
    </>
  );
}
