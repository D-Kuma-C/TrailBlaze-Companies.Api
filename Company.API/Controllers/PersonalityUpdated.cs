namespace company.Api.Controllers
{
    public class PersonalityUpdated
    {
        public Guid Id { get; set; }
        public required string Personality { get; set; }
    }
}
