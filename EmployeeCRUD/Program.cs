using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeCRUD
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

  
            string apiBaseUrl = "http://localhost:5027/api/Employee"; 

            HttpClient client = new HttpClient();
            try
            {
                Console.WriteLine("Fetching Employees from Web API...");

               
                List<Employee> Employees = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);

                if (Employees != null && Employees.Count > 0)
                {
                    
                    Console.WriteLine("List of Employees from Employees Collection:");
                    foreach (var Employee in Employees)
                    {
                        Console.WriteLine("Employee ID:" + Employee.Id + ",  Name:" + Employee.Name + "  Department:" + Employee.Department + "  MobileNo:"+ Employee.MobileNo +"  Email:"+ Employee.Email);
                    }
                }
                else
                {
                    Console.WriteLine("No Employees found.");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Exception from API:" + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unknown Exception Occurred..!!:" + e.Message);
            }
        }
    }
}
