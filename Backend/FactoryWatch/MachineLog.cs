using System.ComponentModel.DataAnnotations;

namespace FactoryWatch
{
    public class MachineLog
    {
        [Key]
        public int Id { get; set; }
        public string MachineName { get; set; }
        public double Temperature { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
