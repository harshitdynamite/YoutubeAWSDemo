namespace S3Demo
{
    public sealed class CreateBucketDto
    {
        public required string BukcetName { get; init; }
    }

    public sealed class CreateFolderDto
    {
        public required string BukcetName { get; init; }
        public required string FolderPath { get; init; }

    }

    public sealed class PutObjectDto
    {
        public required string BucketName { get; set; }
        public required string Key { get; set; }
        public required IFormFile File { get; set; }
        public Dictionary<string, string>? Metadata { get; set; }

    }

    public sealed class PresignDto
    {
        public required string BucketName { get; set; }
        public required string Key { get; set; }
        public required string Verb { get; set; } // GET, PUT, DELETE
        public int ExpiresMinutes { get; set; } = 15;
    }

}


