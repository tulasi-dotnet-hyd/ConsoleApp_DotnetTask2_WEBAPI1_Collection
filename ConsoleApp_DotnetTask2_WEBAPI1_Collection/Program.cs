using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ConsoleApp_DotnetTask2_WEBAPI1_Collection
{

    internal class Program
    {
        private const string Value = "No employees found.";

        static async Task Main(string[] args)
        {
            string apiBaseUrl = "http://localhost:5042/api/Employees";
            HttpClient client = new HttpClient();
            try
            {
                Console.WriteLine("Fetching Employees from the Web API...");

                // Make an HTTP GET request
                List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);

                if (employees != null && employees.Count > 0)
                {
                    Console.WriteLine("List of Employees from Employees Collection:");
                    foreach (var employee in employees)
                    {
                        Console.WriteLine($"Employee ID: {employee.Id}, Name: {employee.Name}, Department: {employee.Department},MobileNo:{employee.MobileNo},Email:{employee.Email}");
                    }
                }
                else
                {
                    Console.WriteLine(Value);
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Exception from API: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unknown Exception Occurred: " + e.Message);
            }
        }
    }
}
