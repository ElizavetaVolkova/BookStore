namespace BookStore.Classes
{
    public class Catalog
    {
        public Dictionary<Guid, Book> Books = new Dictionary<Guid, Book>();
        public List<string> Authors = new List<string>();
        public List<string> Genres = new List<string>();
        public List<string> Titles = new List<string>();

        Dictionary<int, string> authorDict = new Dictionary<int, string>();
        Dictionary<int, string> genreDict = new Dictionary<int, string>();
        Dictionary<int, string> titlesDict = new Dictionary<int, string>();
        public Catalog()
        {
            LoadAuthors();
            LoadGenres();
            LoadBooks();
        }

        string FindFile(string name)
        {
            string dir = Directory.GetCurrentDirectory();
            while (dir != null)
            {
                string path = Path.Combine(dir, name);
                if (File.Exists(path)) return path;
                dir = Directory.GetParent(dir)?.FullName;
            }
            return null;
        }

        void LoadAuthors()
        {
            string file = FindFile("Authors.txt");
            if (file == null) return;

            foreach (string line in File.ReadAllLines(file))
            {
                int dot = line.IndexOf('.');
                if (dot > 0 && int.TryParse(line.Substring(0, dot), out int id))
                {
                    string name = line.Substring(dot + 1).Trim();
                    authorDict[id] = name;
                    Authors.Add(name);
                }
            }
        }
        void LoadGenres()
        {
            string file = FindFile("Genres.txt");
            if (file == null) return;

            foreach (string line in File.ReadAllLines(file))
            {
                int dot = line.IndexOf('.');
                if (dot > 0 && int.TryParse(line.Substring(0, dot), out int id))
                {
                    string name = line.Substring(dot + 1).Trim();
                    genreDict[id] = name;
                    Genres.Add(name);
                }
            }
        }
        void LoadBooks()
        {
            string file = FindFile("Books.txt");
            if (file == null) return;

            foreach (string line in File.ReadAllLines(file))
            {
                int dot = line.IndexOf('.');
                if (dot <= 0) continue;

                string[] parts = line.Substring(dot + 1).Split(',');
                if (parts.Length < 4) continue;

                string title = parts[0].Trim();

                if (!int.TryParse(parts[1].Trim(), out int authorId)) continue;
                if (!int.TryParse(parts[2].Trim(), out int genreId)) continue;

                bool discount = parts[3].Trim().ToLower() == "true";

                string author = "Unknown";
                if (authorDict.ContainsKey(authorId))
                    author = authorDict[authorId];

                string genre = "Unknown";
                if (genreDict.ContainsKey(genreId))
                    genre = genreDict[genreId];

                Guid id = Guid.NewGuid();
                Books.Add(id, new Book(id, title, author, genre, discount));
            }
        }

        public List<Book> GetBooks(string author, string genre)
        {
            List<Book> result = new List<Book>();

            foreach (Book book in Books.Values)
            {
                bool matchAuthor = string.IsNullOrEmpty(author) || book.Author == author;
                bool matchGenre = string.IsNullOrEmpty(genre) || book.Genre == genre;

                if (matchAuthor && matchGenre)
                {
                    result.Add(book);
                }
            }
            return result;
        }
        public void Add(Book book)
        {
            if (book != null && book.Id != Guid.Empty)
            {
                Books[book.Id] = book;
            }
        }
        public void Remove(Guid id)
        {
            if (Books.ContainsKey(id))
            {
                Books.Remove(id);
            }
        }
        public void Update(Book book)
        {
            if (book != null && Books.ContainsKey(book.Id))
            {
                Books[book.Id] = book;
            }
        }
    }
}