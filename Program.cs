using Microsoft.EntityFrameworkCore;


namespace EFcore1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BookstoreContext();

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            var author = new Author
            {
                FirstName = "Naguib",
                LastName = "Mahfouz",
                Email = "naguib@example.com",
                Biography = "Egyptian writer and Nobel Prize winner.",
                DateOfBirth = new DateTime(1911, 12, 11)
            };

            var category = new Category
            {
                Name = "Fiction",
                Description = "Novels and short stories",
                IsActive = true
            };

            context.Books.Add(new Book
            {
                Title = "Palace Walk",
                ISBN = "9780385264662",
                Price = 15.99m,
                Pages = 498,
                PublicationYear = 1956,
                InStock = true,
                Author = author,
                Category = category
            });

            context.SaveChanges();

            foreach (var b in context.Books.Include(x => x.Author).Include(x => x.Category))
            {
                Console.WriteLine($"{b.Title} | {b.Author.FullName} | {b.Category.Name} | {b.Price}");
            }

            Console.WriteLine();
            Console.WriteLine("Schema:");

            var connection = context.Database.GetDbConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                "Select TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE, NUMERIC_PRECISION, NUMERIC_SCALE " +
                "From INFORMATION_SCHEMA.COLUMNS Order by TABLE_NAME, ORDINAL_POSITION";

            using var reader = command.ExecuteReader();
            Console.WriteLine($"{"Table",-16}{"Column",-18}{"Type",-10}{"Length",-8}{"Nullable",-9}{"Precision"}");

            while (reader.Read())
            {
                var length = reader.IsDBNull(3) ? "-" : reader.GetInt32(3).ToString();
                var precision = reader.IsDBNull(5) ? "-" : $"{reader.GetByte(5)},{reader.GetInt32(6)}";
                Console.WriteLine($"{reader.GetString(0),-16}{reader.GetString(1),-18}{reader.GetString(2),-10}{length,-8}{reader.GetString(4),-9}{precision}");
            }
        }
    }
}