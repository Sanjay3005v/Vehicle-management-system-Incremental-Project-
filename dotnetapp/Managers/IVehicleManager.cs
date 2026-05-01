using System.Collections.Generic;
using dotnetapp.Models;


namespace dotnetapp.Managers
{
    public interface IVehicleManager
    {
        void AddVehicle(int branchId);
        List<Vehicle> ListVehicles();
        Vehicle FindVehicle(string vehicleModel);
        void EditVehicle();
        void DeleteVehicle();
        void AddVehicleToDB(int branchId);
        List<Vehicle> ListVehiclesFromDB();
        void EditVehicleInDB();
        void DeleteVehicleFromDB();
    }

}