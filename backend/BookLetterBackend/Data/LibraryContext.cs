using System;
using System.Collections.Generic;
using BookLetterBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Data;

public partial class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Lending> Lendings { get; set; }

    public virtual DbSet<Reader> Readers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.AuthorId).HasName("PK__Authors__86516BCFE1B129A7");

            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.BirthYear).HasColumnName("birth_year");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Surname)
                .HasMaxLength(50)
                .HasColumnName("surname");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId).HasName("PK__Books__490D1AE15DA9C6DA");

            entity.ToTable(tb => tb.HasTrigger("tr_Books_WorkingTimeGuard"));

            entity.Property(e => e.BookId).HasColumnName("book_id");
            entity.Property(e => e.AvailableCount).HasColumnName("available_count");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasDefaultValue("Немає", "description_constraint")
                .HasColumnName("description");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
            entity.Property(e => e.TotalCount).HasColumnName("total_count");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasMany(d => d.Authors).WithMany(p => p.Books)
                .UsingEntity<Dictionary<string, object>>(
                    "BooksAuthor",
                    r => r.HasOne<Author>().WithMany()
                        .HasForeignKey("AuthorId")
                        .HasConstraintName("FK__Books_Aut__autho__571DF1D5"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("BookId")
                        .HasConstraintName("FK__Books_Aut__book___5629CD9C"),
                    j =>
                    {
                        j.HasKey("BookId", "AuthorId").HasName("PK__Books_Au__A1680C5D694E65CE");
                        j.ToTable("Books_Authors");
                        j.IndexerProperty<int>("BookId").HasColumnName("book_id");
                        j.IndexerProperty<int>("AuthorId").HasColumnName("author_id");
                    });

            entity.HasMany(d => d.Genres).WithMany(p => p.Books)
                .UsingEntity<Dictionary<string, object>>(
                    "BooksGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .HasConstraintName("FK__Books_Gen__genre__5AEE82B9"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("BookId")
                        .HasConstraintName("FK__Books_Gen__book___59FA5E80"),
                    j =>
                    {
                        j.HasKey("BookId", "GenreId").HasName("PK__Books_Ge__788932352203F894");
                        j.ToTable("Books_Genres");
                        j.IndexerProperty<int>("BookId").HasColumnName("book_id");
                        j.IndexerProperty<int>("GenreId").HasColumnName("genre_id");
                    });
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.GenreId).HasName("PK__Genres__18428D421FEEE68E");

            entity.HasIndex(e => e.Name, "UQ__Genres__72E12F1B79597935").IsUnique();

            entity.Property(e => e.GenreId).HasColumnName("genre_id");
            entity.Property(e => e.Information)
                .HasMaxLength(300)
                .HasColumnName("information");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Lending>(entity =>
        {
            entity.HasKey(e => e.LendingId).HasName("PK__Lendings__C68C979C76763747");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("tr_LendingsLogging");
                    tb.HasTrigger("tr_Lendings_GenreInfo");
                    tb.HasTrigger("tr_Lendings_Stock");
                });

            entity.Property(e => e.LendingId).HasColumnName("lending_id");
            entity.Property(e => e.BookId).HasColumnName("book_id");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.LendingDate)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("lending_date");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.ReaderId).HasColumnName("reader_id");
            entity.Property(e => e.ReturnDate).HasColumnName("return_date");
            entity.Property(e => e.TicketNo).HasColumnName("ticket_no");

            entity.HasOne(d => d.Book).WithMany(p => p.Lendings)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lendings__book_i__5224328E");

            entity.HasOne(d => d.Reader).WithMany(p => p.Lendings)
                .HasForeignKey(d => d.ReaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lendings__reader__531856C7");
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.HasKey(e => e.ReaderId).HasName("PK__Readers__40E3828883425FC4");

            entity.Property(e => e.ReaderId).HasColumnName("reader_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RegisteredAt)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("registered_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
