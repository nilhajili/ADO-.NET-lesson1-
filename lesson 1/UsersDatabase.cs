namespace lesson_1;
using System.Data.SqlClient;
using System;

public class UsersDatabase
{
    private readonly string _connectionString;

    public UsersDatabase(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool AddUser(User user)
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        conn.Open();
        
        string checkQuery = "SELECT COUNT(*) FROM Users WHERE UserName=@username";
        SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
        checkCmd.Parameters.AddWithValue("@username", user.UserName);

        int exists = (int)checkCmd.ExecuteScalar();
        if (exists > 0) return false; 
        
        string query = @"INSERT INTO Users (UserName, Password, FirstName, LastName, Age, Gender) 
                         VALUES (@UserName, @Password, @FirstName, @LastName, @Age, @Gender)";
        SqlCommand cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@UserName", user.UserName);
        cmd.Parameters.AddWithValue("@Password", user.Password);
        cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
        cmd.Parameters.AddWithValue("@LastName", user.LastName);
        cmd.Parameters.AddWithValue("@Age", user.Age);
        cmd.Parameters.AddWithValue("@Gender", user.Gender);

        cmd.ExecuteNonQuery();
        return true;
    }

    public User? GetUser(string username, string password)
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        conn.Open();

        string query = "SELECT * FROM Users WHERE UserName=@UserName AND Password=@Password";
        SqlCommand cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@UserName", username);
        cmd.Parameters.AddWithValue("@Password", password);

        SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = (int)reader["Id"],
                UserName = reader["UserName"].ToString(),
                Password = reader["Password"].ToString(),
                FirstName = reader["FirstName"].ToString(),
                LastName = reader["LastName"].ToString(),
                Age = (int)reader["Age"],
                Gender = (bool)reader["Gender"]
            };
        }
        return null;
    }
}
