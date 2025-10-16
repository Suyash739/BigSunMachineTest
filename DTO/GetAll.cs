namespace BigSunWorldMachineTest.DTO
{
    public class GetAll
    {
        public string Title { get; set; }

        public string Author { get; set; }

        public string ISBN { get; set; }

        public int PublishedYear { get; set; }

        public int AvailableCopies { get; set; }

        public string IsAvailable => AvailableCopies > 0 ? "true" : "false";
    }
}
