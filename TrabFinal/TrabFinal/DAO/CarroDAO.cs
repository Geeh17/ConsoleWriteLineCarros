using CarrosApp.Models;
using CarrosApp.Database;
using System;
using System.Data.SqlClient;

namespace CarrosApp.DAO
{
    public class CarroDAO : ICarroDAO
    {
        public void Cadastrar(Carro carro)
        {
            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO CARRO (MARCA, MODELO, ANO, COR) VALUES (@marca, @modelo, @ano, @cor)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@marca", carro.Marca);
                cmd.Parameters.AddWithValue("@modelo", carro.Modelo);
                cmd.Parameters.AddWithValue("@ano", carro.Ano);
                cmd.Parameters.AddWithValue("@cor", carro.Cor);

                cmd.ExecuteNonQuery();
            }
        }

        public Carro BuscarPorModelo(string modelo)
        {
            using (SqlConnection conn = SqlConnectionFactory.GetConnection())
            {
                conn.Open();

                string sql = "SELECT MARCA, MODELO, ANO, COR FROM CARRO WHERE MODELO = @modelo";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@modelo", modelo);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Carro
                    {
                        Marca = reader["MARCA"].ToString(),
                        Modelo = reader["MODELO"].ToString(),
                        Ano = Convert.ToInt32(reader["ANO"]),
                        Cor = reader["COR"].ToString()
                    };
                }

                return null;
            }
        }
    }
}
