using StudentApplication_ADO_.NET_.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApplication_ADO_.NET_.DAL
{
    public interface IStudentRepository
    {
        public Task<bool> AddStudentAsync(Student std);
        public Task<bool> UpdateStudentAsync(Student std);
        public Task<bool> DeleteStudentAsync(int Id);
        public Task<List<Student>> GetAllStudentAsync(int Id);

    }

    public class StudentRepository : IStudentRepository
    {

        private readonly string connectionString = "Server=PRUTHVI\\SQLEXPRESS;Database=store_Procedure;Trusted_Connection=True;TrustServerCertificate=True;";

        //Insert Student
        public async Task<bool> AddStudentAsync(Student std)
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("sp_all_stdOperations", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@action", SqlDbType.VarChar).Value = "insert";
            cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = std.Name;
            cmd.Parameters.Add("@marks", SqlDbType.Decimal).Value = std.Marks;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = std.Id;

            await con.OpenAsync();

            bool res =await  cmd.ExecuteNonQueryAsync() > 0;

            await con.CloseAsync();

            Console.WriteLine(res ? "data Added" : "data not Added");
            return res;
        }


        //Update Student
        public async Task<bool> UpdateStudentAsync(Student std)
        {
            SqlConnection con  = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("sp_all_stdOperations",con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@action", SqlDbType.VarChar).Value = "update";
            cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = std.Name;
            cmd.Parameters.Add("@marks", SqlDbType.Decimal).Value = std.Marks;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = std.Id;

            await con.OpenAsync();

            var res =await  cmd.ExecuteNonQueryAsync() > 0;

            await con.CloseAsync();

            Console.WriteLine(res ? "Data Updated" : "Data not Updated");
            return res;

        }
           

        //Delete Student
        public async Task<bool> DeleteStudentAsync(int Id)
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("sp_all_stdOperations", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@action",SqlDbType.VarChar).Value = "delete";
            cmd.Parameters.Add("@id",SqlDbType.Int).Value = Id;

           await con.OpenAsync();

            var res = await  cmd.ExecuteNonQueryAsync() > 0;

            await con.CloseAsync();

            Console.WriteLine(res ? "Data deleted Succesfully" : "Data not Deleted");
            return res;
        }

        //Get All Student
        public async Task<List<Student>> GetAllStudentAsync(int Id)
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("sp_all_stdOperations", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@action", SqlDbType.VarChar).Value = "select";
           
            await con.OpenAsync();

            SqlDataReader reader = await cmd.ExecuteReaderAsync();

            //await con.CloseAsync();

            List<Student> students = new List<Student>();
            while (reader.Read())
            {
                Student std = new Student()
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Marks = reader.GetDecimal(2)
                };
                students.Add(std);
            }
            return students;

        }
    }
}

