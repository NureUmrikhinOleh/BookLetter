import { formatDate } from "../api";
import type { Lending } from "../types";
import { AppLink, Button, Muted, Table, Td } from "./ui";

interface Props {
  lendings: Lending[];
  showBook?: boolean;
  showReader?: boolean;
  onReturn?: (lending: Lending) => void;
  emptyText?: string;
}

export function LendingsTable({ lendings, showBook, showReader, onReturn, emptyText = "Видач немає." }: Props) {
  if (lendings.length === 0) {
    return <Muted>{emptyText}</Muted>;
  }

  const headers = [
    "Квиток",
    ...(showBook ? ["Книга"] : []),
    ...(showReader ? ["Читач"] : []),
    "К-сть",
    "Видано",
    "Повернути до",
    "Повернено",
    ...(onReturn ? [""] : []),
  ];

  return (
    <Table headers={headers}>
      {lendings.map((l) => (
        <tr key={l.lendingId} className={l.isOverdue ? "bg-[#fcebe0]" : undefined}>
          <Td>{l.ticketNo}</Td>
          {showBook && (
            <Td>
              <AppLink to={`/books/${l.bookId}`}>{l.bookTitle}</AppLink>
            </Td>
          )}
          {showReader && (
            <Td>
              <AppLink to={`/readers/${l.readerId}`}>{l.readerName}</AppLink>
            </Td>
          )}
          <Td>{l.quantity}</Td>
          <Td>{formatDate(l.lendingDate)}</Td>
          <Td>
            {formatDate(l.dueDate)}
            {l.isOverdue && (
              <span className="ml-1.5 rounded-sm bg-accent px-1.5 py-px text-xs text-paper">прострочено</span>
            )}
          </Td>
          <Td>{formatDate(l.returnDate)}</Td>
          {onReturn && (
            <Td>
              {!l.isReturned && (
                <Button variant="small" onClick={() => onReturn(l)}>
                  Повернути
                </Button>
              )}
            </Td>
          )}
        </tr>
      ))}
    </Table>
  );
}
