using Newtonsoft.Json;
using ServidorSockets;
using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    // CADENA DE CONEXIÓN PARA SQLEXPRESS
    static string conexion = "Server=localhost\\SQLEXPRESS;Database=SocketsBD;Trusted_Connection=True;";

    static void Main()
    {
        TcpListener servidor = new TcpListener(IPAddress.Any, 5000);
        servidor.Start();

        Console.WriteLine("Servidor esperando conexiones...");

        while (true)
        {
            TcpClient cliente = servidor.AcceptTcpClient();
            NetworkStream stream = cliente.GetStream();

            byte[] buffer = new byte[1024];
            int bytesLeidos = stream.Read(buffer, 0, buffer.Length);

            string json = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);

            Console.WriteLine("JSON recibido:");
            Console.WriteLine(json);

            Usuario usuario = JsonConvert.DeserializeObject<Usuario>(json);

            if (Validar(usuario))
            {
                InsertarUsuario(usuario);
                MostrarUsuarios();

                string respuesta = "Usuario guardado correctamente";
                byte[] datos = Encoding.UTF8.GetBytes(respuesta);
                stream.Write(datos, 0, datos.Length);
            }
            else
            {
                string respuesta = "Datos inválidos";
                byte[] datos = Encoding.UTF8.GetBytes(respuesta);
                stream.Write(datos, 0, datos.Length);
            }

            cliente.Close();
        }
    }

    static bool Validar(Usuario u)
    {
        if (string.IsNullOrWhiteSpace(u.nombre)) return false;
        if (string.IsNullOrWhiteSpace(u.correo)) return false;
        if (string.IsNullOrWhiteSpace(u.ciudad)) return false;
        if (string.IsNullOrWhiteSpace(u.telefono)) return false;
        if (u.edad <= 0) return false;

        return true;
    }

    static void InsertarUsuario(Usuario u)
    {
        using (SqlConnection con = new SqlConnection(conexion))
        {
            con.Open();

            string query = "INSERT INTO Usuarios (Nombre, Edad, Correo, Ciudad, Telefono) VALUES (@n,@e,@c,@ci,@t)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@n", u.nombre);
            cmd.Parameters.AddWithValue("@e", u.edad);
            cmd.Parameters.AddWithValue("@c", u.correo);
            cmd.Parameters.AddWithValue("@ci", u.ciudad);
            cmd.Parameters.AddWithValue("@t", u.telefono);

            cmd.ExecuteNonQuery();
        }
    }

    static void MostrarUsuarios()
    {
        using (SqlConnection con = new SqlConnection(conexion))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Usuarios", con);
            SqlDataReader reader = cmd.ExecuteReader();

            Console.WriteLine("Usuarios registrados:");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["Id"] + " | " +
                    reader["Nombre"] + " | " +
                    reader["Edad"] + " | " +
                    reader["Correo"] + " | " +
                    reader["Ciudad"] + " | " +
                    reader["Telefono"]
                );
            }

            Console.WriteLine("---------------------");
        }
    }
}