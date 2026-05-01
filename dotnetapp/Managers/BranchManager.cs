using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using dotnetapp.Models;
using dotnetapp.Exceptions;

namespace dotnetapp.Managers
{
    public class BranchManager
    {
        private List<Branch> branchList = new List<Branch>();
        private int branchIdCounter = 1;
        private string connectionString = ConfigurationManager.ConnectionStrings["appdb"].ConnectionString;


        public void AddBranch()
        {
            Console.Write("Enter Branch Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Branch Location: ");
            string location = Console.ReadLine();

            Branch branch = new Branch
            {
                BranchId = branchIdCounter++,
                Name = name,
                Location = location,
                EstablishedDate = DateTime.Now
            };
            branchList.Add(branch);
            Console.WriteLine("Branch addedd to list successfully!");
        }

        public List<Branch> ListBranches()
        {
            if (branchList.Count == 0)
            {
                Console.WriteLine("No branches in the list.");
                return branchList;
            }

            Console.WriteLine("\n--- Branches in List ---");
            foreach (var branch in branchList)
            {
                Console.WriteLine($"Branch ID: {branch.BranchId}");
                Console.WriteLine($"Name: {branch.Name}");
                Console.WriteLine($"Location: {branch.Location}");
                Console.WriteLine($"Established Date: {branch.EstablishedDate.ToShortDateString()}");
                Console.WriteLine("--------------------------");
            }
            return branchList;
        }
        public void AddBranchToDB()
        {
            try
            {
                Console.Write("Enter Branch Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Branch Location: ");
                string location = Console.ReadLine();

                DateTime establishedDate = DateTime.Now;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Branches (Name, Location, EstablishedDate) VALUES (@Name, @Location,@EstablishedDate)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Location", location);
                        command.Parameters.AddWithValue("@EstablishedDate", establishedDate);
                        command.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("Branch added to DB successfully!");
            }
            catch (SqlException ex)
            {
                throw new DatabaseConnectionException("Database connection or query execution failed.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        public List<Branch> ListBranchesFromDB()
        {
            List<Branch> branches = new List<Branch>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string branchQuery = "SELECT BranchId, Name, Location, EstablishedDate FROM Branches";
                    using (SqlCommand branchCommand = new SqlCommand(branchQuery, connection))
                    {
                        using (SqlDataReader reader = branchCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Branch branch = new Branch
                                {
                                    BranchId = (int)reader["BranchId"],
                                    Name = reader["Name"].ToString(),
                                    Location = reader["Location"].ToString(),
                                    EstablishedDate = (DateTime)reader["EstablishedDate"],
                                    Vehicles = new List<Vehicle>()
                                };
                                branches.Add(branch);
                            }
                        }
                    }
                    Console.WriteLine("\n--- Branches in Database ---");
                    foreach (var branch in branchList)
                    {
                        Console.WriteLine($"Branch ID: {branch.BranchId}");
                        Console.WriteLine($"Name: {branch.Name}");
                        Console.WriteLine($"Location: {branch.Location}");
                        Console.WriteLine($"Established Date: {branch.EstablishedDate.ToShortDateString()}");
                        string vehicleQuery = "SELECT Model FROM Vehicles WHERE @BranchId";
                        using (SqlCommand vehicleCommand = new SqlCommand(vehicleQuery, connection))
                        {
                            vehicleCommand.Parameters.AddWithValue("@BranchId", branch.BranchId);
                            using (SqlDataReader vehicleReader = vehicleCommand.ExecuteReader())
                            {
                                bool hasVehicles = false;
                                while (vehicleReader.Read())
                                {
                                    Console.WriteLine($" Vehicle: {vehicleReader["Model"]}");
                                    hasVehicles = true;
                                }
                                if (!hasVehicles)
                                {
                                    Console.WriteLine("Vehicles: No vehicles available for this branch.");
                                }
                            }
                            Console.WriteLine("------------------------");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseConnectionException("Database connection or query execution failed.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return branches;
        }
    }
}