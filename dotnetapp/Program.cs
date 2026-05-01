using System;
using System.Collections.Generic;
using System.Linq;
using dotnetapp.Managers;

namespace dotnetapp
{
    class Program
    {
        static VehicleManager vehicleManager = new VehicleManager();
        static BranchManager branchManager = new BranchManager();
        static void Main(string[] args)
        {
            while (true)
            {
                DisplayMenu();
                Console.Write("Enter your choice: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        branchManager.AddBranch();
                        break;
                    case 2:
                        branchManager.ListBranches();
                        break;
                    case 3:
                        Console.Write("Enter Branch ID for the vehicle: ");
                        if (int.TryParse(Console.ReadLine(), out int branchId))
                        {
                            vehicleManager.AddVehicle(branchId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Branch ID.");
                        }
                        break;
                    case 4:
                        vehicleManager.ListVehicles();
                        break;
                    case 5:
                        Console.Write("Enter Vehicle Model to find: ");
                        string model = Console.ReadLine();
                        vehicleManager.FindVehicle(model);
                        break;
                    case 6:
                        vehicleManager.EditVehicle();
                        break;
                    case 7:
                        vehicleManager.DeleteVehicle();
                        break;
                    case 8:
                        branchManager.AddBranchToDB();
                        break;
                    case 9:
                        branchManager.ListBranchesFromDB();
                        break;
                    case 10:
                        Console.Write("Enter Branch ID for the vehicle: ");
                        if (int.TryParse(Console.ReadLine(), out int dbBranchId))
                        {
                            vehicleManager.AddVehicleToDB(dbBranchId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Branch ID.");
                        }
                        break;
                    case 11:
                        vehicleManager.ListVehiclesFromDB();
                        break;
                    case 12:
                        vehicleManager.EditVehicleInDB();
                        break;
                    case 13:
                        vehicleManager.DeleteVehicleFromDB();
                        break;
                    case 14:
                        Console.WriteLine("Exiting...");
                        break;
                }
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
        private static void DisplayMenu()
        {
            Console.WriteLine("\nVehicle Rental Management Console App Menu:");
            Console.WriteLine("1. Add Branch to list");
            Console.WriteLine("2. List Branches from list");
            Console.WriteLine("3. Add Vehicle to list");
            Console.WriteLine("4. List Vehicles from list");
            Console.WriteLine("5. Find Vehicle from list");
            Console.WriteLine("6. Edit Vehicle in list");
            Console.WriteLine("7. Delete Vehicle from list");
            Console.WriteLine("8. Add Branch to DB");
            Console.WriteLine("9. List Branches from DB");
            Console.WriteLine("10. Add Vehicle to DB");
            Console.WriteLine("11. List Vehicles from DB");
            Console.WriteLine("12. Edit Vehicles in DB");
            Console.WriteLine("13. Delete Vehicle from DB");
            Console.WriteLine("14. Exit");
        }
    }
}
