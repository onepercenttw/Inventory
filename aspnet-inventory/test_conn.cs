using System;
using Npgsql;

try
{
    string connString = "Host=aws-0-ap-northeast-1.pooler.supabase.com;Port=6543;Database=postgres;Username=postgres.etcvuwjdrnwpqbwozrfl;Password=WS6B7TXa4@9%Yq/;SSL Mode=Require;Trust Server Certificate=true;";
    using var conn = new NpgsqlConnection(connString);
    Console.WriteLine("Connecting...");
    conn.Open();
    Console.WriteLine("Connection successful!");
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
    if (ex.InnerException != null)
    {
        Console.WriteLine("Inner Error: " + ex.InnerException.Message);
    }
}
