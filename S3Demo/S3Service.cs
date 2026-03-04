using Amazon.S3;
using Amazon.S3.Model;

namespace S3Demo
{
    public class S3Service
    {
        private readonly IAmazonS3 _s3Client;

        public S3Service(IAmazonS3 client) => _s3Client = client;

        public async Task CreateBucketAsync(string bucketName, CancellationToken ct)
        {
            var req = new PutBucketRequest
            {
                BucketName = bucketName,
            };
            await _s3Client.PutBucketAsync(req, ct);
        }

        public async Task CreateFolderAsync(string bukcetName, string folderPath, CancellationToken ct)
        {
            var key = folderPath.Trim('/').Replace("\\", "/") + "/";
            var req = new PutObjectRequest
            {
                BucketName = bukcetName,
                Key = key,
                ContentBody = string.Empty
            };

            await _s3Client.PutObjectAsync(req, ct);

        }

        public async Task PutObjectAsync(string bucketName, string key,IFormFile file, 
            IDictionary<string,string> metadata,CancellationToken ct)
        {
            var fileStream = file.OpenReadStream();
            var req = new PutObjectRequest { 
            BucketName = bucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = file.ContentType

            };

            if (metadata != null)
            { 
                foreach(var kvp in metadata)
                {
                    req.Metadata[kvp.Key] = kvp.Value;
                }
            }
            await _s3Client.PutObjectAsync(req,ct);
        }

        public string CreatePreSignedUrl(string bucketName, string key, string verb, int expirationTime)
        {
            var req = new GetPreSignedUrlRequest { 
            
                BucketName = bucketName,
                Key = key,
                Verb = verb switch
                {
                    "GET" => HttpVerb.GET,
                    "PUT" => HttpVerb.PUT,
                    "DELETE" => HttpVerb.DELETE,
                    _ => throw new ArgumentException("Invalid HTTP verb")
                },
                Expires = DateTime.UtcNow.AddMinutes(expirationTime)
            };
            return _s3Client.GetPreSignedURL(req);
        }

    }
}
