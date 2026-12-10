using Interface_Gareev13.Classes;
using Interface_Gareev13.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Gareev13.Interfaces
{
    public interface IMessages
    {
        void All(out List<Messages> Messages);
        void All(bool Update = false);
        void Delete();
    }
}
