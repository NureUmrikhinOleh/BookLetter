import { useState } from "react";
import { api } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import { AppLink, Button, FormRow, inputClass, Muted, Table, Td, Title } from "../components/ui";
import type { BookListItem } from "../types";
import { useLoad } from "../useLoad";

export function BooksPage() {
  const [input, setInput] = useState("");
  const [search, setSearch] = useState("");

  const { data: books, error, loading } = useLoad(
    () => api.get<BookListItem[]>(`/api/books?search=${encodeURIComponent(search)}`),
    [search],
  );

  return (
    <>
      <Title>Каталог книг</Title>

      <FormRow
        onSubmit={(e) => {
          e.preventDefault();
          setSearch(input);
        }}
      >
        <input
          className={inputClass}
          placeholder="Пошук за назвою..."
          value={input}
          onChange={(e) => setInput(e.target.value)}
        />
        <Button type="submit">Знайти</Button>
        {search && (
          <Button
            type="button"
            variant="secondary"
            onClick={() => {
              setInput("");
              setSearch("");
            }}
          >
            Скинути
          </Button>
        )}
      </FormRow>

      <ErrorBox error={error} />
      {loading && <Muted>Завантаження...</Muted>}

      {books && books.length > 0 && (
        <Table headers={["Назва", "Автори", "Жанри", "Рік", "Доступно"]}>
          {books.map((b) => (
            <tr key={b.bookId}>
              <Td>
                <AppLink to={`/books/${b.bookId}`}>{b.title}</AppLink>
              </Td>
              <Td>{b.authors.join(", ") || "—"}</Td>
              <Td>{b.genres.join(", ") || "—"}</Td>
              <Td>{b.year ?? "—"}</Td>
              <Td className={b.availableCount === 0 ? "font-bold text-red-700" : ""}>
                {b.availableCount} з {b.totalCount}
              </Td>
            </tr>
          ))}
        </Table>
      )}
      {books?.length === 0 && <Muted>Нічого не знайдено.</Muted>}
    </>
  );
}
