using System;
using System.Collections.Generic;

namespace dotnetapp.Models
{
    public class Branch
    {
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime EstablishedDate { get; set; }
        public ICollection<Vehicle> Vehicles { get; set; }
    }
}