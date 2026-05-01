using System.Collections.Generic;
using dotnetapp.Models;

namespace dotnetapp.Managers
{
    public interface IBranchManager
    {
        void AddBranch();
        List<Branch> ListBranches();
        void AddBranchToDB();
        List<Branch> ListBranchesFromDB();
    }
}