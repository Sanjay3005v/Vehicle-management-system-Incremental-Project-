using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Data.SqlClient;
using dotnetapp.Models;
using dotnetapp.Exceptions;

namespace dotnetapp.Managers
{
    public class VehicleManager
    {
        private List<Vehicle> vehicleList = new List<Vehicle>();
        private int vehicleIdCounter = 1;
        private string connectionString = ConfigurationManager.ConnectionStrings["appdb"].ConnectionString;

        public void AddVehicle(int branchId)
        {
            Console.Write("Enter Vehicle Model: ");
            string model = Console.ReadLine();

            Console.Write("Enter Vehicle Type: ");
            string type = Console.ReadLine();

            Console.Write("Enter Rental Price: ");
            string priceInput = Console.ReadLine();

            if (!decimal.TryParse(priceInput, out decimal rentalPrice))
            {
                Console.WriteLine("Invalid rental price. Please enter a numeric value.");
                return;
            }
            Vehicle vehicle = new Vehicle
            {
                VehicleId = vehicleIdCounter++,
                Model = model,
                Type = type,
                RentalPrice = rentalPrice,
                BranchId = branchId
            };
            vehicleList.Add(vehicle);
            Console.WriteLine("Vehicle added to list successfully!");
        }

        public List<Vehicle> ListVehicles()
        {
            if (vehicleList.Count == 0)
            {
                Console.WriteLine("No vehicles in the list.");
                return vehicleList;
            }

            Console.WriteLine("\n--- Vehicle in List ---");
            foreach (var vehicle in vehicleList)
            {
                Console.WriteLine($"Vehicle ID: {vehicle.VehicleId}");
                Console.WriteLine($"Model: {vehicle.Model}");
                Console.WriteLine($"Type: {vehicle.Type}");
                Console.WriteLine($"Rental Price: {vehicle.RentalPrice}");
                Console.WriteLine($"Branch ID: {vehicle.BranchId}");
                Console.WriteLine("---------------------------");
            }
            return vehicleList;
        }

        public Vehicle FindVehicle(string vehicleModel)
        {
            Vehicle vehicle = vehicleList.Find(v => v.Model.Equals(vehicleModel, StringComparison.OrdinalIgnoreCase));

            if (vehicle != null)
            {
                Console.WriteLine($"Vehicle Found - ID: {vehicle.VehicleId}, Model: {vehicle.Model}, Type: {vehicle.Type}, Price: {vehicle.RentalPrice}");
            }
            else
            {
                Console.WriteLine("Vehicle not found in list.");
            }
            return vehicle;
        }

        public void EditVehicle()
        {
            Console.WriteLine("Enter Vehicle ID to edit: ");
            string idInput = Console.ReadLine();

            if (!int.TryParse(idInput, out int vehicleId))
            {
                Console.WriteLine("Invalid Vehicle ID.");
                return;
            }

            Vehicle vehicle = vehicleList.Find(v => v.VehicleId == vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }
            Console.WriteLine("Enter new Vehicle Model (leave empty to keep current): ");
            string model = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(model))
            {
                vehicle.Model = model;
            }
            Console.Write("Enter ne Rental Price (leave empty to keep current): ");
            string priceInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal rentalPrice))
            {
                vehicle.RentalPrice = rentalPrice;
            }
            Console.WriteLine("Vehicle information updated successfully!");
        }
        public void DeleteVehicle()
        {
            Console.Write("Enter Vehicle ID to delete: ");
            string idInput = Console.ReadLine();

            if (!int.TryParse(idInput, out int vehicleId))
            {
                Console.WriteLine("Invalid Vehicle ID.");
                return;
            }

            Vehicle vehicle = vehicleList.Find(v => v.VehicleId == vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            vehicleList.Remove(vehicle);
            Console.WriteLine("Vehicle deleted successfully!");
        }
        public void AddVehicleToDB(int branchId)
        {
            try
            {
                Console.Write("Enter Vehicle Model: ");
                string model = Console.ReadLine();

                Console.Write("Enter Vehicle Type: ");
                string type = Console.ReadLine();

                Console.Write("Enter Rental Price: ");
                string priceInput = Console.ReadLine();

                if (!decimal.TryParse(priceInput, out decimal rentalPrice))
                {
                    Console.WriteLine("Invalid rental price. Please enter a numeric value.");
                    return;
                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Vehicles (Model, Type, RentalPrice, BranchId) VALUES (@Model, @Type, @RentalPrice, @BranchId)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Model", model);
                        command.Parameters.AddWithValue("@Type", type);
                        command.Parameters.AddWithValue("@RentalPrice", rentalPrice);
                        command.Parameters.AddWithValue("@BranchId", branchId);
                        command.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("Vehicle added to DB successfuly!");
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
        public List<Vehicle> ListVehiclesFromDB()
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT v.VehicleId, v.Model, v.Type, v.RentalPrice, b.Name as BranchName
                                    FROM Vehicles v
                                    JOIN Branches b ON v.BranchId = b. BranchId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine("\n--- Vehicles in Database ---");
                            while (reader.Read())
                            {
                                Vehicle vehicle = new Vehicle
                                {
                                    VehicleId = (int)reader["VehicleId"],
                                    Model = reader["Model"].ToString(),
                                    Type = reader["Type"].ToString(),
                                    RentalPrice = (decimal)reader["RentalPrice"]
                                };
                                vehicles.Add(vehicle);
                                Console.WriteLine($"Vehicle ID: {vehicle.VehicleId}");
                                Console.WriteLine($"Model : {vehicle.Model}");
                                Console.WriteLine($"Type : {vehicle.Type}");
                                Console.WriteLine($"Rental Price : {vehicle.RentalPrice:F2}");
                                Console.WriteLine($"Branch: {reader["BranchName"]}");
                                Console.WriteLine("-------------------------");
                            }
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
            return vehicles;
        }

        public void EditVehicleInDB()
        {
            try
            {
                Console.Write("Enter Vehicle ID to edit: ");
                string idInput = Console.ReadLine();

                if (!int.TryParse(idInput, out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Console.Write("Enter new Vehicle Model (leave empty to keep current): ");
                string newModel = Console.ReadLine();
                Console.Write("Enter new Vehicle Type (leave empty to keep current): ");
                string newType = Console.ReadLine();
                Console.Write("Enter new Rental Price (leave empty to keep current): ");
                string priceInput = Console.ReadLine();
                StringBuilder query = new StringBuilder("UPDAte Vehicles SET ");
                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(newModel))
                {
                    query.Append("Modle = @NewModel, ");
                    parameters.Add(new SqlParameter("@NewModel", newModel));
                }
                if (!string.IsNullOrWhiteSpace(newType))
                {
                    query.Append("Type = @NewType, ");
                    parameters.Add(new SqlParameter("@NewType", newType));
                }
                if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal newRentalPrice))
                {
                    query.Append("RentalPrice = @NewRentalPrice, ");
                    parameters.Add(new SqlParameter("@NewRentalPrice", newRentalPrice));
                }

                if (parameters.Count == 0)
                {
                    Console.WriteLine("No change entered.");
                    return;
                }

                string finalQuery = query.ToString().TrimEnd(' ').TrimEnd(',');
                finalQuery += " WHERE VehicleId = @VehicleId";
                parameters.Add(new SqlParameter("@VehicleId", vehicleId));

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(finalQuery, connection))
                    {
                        command.Parameters.AddRange(parameters.ToArray());
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Vehicle information updated successfuly!");
                        }
                        else
                        {
                            Console.WriteLine("Vehicle not found.");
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
        }

        public void DeleteVehicleFromDB()
        {
            try
            {
                Console.Write("Enter Vehicle ID to delete: ");
                string idInput = Console.ReadLine();

                if (!int.TryParse(idInput, out int vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle id");
                    return;
                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Vehicles WHERE VehiclsId = @VehicleId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleId", vehicleId);
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Vehicle not found.");
                        }
                        else
                        {
                            Console.WriteLine("Vehicle not found.");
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
        }
    }
}