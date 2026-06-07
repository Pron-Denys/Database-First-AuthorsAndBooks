using System;
using System.Collections.Generic;

namespace Database_First_AuthorsAndBooks;

public partial class Author
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public virtual ICollection<Book> Books { get; set; }
}
