namespace Auth_ImgAPI.Models
{
    public class RefreshToken
    {
        public string Token { get; set; } = "";
        public string UserName { get; set; } = "";
        public DateTime ExpiraEm { get; set; }
    }
}
