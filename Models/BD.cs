namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
    private static string _connectionString =
        @"Server=localhost;
        DataBase=Turnos;
        Integrated Security=True;
        TrustServerCertificate=True;";

    public static List<Turno> ObtenerTurnos()
    {
        List<Turno> Turnos = new List<Turno>();
        using(SqlConnection connection = new SqlConnection(_connectionString)){
            string query = "SELECT * FROM TablaTurnos";
            Turnos = connection.Query<Turno>(query).ToList();
        }
        return Turnos;
    }

    public static void AgregarTurno(Turno t)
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

    public static int CambiarEstado(int id, string nuevoEstado)
    {
        List<Turno> turnos = new List<Turno>();
        Turno turno = turnos[id];
        if(turno.Estado != ""){
            turno.Estado = nuevoEstado;
            return 1;
        }
        return 0;
    }
}