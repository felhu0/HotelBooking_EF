namespace HotellBokning_EF.Services
{
    public class BookingResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        public static BookingResult Ok()
            => new BookingResult { Success = true };

        public static BookingResult Fail(string message)
            => new BookingResult { Success = false, ErrorMessage = message };
    }
}
