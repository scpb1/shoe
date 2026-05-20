using Npgsql;
using System.Data;

namespace shoeshop.Services
{
    public static class DatabaseManager
    {
        private static readonly string _connectionString = "Host=localhost;Port=5555;Database=shoes_shop;User Id=postgres;Password=1234";

        /// <summary>
        /// Вспомогательный метод для подключения к БД
        /// </summary>
        /// <returns>Возращает открытое подключение</returns>
        private static NpgsqlConnection CreateConnetion()
        {
            var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Метод для выполнения SELECT-запросов (выборка)
        /// </summary>
        /// <param name="sql">Текст запроса</param>
        /// <param name="parameters">Параметры запроса</param>
        /// <returns>DataTable</returns>
        public static DataTable ExecuteQuery(string sql, params NpgsqlParameter[] parameters)
        {
            var dt = new DataTable();

            try
            {
                using var connection = CreateConnetion();
                using var cmd = new NpgsqlCommand(sql, connection);
                if (parameters != null) cmd.Parameters.AddRange(parameters);

                using var adapter = new NpgsqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }

            return dt;
        }

        /// <summary>
        /// Метод для выполнения INSERT-, UPDATE-, DELETE-запросов
        /// </summary>
        /// <param name="sql">Текст запроса</param>
        /// <param name="parameters">Параметры запроса</param>
        /// <returns>int</returns>
        public static int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            try
            {
                using var connection = CreateConnetion();
                using var cmd = new NpgsqlCommand(sql, connection);
                if (parameters != null)
                    foreach (var p in parameters)
                    {
                        if (p.Value == null)
                        {
                            p.Value = DBNull.Value;
                        }
                    }
                cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteNonQuery();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
                return -1;
            }
        }

        // метод для выполнения запроса, возвращающего одно значение
        public static object ExecuteScalar(string sql, params NpgsqlParameter[] parameters)
        {
            try
            {
                using var connection = CreateConnetion();
                using var cmd = new NpgsqlCommand(sql, connection);
                if (parameters != null) cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteScalar();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public static object ExecuteFunction(string functionName, params NpgsqlParameter[] parameters)
        {
            var paramlist = parameters?.Length > 0
                ? string.Join(", ", Array.ConvertAll(parameters, p => p.ParameterName))
                : "";
            return ExecuteScalar($"SELECT {functionName}({paramlist});", parameters);

        }


    }
}
