using System;
using System.Data.SqlClient;

namespace ADO_NET_TASK
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Database db = new Database();

                db.ShowCategories();
                Console.Write("Kategoriya ID seç: ");
                int catId = int.Parse(Console.ReadLine());

                db.ShowAuthors(catId);
                Console.Write("Author ID seç: ");
                int authId = int.Parse(Console.ReadLine());

                db.ShowBooks(catId, authId);
                Console.Write("Kitab ID seç: ");
                int bookId = int.Parse(Console.ReadLine());

                Console.WriteLine("Əməliyyat seç (1 - Sil, 2 - Yenilə): ");
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    db.DeleteBook(bookId);
                }
                else if (secim == "2")
                {
                    Console.Write("Yeni kitab adı: ");
                    string newName = Console.ReadLine();
                    db.UpdateBook(bookId, newName);
                }

                Console.WriteLine("Əməliyyat tamamlandı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta baş verdi: " + ex.Message);
            }

            Console.ReadKey();
        }
    }

    class Database
    {
        private readonly string connectionString =
            "Data Source=PC\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;Encrypt=False;";

        public void ShowCategories()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM dbo.CategoriesLibrary", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Kategoriyalar:");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader[0]} - {reader[1]}");
                    }
                }
            }
        }

        public void ShowAuthors(int catId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT DISTINCT a.Id, a.FirstName, a.LastName
                    FROM dbo.AuthorsLibrary a
                    JOIN dbo.BooksLibrary b ON a.Id = b.Id_Author
                    WHERE b.Id_Category = @id", conn);

                cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = catId;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Müəlliflər:");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader[0]} - {reader[1]} {reader[2]}");
                    }
                }
            }
        }

        public void ShowBooks(int catId, int authId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT Id, Name 
                    FROM dbo.BooksLibrary
                    WHERE Id_Category = @c AND Id_Author = @a", conn);

                cmd.Parameters.Add("@c", System.Data.SqlDbType.Int).Value = catId;
                cmd.Parameters.Add("@a", System.Data.SqlDbType.Int).Value = authId;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Kitablar:");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader[0]} - {reader[1]}");
                    }
                }
            }
        }

        public void DeleteBook(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM dbo.BooksLibrary WHERE Id=@i", conn);
                cmd.Parameters.Add("@i", System.Data.SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
                Console.WriteLine("Kitab silindi.");
            }
        }

        public void UpdateBook(int id, string newName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE dbo.BooksLibrary SET Name=@n WHERE Id=@i", conn);
                cmd.Parameters.Add("@n", System.Data.SqlDbType.NVarChar, 100).Value = newName;
                cmd.Parameters.Add("@i", System.Data.SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
                Console.WriteLine("Kitab yeniləndi.");
            }
        }
    }
}
