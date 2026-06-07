using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Database_First_AuthorsAndBooks;

public partial class AuthorsAndBooksContext : DbContext
{
    public AuthorsAndBooksContext()
    {
    }

    public AuthorsAndBooksContext(DbContextOptions<AuthorsAndBooksContext> options)
        : base(options)
    {
    }

    public DbSet<Author> Authors { get; set; }

    public DbSet<Book> Books { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-77K3LAH\\SQLEXPRESS;Database=AuthorsAndBooks;Integrated Security=SSPI;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Authors__3214EC0772C7A0B2");

            entity.HasIndex(e => e.FullName, "UQ__Authors__89C60F110ADF3380").IsUnique();

            entity.Property(e => e.FullName).HasMaxLength(50);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Books__3214EC078F35B08B");

            entity.HasIndex(e => e.Name, "UQ__Books__737584F67CA5BD2A").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.Author).WithMany(p => p.Books)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Books__AuthorId__4F7CD00D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
