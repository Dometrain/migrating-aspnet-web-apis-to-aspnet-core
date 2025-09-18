namespace NationalParkTours.DTO
{
    public class TourWithIdandUrlDto
    {
        public int TourId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Url { get; set; }
    }
}