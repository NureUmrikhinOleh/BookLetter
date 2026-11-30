import type { ButtonHTMLAttributes, ReactNode } from "react";
import { Link } from "react-router-dom";

// Невеликі спільні компоненти, щоб не повторювати одні й ті самі Tailwind-класи

export const inputClass =
  "min-w-56 rounded border border-[#cbb9a6] bg-paper px-2 py-1.5 text-brown focus:border-accent focus:outline-none";

export const shortInputClass =
  "w-24 rounded border border-[#cbb9a6] bg-paper px-2 py-1.5 text-brown focus:border-accent focus:outline-none";

export function Title({ children }: { children: ReactNode }) {
  return <h1 className="my-4 text-2xl font-bold">{children}</h1>;
}

export function Subtitle({ children }: { children: ReactNode }) {
  return <h2 className="mt-7 mb-2.5 text-lg font-semibold">{children}</h2>;
}

export function Muted({ children }: { children: ReactNode }) {
  return <p className="my-2 text-muted">{children}</p>;
}

export function AppLink({ to, children }: { to: string; children: ReactNode }) {
  return (
    <Link to={to} className="text-accent underline hover:text-accent-dark">
      {children}
    </Link>
  );
}

export function BackLink({ to, children }: { to: string; children: ReactNode }) {
  return (
    <p className="mt-4">
      <AppLink to={to}>← {children}</AppLink>
    </p>
  );
}

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: "primary" | "secondary" | "small";
}

export function Button({ variant = "primary", className = "", ...props }: ButtonProps) {
  const styles = {
    primary: "bg-accent px-3.5 py-1.5 text-paper hover:bg-accent-dark",
    secondary: "border border-brown px-3.5 py-1.5 text-brown hover:bg-head",
    small: "bg-accent px-2.5 py-0.5 text-[13px] text-paper hover:bg-accent-dark",
  };
  return <button className={`cursor-pointer rounded ${styles[variant]} ${className}`} {...props} />;
}

export function Field({ label, children }: { label: string; children: ReactNode }) {
  return (
    <label className="flex flex-col gap-0.5 text-[13px]">
      {label}
      {children}
    </label>
  );
}

export function FormRow({ children, onSubmit }: { children: ReactNode; onSubmit?: (e: React.FormEvent) => void }) {
  const className = "my-2.5 flex flex-wrap items-end gap-2.5";
  return onSubmit ? (
    <form className={className} onSubmit={onSubmit}>
      {children}
    </form>
  ) : (
    <div className={className}>{children}</div>
  );
}

export function Card({ children }: { children: ReactNode }) {
  return <div className="mb-3.5 border border-l-4 border-line border-l-accent bg-paper px-4 py-3">{children}</div>;
}

export function Info({ label, children }: { label: string; children: ReactNode }) {
  return (
    <p className="my-1">
      <b>{label}:</b> {children}
    </p>
  );
}

export function Success({ children }: { children: ReactNode }) {
  return <div className="my-2.5 border border-accent bg-[#f6e9dc] px-3.5 py-2">{children}</div>;
}

export function Result({ children }: { children: ReactNode }) {
  return <span className="ml-2 text-xl font-bold text-accent">{children}</span>;
}

export function Table({ headers, children }: { headers: string[]; children: ReactNode }) {
  return (
    <table className="mt-2 w-full border-collapse bg-paper text-left">
      <thead>
        <tr>
          {headers.map((h, i) => (
            <th key={i} className="border-b border-line bg-head px-2.5 py-2 font-semibold">
              {h}
            </th>
          ))}
        </tr>
      </thead>
      <tbody>{children}</tbody>
    </table>
  );
}

export function Td({ children, className = "" }: { children?: ReactNode; className?: string }) {
  return <td className={`border-b border-line px-2.5 py-2 ${className}`}>{children}</td>;
}
