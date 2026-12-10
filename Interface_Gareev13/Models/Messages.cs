using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Gareev13.Models
{
    public class Messages
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime Create {  get; set; }
        public int IdUser { get; set; }
        public Messages() { }
        public Messages(string message, DateTime create, int idUser)
        {
            Message = message;
            Create = create;
            IdUser = idUser;

        }
    }
}
