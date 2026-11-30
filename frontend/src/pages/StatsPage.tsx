import { useState, type ReactNode } from "react";
import { api, formatDate } from "../api";
import { ErrorBox } from "../components/ErrorBox";
import {
  Button,
  Card,
  Field,
  FormRow,
  inputClass,
  Muted,
  Result,
  shortInputClass,
  Subtitle,
  Table,
  Td,
  Title,
} from "../components/ui";
import type { Genre, GenreLending, LentBook, ScalarResult, TopAuthor } from "../types";
import { useLoad } from "../useLoad";

// Сторінка викликає скалярні та табличні функції БД через /api/stats/...

export function StatsPage() {
  const { data: genres } = useLoad(() => api.get<Genre[]>("/api/genres"), []);
  const genreNames = genres?.map((g) => g.name) ?? [];

  return (
    <>
      <Title>Статистика</Title>
      <Muted>Кожен блок викликає функцію бази даних Library.</Muted>

      <Subtitle>Скалярні функції</Subtitle>
      <BooksBeforeYear />
      <AuthorsCount genres={genreNames} />
      <BelowAverage />

      <Subtitle>Табличні функції</Subtitle>
      <TopAuthors />
      <GenreLendings genres={genreNames} />
      <EverySecondLentBook />
    </>
  );
}

function FunctionCard({ title, signature, children }: { title: string; signature: string; children: ReactNode }) {
  return (
    <Card>
      <h3 className="mb-1 font-semibold">{title}</h3>
      <code className="text-[13px] text-muted">{signature}</code>
      {children}
    </Card>
  );
}

function GenreSelect({ genres, value, onChange }: { genres: string[]; value: string; onChange: (v: string) => void }) {
  return (
    <select className={inputClass} value={value} onChange={(e) => onChange(e.target.value)} required>
      <option value="">— жанр —</option>
      {genres.map((g) => (
        <option key={g}>{g}</option>
      ))}
    </select>
  );
}

function BooksBeforeYear() {
  const [year, setYear] = useState("2015");
  const [result, setResult] = useState<number | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function run(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      const r = await api.get<ScalarResult<number>>(`/api/stats/books-before-year?year=${year}`);
      setResult(r.value);
    } catch (err) {
      setError(err);
    }
  }

  return (
    <FunctionCard title="Кількість книг, виданих до року" signature="dbo.countBooksBeforeYear(@target_year)">
      <FormRow onSubmit={run}>
        <input type="number" className={shortInputClass} value={year} onChange={(e) => setYear(e.target.value)} />
        <Button type="submit">Порахувати</Button>
        {result !== null && <Result>{result}</Result>}
      </FormRow>
      <ErrorBox error={error} />
    </FunctionCard>
  );
}

function AuthorsCount({ genres }: { genres: string[] }) {
  const [year, setYear] = useState("2000");
  const [genre, setGenre] = useState("");
  const [result, setResult] = useState<string | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function run(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      const r = await api.get<ScalarResult<string>>(
        `/api/stats/authors-count?year=${year}&genre=${encodeURIComponent(genre)}`,
      );
      setResult(r.value);
    } catch (err) {
      setError(err);
    }
  }

  return (
    <FunctionCard
      title="Кількість авторів жанру з книгами після року"
      signature="dbo.cntOfAuthors(@year_of_publishing, @book_genre)"
    >
      <FormRow onSubmit={run}>
        <GenreSelect genres={genres} value={genre} onChange={setGenre} />
        <input type="number" className={shortInputClass} value={year} onChange={(e) => setYear(e.target.value)} />
        <Button type="submit">Порахувати</Button>
        {result !== null && <Result>{result}</Result>}
      </FormRow>
      <ErrorBox error={error} />
    </FunctionCard>
  );
}

function BelowAverage() {
  const [result, setResult] = useState<number | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function run() {
    setError(null);
    try {
      const r = await api.get<ScalarResult<number>>("/api/stats/below-average");
      setResult(r.value);
    } catch (err) {
      setError(err);
    }
  }

  return (
    <FunctionCard title="Книг із залишком нижче середнього" signature="dbo.lessThanAvgAvailable()">
      <FormRow>
        <Button onClick={run}>Порахувати</Button>
        {result !== null && <Result>{result}</Result>}
      </FormRow>
      <ErrorBox error={error} />
    </FunctionCard>
  );
}

function TopAuthors() {
  const [rows, setRows] = useState<TopAuthor[] | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function run() {
    setError(null);
    try {
      setRows(await api.get<TopAuthor[]>("/api/stats/top-authors"));
    } catch (err) {
      setError(err);
    }
  }

  return (
    <FunctionCard title="Автори з найбільшою кількістю книг" signature="dbo.authorsWithMostBooks()">
      <FormRow>
        <Button onClick={run}>Показати</Button>
      </FormRow>
      <ErrorBox error={error} />
      {rows && (
        <Table headers={["Автор", "Книг"]}>
          {rows.map((r) => (
            <tr key={r.name + r.surname}>
              <Td>
                {r.name} {r.surname}
              </Td>
              <Td>{r.totalBooks}</Td>
            </tr>
          ))}
        </Table>
      )}
    </FunctionCard>
  );
}

function GenreLendings({ genres }: { genres: string[] }) {
  const [genre, setGenre] = useState("");
  const [step, setStep] = useState("2");
  const [rows, setRows] = useState<GenreLending[] | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function run(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      setRows(
        await api.get<GenreLending[]>(`/api/stats/genre-lendings?genre=${encodeURIComponent(genre)}&step=${step}`),
      );
    } catch (err) {
      setError(err);
    }
  }

  return (
    <FunctionCard title="Видачі кожної i-ї книги жанру" signature="dbo.fn_LendingsOfEveryIthBook(@genre_name, @i)">
      <FormRow onSubmit={run}>
        <GenreSelect genres={genres} value={genre} onChange={setGenre} />
        <Field label="i =">
          <input type="number" className={shortInputClass} value={step} onChange={(e) => setStep(e.target.value)} />
        </Field>
        <Button type="submit">Показати</Button>
      </FormRow>
      <ErrorBox error={error} />
      {rows && rows.length === 0 && <Muted>Немає даних.</Muted>}
      {rows && rows.length > 0 && (
        <Table headers={["№ книги", "Книга", "Читач", "Квиток", "К-сть", "Видано", "Повернено"]}>
          {rows.map((r, i) => (
            <tr key={i}>
              <Td>{r.bookNo}</Td>
              <Td>{r.title}</Td>
              <Td>{r.reader}</Td>
              <Td>{r.ticketNo}</Td>
              <Td>{r.quantity}</Td>
              <Td>{formatDate(r.lendingDate)}</Td>
              <Td>{formatDate(r.returnDate)}</Td>
            </tr>
          ))}
        </Table>
      )}
    </FunctionCard>
  );
}

function EverySecondLentBook() {
  const [minQuantity, setMinQuantity] = useState("0");
  const [rows, setRows] = useState<LentBook[] | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function run(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      setRows(await api.get<LentBook[]>(`/api/stats/every-second-lent-book?minQuantity=${minQuantity}`));
    } catch (err) {
      setError(err);
    }
  }

  return (
    <FunctionCard
      title="Кожна друга книга, яку видавали більше N примірників"
      signature="dbo.fn_EverySecondLentBook(@min_quantity)"
    >
      <FormRow onSubmit={run}>
        <Field label="N =">
          <input
            type="number"
            className={shortInputClass}
            value={minQuantity}
            onChange={(e) => setMinQuantity(e.target.value)}
          />
        </Field>
        <Button type="submit">Показати</Button>
      </FormRow>
      <ErrorBox error={error} />
      {rows && rows.length === 0 && <Muted>Немає даних.</Muted>}
      {rows && rows.length > 0 && (
        <Table headers={["Книга", "Рік", "Видано примірників", "Доступно"]}>
          {rows.map((r) => (
            <tr key={r.title}>
              <Td>{r.title}</Td>
              <Td>{r.year ?? "—"}</Td>
              <Td>{r.lentQuantity}</Td>
              <Td>{r.availableCount}</Td>
            </tr>
          ))}
        </Table>
      )}
    </FunctionCard>
  );
}
