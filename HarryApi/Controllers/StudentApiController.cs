using HarryApi.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.UI;

namespace HarryApi.Controllers
{
    public class StudentApiController : ApiController
    {
        string cs = ConfigurationManager.ConnectionStrings["xyz"].ConnectionString;

        [HttpGet]
        //1 .Get all Student
        public IHttpActionResult GetStudentList()
        {
            List<Student> list  = new List<Student>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "Select * from Student";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader readSql = cmd.ExecuteReader();

                while (readSql.Read()) {
                    list.Add(new Student
                    {
                        Id = Convert.ToInt32(readSql["Id"]),
                        Name = readSql["Name"].ToString(),
                        email = readSql["email"].ToString(),
                        Fees = Convert.ToDecimal(readSql["Fees"])
                    });
                }
              
            }
            return Json(list);
        }

        //2 .Get by Id 

        [HttpGet]
        public IHttpActionResult GetStudentById(int id)
        {
            Student stu = null;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string qurey = "Select * from Student Where Id = @Id";
                SqlCommand cmd = new SqlCommand(@qurey, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader readsql = cmd.ExecuteReader();

                if(readsql.Read())
                {
                    stu = new Student
                    {
                        Id = Convert.ToInt32(readsql["Id"]),
                        Name = readsql["Name"].ToString(),
                        email = readsql["email"].ToString(),
                        Fees = Convert.ToDecimal(readsql["Fees"])
                    };
                }
            }
            if(stu == null)
            {
                return NotFound();
;
            }
            return Json(stu);
        }

        //3. Insert

        [HttpPost]
        public IHttpActionResult AddStudent(Student student) 
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "Insert into Student(Name,email,Fees) Values (@Name,@email,@Fees)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@email", student.email);
                cmd.Parameters.AddWithValue("@Fees", student.Fees);

                con.Open();
                cmd.ExecuteNonQuery();

            }
            return Json("Employee Added SuccesFully");
        }

        //4.Update
        [HttpPut]
        public IHttpActionResult UpdateStudent(int id, Student student)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE STUDENT SET Name=@Name,email=@email,Fees=@Fees WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query,con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@email", student.email);
                cmd.Parameters.AddWithValue("@Fees", student.Fees);

                con.Open();
               int row = cmd.ExecuteNonQuery();

                if(row == 0)
                {
                    return NotFound();
                }
            }
            return Json("Employee Update SuccessFully");
        }
        [HttpDelete]

        public IHttpActionResult DeleteStudent(int id)
        {
            using(SqlConnection con = new SqlConnection(cs))
            {
                string query = "DELETE from Student WHERE Id=@Id";
                SqlCommand cmd =new SqlCommand(query,con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                int row = cmd.ExecuteNonQuery();

                if (row == 0) 
                {
                    return NotFound();  
                }
                return Json("Employeee Delete SuccesFully");
            }
        }

    }
}
