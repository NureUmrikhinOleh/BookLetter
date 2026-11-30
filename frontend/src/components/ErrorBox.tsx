import { ApiError } from "../api";

// Показує помилку з бекенду. Для виключень з БД видно номер помилки SQL Server.
export function ErrorBox({ error }: { error: unknown }) {
  if (!error) return null;

  return (
    <div className="my-2.5 border border-red-700 bg-red-50 px-3.5 py-2.5 text-red-800">
      {error instanceof ApiError ? (
        <>
          <b>{error.title}</b>
          <div className="mt-0.5">{error.message}</div>
          {error.sqlErrorNumber && (
            <small className="mt-1 block opacity-80">Помилка SQL Server №{error.sqlErrorNumber}</small>
          )}
        </>
      ) : (
        <>
          <b>Не вдалося з'єднатися з сервером</b>
          <div className="mt-0.5">Перевірте, чи запущено бекенд (dotnet run).</div>
        </>
      )}
    </div>
  );
}
