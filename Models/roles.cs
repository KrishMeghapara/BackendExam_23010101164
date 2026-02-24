namespace Backend.Models
{
    public class roles
    {
        public int id { get; set; }
        public string name { get; set; }

        public ICollection<users> Users { get; set; }


    }
}
