namespace EpicWorld.Domain.Models
{
    public class CheckDuplicateCode
    {
        public string? id { get; set; }
        public string code { get; set; }
    }

    public class CheckDuplicateName
    {
        public string? id { get; set; }
        public string name { get; set; }
    }
}
