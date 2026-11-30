import { useState } from "react";
import { useParams } from "react-router-dom";
import { api } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import { LendingsTable } from "../components/LendingsTable";
import {
  BackLink,
  Button,
  Card,
  Field,
  FormRow,
  Info,
  inputClass,
  Muted,
  shortInputClass,
  Subtitle,
  Success,
  Title,
} from "../components/ui";
import type { BookDetails, Lending, ReaderListItem } from "../types";
import { useLoad } from "../useLoad";

export function BookPage() {
  const { id } = useParams();
  const { data: book, error, loading, reload } = useLoad(() => api.get<BookDetails>(`/api/books/${id}`), [id]);
  const { data: readers } = useLoad(() => api.get<ReaderListItem[]>("/api/readers"), []);

  const [readerId, setReaderId] = useState("");
  const [quantity, setQuantity] = useState("1");
  const [days, setDays] = useState("14");
  const [actionError, setActionError] = useState<unknown>(null);
  const [message, setMessage] = useState("");

  async function issue(e: React.FormEvent) {
    e.preventDefault();
    setActionError(null);
    setMessage("");
    try {
      // виклик процедури dbo.issueBook
      const lending = await api.post<Lending>("/api/lendings", {
        bookId: Number(id),
        readerId: Number(readerId),
        quantity: Number(quantity),
        days: Number(days),
      });
      setMessage(`Книгу видано, квиток №${lending.ticketNo}.`);
      reload();
    } catch (err) {
      setActionError(err);
    }
  }

  async function returnBook(lending: Lending) {
    setActionError(null);
    setMessage("");
    try {
      await api.put(`/api/lendings/${lending.lendingId}/return`);
      setMessage(`Видачу за квитком №${lending.ticketNo} закрито.`);
      reload();
    } catch (err) {
      setActionError(err);
    }
  }

  if (loading && !book) return <Muted>Завантаження...</Muted>;
  if (error) return <ErrorBox error={error} />;
  if (!book) return null;

  return (
    <>
      <BackLink to="/">до каталогу</BackLink>
      <Title>{book.title}</Title>

      <Card>
        <Info label="Автори">{book.authors.join(", ") || "—"}</Info>
        <Info label="Жанри">{book.genres.join(", ") || "—"}</Info>
        <Info label="Рік видання">{book.year ?? "—"}</Info>
        <Info label="Примірники">
          всього {book.totalCount}, доступно {book.availableCount}, на руках {book.lentOutCount}
        </Info>
        <Info label="Опис">{book.description ?? "—"}</Info>
      </Card>

      <Subtitle>Видати книгу</Subtitle>
      <FormRow onSubmit={issue}>
        <Field label="Читач">
          <select className={inputClass} value={readerId} onChange={(e) => setReaderId(e.target.value)} required>
            <option value="">— оберіть —</option>
            {readers?.map((r) => (
              <option key={r.readerId} value={r.readerId}>
                {r.fullName}
              </option>
            ))}
          </select>
        </Field>
        <Field label="Кількість">
          <input
            type="number"
            className={shortInputClass}
            value={quantity}
            onChange={(e) => setQuantity(e.target.value)}
          />
        </Field>
        <Field label="Днів">
          <input type="number" className={shortInputClass} value={days} onChange={(e) => setDays(e.target.value)} />
        </Field>
        <Button type="submit">Видати</Button>
      </FormRow>

      <ErrorBox error={actionError} />
      {message && <Success>{message}</Success>}

      <Subtitle>Історія видач</Subtitle>
      <LendingsTable lendings={book.lendings} showReader onReturn={returnBook} />
    </>
  );
}
