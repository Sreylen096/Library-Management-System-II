using Microsoft.Data.SqlClient;
using ProjectLibrary;
using System;
using System.Collections.Generic;
using System.Data;

public abstract class BaseRepository<T> where T : class, new()
{
    protected SqlConnection Connection => DatabaseConnection.GetConnection();

    public virtual List<T> GetAll(string query, Func<SqlDataReader, T> mapFunction)
    {
        List<T> items = new List<T>();
        try
        {
            using (SqlCommand command = new SqlCommand(query, Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    items.Add(mapFunction(reader));
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database Error: {ex.Message}");
        }
        return items;
    }

    public virtual bool ExecuteNonQuery(string storedProcedure, Action<SqlCommand> parameterSetter)
    {
        try
        {
            using (SqlCommand command = new SqlCommand(storedProcedure, Connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                parameterSetter(command);
                return command.ExecuteNonQuery() > 0;
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"SQL Error: {ex.Message}");
            return false;
        }
    }
    public bool ExecuteNonQuery(string storedProcedure, Action<SqlCommand> parameterSetter, Func<SqlCommand, bool> outputReader = null)
    {
        bool result = false;

        using (SqlConnection connection = Helper.Connection)
        using (SqlCommand command = new SqlCommand(storedProcedure, connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            parameterSetter(command);  // Add parameters

            command.ExecuteNonQuery();

            // If an output reader is provided, use it to read output parameters
            if (outputReader != null)
            {
                result = outputReader(command);
            }
        }

        return result;
    }


    public virtual T GetById(string query, int id, Func<SqlDataReader, T> mapFunction)
    {
        T item = null;
        try
        {
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.AddWithValue("@ID", id);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        item = mapFunction(reader);
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error Fetching Record: {ex.Message}");
        }
        return item;
    }
}
