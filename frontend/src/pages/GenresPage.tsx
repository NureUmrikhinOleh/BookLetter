import { useState } from "react";
import { api } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import { Button, FormRow, inputClass, Muted, Subtitle, Success, Table, Td, Title } from "../components/ui";
import type { Genre, GenreDetails } from "../types";
import { useLoad } from "../useLoad";

const FEW_LEFT = "Мало книг залишилося";
const MANY_LEFT = "Багато книг залишилося";

export function GenresPage() {
  const { data: genres, error, loading, reload } = useLoad(() => api.get<Genre[]>("/api/genres"), []);
  const [name, setName] = useState("");
  const [actionError, setActionError] = useState<unknown>(null);
  const [message, setMessage] = useState("");

  async function addGenre(e: React.FormEvent) {
    e.preventDefault();
    setActionError(null);
    setMessage("");
    try {
      // виклик процедури dbo.insertGenre
      const genre = await api.post<Genre>("/api/genres", { name });
      setMessage(`Жанр «${genre.name}» додано.`);
      setName("");
      reload();
    } catch (err) {
      setActionError(err);
    }
  }

  async function updateDescriptions(genre: Genre) {
    setActionError(null);
    setMessage("");
    try {
      // виклик процедури dbo.setDescription
      const result = await api.post<GenreDetails>(`/api/genres/${genre.genreId}/descriptions`);
      const few = result.books.filter((b) => b.description === FEW_LEFT).length;
      const many = result.books.filter((b) => b.description === MANY_LEFT).length;
      setMessage(`Описи книг жанру «${genre.name}» оновлено: «${FEW_LEFT}» — ${few}, «${MANY_LEFT}» — ${many}.`);
    } catch (err) {
      setActionError(err);
    }
  }

  return (
    <>
      <Title>Жанри</Title>

      <Subtitle>Додати жанр</Subtitle>
      <FormRow onSubmit={addGenre}>
        <input
          className={inputClass}
          placeholder="Назва жанру"
          value={name}
          onChange={(e) => setName(e.target.value)}
        />
        <Button type="submit">Додати</Button>
      </FormRow>
      <ErrorBox error={actionError} />
      {message && <Success>{message}</Success>}

      <Subtitle>Список</Subtitle>
      <Muted>
        Кнопка «Оновити описи» ставить книгам жанру опис «{FEW_LEFT}» або «{MANY_LEFT}» залежно від залишку.
      </Muted>
      <ErrorBox error={error} />
      {loading && <Muted>Завантаження...</Muted>}
      {genres && (
        <Table headers={["Назва", "Книг", "Примітка", ""]}>
          {genres.map((g) => (
            <tr key={g.genreId}>
              <Td>{g.name}</Td>
              <Td>{g.booksCount}</Td>
              <Td>{g.information ?? "—"}</Td>
              <Td className="text-right">
                {g.booksCount > 0 && (
                  <Button variant="small" onClick={() => updateDescriptions(g)}>
                    Оновити описи
                  </Button>
                )}
              </Td>
            </tr>
          ))}
        </Table>
      )}
    </>
  );
}
