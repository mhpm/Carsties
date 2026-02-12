using Npgsql;
try {
    using var conn = new NpgsqlConnection("Host=localhost;Database=auctions;Username=postgres;Password=postgrespw");
    await conn.OpenAsync();
    Console.WriteLine("Connection successful!");
} catch (Exception ex) {
    Console.WriteLine("Connection failed: " + ex.Message);
    if (ex.InnerException != null) Console.WriteLine("Inner: " + ex.InnerException.Message);
}
