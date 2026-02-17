namespace Simple_Chat_App.Models
{
    public class FileMessage
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public byte[] FileData { get; set; } = Array.Empty<byte>();
        public long FileSize { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsImage { get; set; }
    }
}
