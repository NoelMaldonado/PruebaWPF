using PruebaWPF.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using MySqlConnector;

namespace PruebaWPF.Database
{
    internal class Db
    {
        private readonly string _connection;

        public string Connection => _connection;

        public Db()
        {
            _connection = "Server=localhost;Port=3308;Database=PruebaWPF;Uid=root;Pwd=GrandeFausto5;";
        }

        internal ObservableCollection<UserModel> GetUsers()
        {
            ObservableCollection<UserModel> users = new ObservableCollection<UserModel>();
            string query = "SELECT * FROM Users";
            using (MySqlConnection cn = new MySqlConnection(Connection))
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand(query, cn);
                MySqlDataReader reader  = cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new UserModel() { 
                        Id = (int)reader["id_user"],
                        Nombre = (string)reader["nombre"],
                        Apellido = (string)reader["apellido"],
                        Email = (string)reader["email"],
                        Password = (string)reader["contraseña"],
                    });
                }
                reader.Close();
                cn.Close();
            }
            return users;
        }

        internal void Add(UserModel user)
        {
            string query = "INSERT INTO users(nombre, apellido, email, contraseña) VALUES(@nombre, @apellido, @email, @contraseña)";
            using (MySqlConnection cn = new MySqlConnection(Connection))
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@nombre", user.Nombre);
                cmd.Parameters.AddWithValue("@apellido", user.Apellido);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@contraseña", user.Password);
                cmd.ExecuteNonQuery();
                cn.Close();
            }
        }

        internal void Delete(UserModel user)
        {
            string query = "DELETE FROM users WHERE id_user = @id";
            using (MySqlConnection cn = new MySqlConnection(Connection))
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", user.Id);
                cmd.ExecuteNonQuery ();
                cn.Close();
            }
        }

        internal void Edit(UserModel user)
        {
            string query = "UPDATE Users SET nombre=@nombre, apellido=@apellido, email=@email, contraseña=@contraseña WHERE id_user = @id";
            using (MySqlConnection cn = new MySqlConnection(Connection))
            {
                cn.Open();
                MySqlCommand cmd = new  MySqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@nombre", user.Nombre);
                cmd.Parameters.AddWithValue("@apellido", user.Apellido);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@contraseña", user.Password);
                cmd.Parameters.AddWithValue("@id", user.Id);
                cmd.ExecuteNonQuery () ;
                cn.Close ();
            }
        }
    }
}
