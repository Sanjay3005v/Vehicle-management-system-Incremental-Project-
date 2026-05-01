using System;
using System.IO;
using System.Text.Json;
using dotnetapp.Models;

namespace dotnetapp
{
    public class VehicleFileHandler
    {
        public void AddVehicleToFile()
        {
            try
            {
                string jsonString = @"{
                    ""VehicleId"": 101,
                    ""Model"": ""Swift"",
                    ""Type"": ""Sedan"",
                    ""RentalPrice"": 2500.00,
                    ""BranchId"": 1
                }";
                Vehicle vehicle = JsonSerializer.Deserialize<Vehicle>(jsonString);
                string filePath = "VehicleData.txt";
                using (StreamWriter writer = new StreamWriter(filePath, append: true))
                {
                    writer.WriteLine($"{vehicle.VehicleId},{vehicle.Model},{vehicle.Type},{vehicle.RentalPrice},{vehicle.BranchId}");
                }
                Console.WriteLine("Vehicle data added to file successfully.");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing vehicle data to file: {ex.Message}");
            }
        }
        public void SaveFileAndDirectoryInfoToFile()
        {
            try
            {
                string vehicleDataPath = "VehicleData.txt";
                string reportPath = "VehicleInfoReport.txt";
                string currentDirectory = Directory.GetCurrentDirectory();

                using (StreamWriter writer = new StreamWriter(reportPath, append: false))
                {
                    writer.WriteLine("========== Vehicle File and Directory Report ==========");
                    writer.WriteLine();

                    writer.WriteLine("--- File Information ---");
                    FileInfo fileInfo = new FileInfo(vehicleDataPath);
                    writer.WriteLine($"File Name: {fileInfo.Name}");
                    writer.WriteLine($"Full Path: {fileInfo.FullName}");
                    writer.WriteLine($"File Size: {fileInfo.Length} bytes");
                    writer.WriteLine($"Created On: {fileInfo.CreationTime}");
                    writer.WriteLine($"Last Modified: {fileInfo.LastWriteTime}");

                    writer.WriteLine();

                    writer.WriteLine($"--- Directory Information ---");
                    DirectoryInfo dirInfo = new DirectoryInfo(currentDirectory);
                    writer.WriteLine($"Directory Name: {dirInfo.Name}");
                    writer.WriteLine($"Full  Path: {dirInfo.FullName}");
                    writer.WriteLine($"Created On: {dirInfo.CreationTime}");
                    writer.WriteLine($"Contains {dirInfo.GetFiles().Length} files and {dirInfo.GetDirectories().Length} subdirectories.");

                    writer.WriteLine();
                    writer.WriteLine(new string('=', 50));

                }
                Console.WriteLine("File and directory info saved to VehicleInfoReport.txt successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file/directory info: {ex.Message}");
            }
        }
    }
}