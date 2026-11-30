// Типи відповідей бекенду (відповідають DTO у backend/BookLetterBackend/Dtos)

export interface BookListItem {
  bookId: number
  title: string
  year: number | null
  totalCount: number
  availableCount: number
  authors: string[]
  genres: string[]
}

export interface Lending {
  lendingId: number
  ticketNo: number
  bookId?: number
  bookTitle?: string
  readerId: number
  readerName: string
  quantity: number
  lendingDate: string
  dueDate: string
  returnDate: string | null
  isReturned: boolean
  isOverdue: boolean
}

export interface BookDetails {
  bookId: number
  title: string
  year: number | null
  totalCount: number
  availableCount: number
  description: string | null
  authors: string[]
  genres: string[]
  lendings: Lending[]
  lentOutCount: number
}

export interface ReaderListItem {
  readerId: number
  fullName: string
  phone: string | null
  registeredAt: string
  activeLendings: number
  overdueLendings: number
}

export interface ReaderDetails {
  readerId: number
  fullName: string
  phone: string | null
  registeredAt: string
  lendings: Lending[]
}

export interface Genre {
  genreId: number
  name: string
  information: string | null
  booksCount: number
}

export interface GenreDetails {
  genreId: number
  name: string
  information: string | null
  books: {
    bookId: number
    title: string
    totalCount: number
    availableCount: number
    description: string | null
  }[]
}

export interface ScalarResult<T> {
  functionName: string
  parameters: Record<string, unknown>
  value: T
}

export interface TopAuthor {
  name: string
  surname: string
  totalBooks: number
}

export interface GenreLending {
  bookNo: number
  title: string
  reader: string
  ticketNo: number
  quantity: number
  lendingDate: string
  returnDate: string | null
}

export interface LentBook {
  title: string
  lentQuantity: number
  year: number | null
  availableCount: number
}
