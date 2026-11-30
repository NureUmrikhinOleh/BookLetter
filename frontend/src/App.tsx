import { BrowserRouter, NavLink, Route, Routes } from "react-router-dom";
import { BookPage } from "./pages/BookPage";
import { BooksPage } from "./pages/BooksPage";
import { GenresPage } from "./pages/GenresPage";
import { LendingsPage } from "./pages/LendingsPage";
import { ReaderPage } from "./pages/ReaderPage";
import { ReadersPage } from "./pages/ReadersPage";
import { StatsPage } from "./pages/StatsPage";

const links = [
  { to: "/", label: "Книги" },
  { to: "/readers", label: "Читачі" },
  { to: "/lendings", label: "Видачі" },
  { to: "/genres", label: "Жанри" },
  { to: "/stats", label: "Статистика" },
];

function App() {
  return (
    <BrowserRouter>
      <header className="bg-brown text-cream">
        <div className="mx-auto flex h-14 max-w-5xl items-center gap-6 px-4">
          <span className="text-xl font-bold">BookLetter</span>
          <nav className="flex gap-4">
            {links.map((link) => (
              <NavLink
                key={link.to}
                to={link.to}
                end={link.to === "/"}
                className={({ isActive }) =>
                  `py-1 hover:text-accent ${isActive ? "border-b-2 border-accent text-accent" : ""}`
                }
              >
                {link.label}
              </NavLink>
            ))}
          </nav>
        </div>
      </header>

      <main className="mx-auto max-w-5xl px-4 pt-2 pb-8">
        <Routes>
          <Route path="/" element={<BooksPage />} />
          <Route path="/books/:id" element={<BookPage />} />
          <Route path="/readers" element={<ReadersPage />} />
          <Route path="/readers/:id" element={<ReaderPage />} />
          <Route path="/lendings" element={<LendingsPage />} />
          <Route path="/genres" element={<GenresPage />} />
          <Route path="/stats" element={<StatsPage />} />
          <Route path="*" element={<p className="my-4">Сторінку не знайдено.</p>} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}

export default App;
