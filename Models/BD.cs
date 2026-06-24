namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
    private string _connectionString =
        @"Server=localhost;
        DataBase=Turnos;
        Integrated Security=True;
        TrustServerCertificate=True;";

    public List<Turno> ObtenerTurnos()
    {
        List<Turno> Turnos = new List<Turno>();
        using(SqlConnection connection = new SqlConnection(_connectionString)){
            string query = "SELECT * FROM TablaTurnos";
            Turnos = connection.Query<Turno>(query).ToList();
        }
        return Turnos;
    }

    public void AgregarTurno(Turno t)
    {
        string query = "INSERT INTO TablaTurnos (NombreCliente, Servicio, FechaHora, Estado) VALUES (@NombreCliente, @Servicio, @FechaHora, @Estado)";
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Execute(query, new { 
                NombreCliente = t.NombreCliente,
                Servicio = t.Servicio,
                FechaHora = t.FechaHora,
                Estado = t.Estado});
        }
    }

    public void CambiarEstado(int id, string nuevoEstado)
    {
        string query = "UPDATE TablaTurnos SET Estado = @Estado WHERE Id = @id";
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Execute(query, new {Id = id,
                Estado = nuevoEstado});
        }
    }

    public void CambiarFecha(int id, DateTime nuevaFecha)
    {
        string query = "UPDATE TablaTurnos SET FechaHora = @FechaHora WHERE Id = @id";
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Execute(query, new {Id = id,
                FechaHora = nuevaFecha});
        }
    }
}