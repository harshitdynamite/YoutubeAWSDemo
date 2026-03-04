using Microsoft.AspNetCore.Mvc;

namespace S3Demo.Controllers
{
    [ApiController]
    [Route("api/s3")]
    public class S3Controller : Controller
    {
        private readonly S3Service _s3;
        public S3Controller(S3Service s3) => _s3 = s3;

        [HttpPost("create-bucket")]
        public async Task<IActionResult> CreateBucketAsync([FromBody] CreateBucketDto dto, CancellationToken ct)
        {
            await _s3.CreateBucketAsync(dto.BukcetName, ct);
            return Ok(new { dto.BukcetName });

        }

        [HttpPost("create-folder")]
        public async Task<IActionResult> CreateFolderAsync([FromBody] CreateFolderDto dto, CancellationToken ct)
        {
            await _s3.CreateFolderAsync(dto.BukcetName, dto.FolderPath, ct);
            return Ok(new { dto.BukcetName, dto.FolderPath });
        }

        [HttpPost("object/upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadObject([FromForm] PutObjectDto dto, CancellationToken ct)
        {
            await _s3.PutObjectAsync(dto.BucketName, dto.Key, dto.File, dto.Metadata, ct);
            return Ok(new
            {
                dto
            .BucketName,
                dto.Key
            });
        }

        [HttpPost("presign")]
        public async Task<IActionResult> CreatePresignedUrl([FromBody] PresignDto dto)
        {
            var url = _s3.CreatePreSignedUrl(dto.BucketName, dto.Key, dto.Verb, dto.ExpiresMinutes);
            return Ok(new { url, dto.Verb });
        }
    }
}
