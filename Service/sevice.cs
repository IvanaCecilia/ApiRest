using Microsoft.Data.Sqlite;
using MiApi.Models;

namespace MiApi.Services;
public class LibroService
{
    private readonly string conexion = "Data Source=Base/baseLibros.db";

    public void CrearTabla()
    {
    using var cn = new SqliteConnection(conexion);

    cn.Open();
    var cmd = cn.CreateCommand();


    cmd.CommandText = @"
    CREATE TABLE IF NOT EXISTS Libros
    (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Titulo TEXT NOT NULL,
    Autor TEXT NOT NULL
    );
    ";
    var crearTabla = cn.CreateCommand();
    crearTabla.CommandText = cmd.CommandText;
    crearTabla.ExecuteNonQuery();

    var insertar = cn.CreateCommand();
    insertar.CommandText ="INSERT INTO Libros (Titulo, Autor) VALUES ($titulo, $autor)";

    cmd.ExecuteNonQuery();

    insertar.Parameters.AddWithValue("$titulo", "El señor de los anillos");
    insertar.Parameters.AddWithValue("$autor", "Ana García");
    insertar.ExecuteNonQuery();
    }
}   