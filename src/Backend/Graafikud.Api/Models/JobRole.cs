namespace Graafikud.Api.Models
{
    public class JobRole
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int EstablishmentId { get; set; }
        public Establishment? Establishment { get; set; }
    }
}