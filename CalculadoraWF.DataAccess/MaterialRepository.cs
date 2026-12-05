using CalculadoraWF.Entities;
using Microsoft.Data.SqlClient;

namespace CalculadoraWF.DataAccess
{
    /// <summary>
    /// Capa de acceso a datos: única clase que habla con la base de datos SQL Server.
    /// </summary>
    public class MaterialRepository
    {
        private const string SelectColumns =
            "Id, Name, Description, Category, Brand, Quantity, MinimumExistence, MaximumExistence, BarCode, AdmissionDate";

        private readonly string connectionString;

        public MaterialRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>Crea la base de datos y la tabla Materials si todavía no existen.</summary>
        public void EnsureDatabase()
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = $"IF DB_ID(@name) IS NULL CREATE DATABASE [{databaseName.Replace("]", "]]")}]";
                command.Parameters.AddWithValue("@name", databaseName);
                command.ExecuteNonQuery();
            }

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = """
                    IF OBJECT_ID('dbo.Materials', 'U') IS NULL
                    CREATE TABLE dbo.Materials (
                        Id               INT IDENTITY(1,1) PRIMARY KEY,
                        Name             NVARCHAR(50)  NOT NULL,
                        Description      NVARCHAR(100) NOT NULL,
                        Category         NVARCHAR(100) NOT NULL,
                        Brand            NVARCHAR(50)  NOT NULL,
                        Quantity         INT           NOT NULL,
                        MinimumExistence INT           NOT NULL,
                        MaximumExistence INT           NOT NULL,
                        BarCode          NVARCHAR(12)  NOT NULL,
                        AdmissionDate    DATETIME2     NOT NULL,
                        CONSTRAINT CK_Materials_Existence CHECK (MinimumExistence >= 0 AND MaximumExistence >= MinimumExistence),
                        CONSTRAINT CK_Materials_Quantity  CHECK (Quantity >= 0 AND Quantity <= MaximumExistence)
                    )
                    """;
                command.ExecuteNonQuery();
            }
        }

        public List<Material> GetAll()
        {
            var materials = new List<Material>();

            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand($"SELECT {SelectColumns} FROM dbo.Materials ORDER BY Id", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                materials.Add(Map(reader));
            }

            return materials;
        }

        public Material? GetById(int id)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand($"SELECT {SelectColumns} FROM dbo.Materials WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        /// <summary>Inserta el material y devuelve el Id generado por la base de datos.</summary>
        public int Insert(Material material)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand("""
                INSERT INTO dbo.Materials
                    (Name, Description, Category, Brand, Quantity, MinimumExistence, MaximumExistence, BarCode, AdmissionDate)
                OUTPUT INSERTED.Id
                VALUES
                    (@Name, @Description, @Category, @Brand, @Quantity, @MinimumExistence, @MaximumExistence, @BarCode, @AdmissionDate)
                """, connection);
            AddParameters(command, material);
            command.Parameters.AddWithValue("@AdmissionDate", material.AdmissionDate);
            return (int)command.ExecuteScalar();
        }

        /// <summary>Actualiza el material. Devuelve false si no existe.</summary>
        public bool Update(Material material)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand("""
                UPDATE dbo.Materials SET
                    Name = @Name,
                    Description = @Description,
                    Category = @Category,
                    Brand = @Brand,
                    Quantity = @Quantity,
                    MinimumExistence = @MinimumExistence,
                    MaximumExistence = @MaximumExistence,
                    BarCode = @BarCode
                WHERE Id = @Id
                """, connection);
            AddParameters(command, material);
            command.Parameters.AddWithValue("@Id", material.Id);
            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>Elimina el material. Devuelve false si no existe.</summary>
        public bool Delete(int id)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM dbo.Materials WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            return command.ExecuteNonQuery() > 0;
        }

        private static void AddParameters(SqlCommand command, Material material)
        {
            command.Parameters.AddWithValue("@Name", material.Name);
            command.Parameters.AddWithValue("@Description", material.Description);
            command.Parameters.AddWithValue("@Category", material.Category);
            command.Parameters.AddWithValue("@Brand", material.Brand);
            command.Parameters.AddWithValue("@Quantity", material.Quantity);
            command.Parameters.AddWithValue("@MinimumExistence", material.MinimumExistence);
            command.Parameters.AddWithValue("@MaximumExistence", material.MaximumExistence);
            command.Parameters.AddWithValue("@BarCode", material.BarCode);
        }

        private static Material Map(SqlDataReader reader) =>
            new(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetInt32(6),
                reader.GetInt32(7),
                reader.GetString(8),
                reader.GetInt32(5),
                reader.GetDateTime(9));
    }
}
