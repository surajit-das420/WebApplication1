public class Message
{
    public  int Id { get; set; }
    public required string username{ get; set; }
    public required string text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}