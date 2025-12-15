namespace Lab3_ApiTesting.Models
{
    public class Slip
    {
        public int id { get; set; }
        public string advice { get; set; }
    }

    public class AdviceResponse
    {
        public Slip slip { get; set; }
    }

    // Для пошуку
    public class SearchResult
    {
        public Slip[] slips { get; set; }
    }
}
