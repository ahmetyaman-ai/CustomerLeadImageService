using CustomerLeadImageService.Domain.Entities;
using CustomerLeadImageService.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CustomerLeadImageService.Application.Images
{
    public interface IImageService
    {
        Task<IReadOnlyList<ImageResponse>> AddImagesAsync(
            ImageOwnerType ownerType,
            int ownerId,
            IEnumerable<SingleImageDto> images,
            CancellationToken ct = default);

        Task<IReadOnlyList<ImageResponse>> ListAsync(
            ImageOwnerType ownerType,
            int ownerId,
            CancellationToken ct = default);

        Task<bool> DeleteAsync(
            ImageOwnerType ownerType,
            int ownerId,
            int imageId,
            CancellationToken ct = default);
    }

    public class ImageService : IImageService
    {
        private const int MaxImagesPerOwner = 10;
        private readonly AppDbContext _db;

        public ImageService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<ImageResponse>> AddImagesAsync(
            ImageOwnerType ownerType,
            int ownerId,
            IEnumerable<SingleImageDto> images,
            CancellationToken ct = default)
        {
            var imageList = images?.ToList() ?? new List<SingleImageDto>();
            if (imageList.Count == 0)
                return Array.Empty<ImageResponse>();

            // Basit doğrulamalar (isteğe göre genişlet)
            foreach (var img in imageList)
            {
                if (string.IsNullOrWhiteSpace(img.Base64Data))
                    throw new ArgumentException("Base64Data is required.");
                if (string.IsNullOrWhiteSpace(img.FileName))
                    throw new ArgumentException("FileName is required.");
                if (string.IsNullOrWhiteSpace(img.ContentType))
                    throw new ArgumentException("ContentType is required.");
            }

            // Aynı anda gelen isteklerde limit aşılmasın: transaction benzeri bir koruma.
            // InMemory provider gerçek transaction desteklemese de
            // ardışık akışta limit kontrolünü tekrar sayımla sağlıyoruz.
            var existingCount = await _db.ProfileImages
                .Where(x => x.OwnerType == ownerType && x.OwnerId == ownerId)
                .CountAsync(ct);

            var availableSlots = MaxImagesPerOwner - existingCount;
            if (availableSlots <= 0)
                throw new InvalidOperationException($"Image limit ({MaxImagesPerOwner}) reached for this profile.");

            // Slotları aşmayalım
            var toInsert = imageList.Take(availableSlots).Select(img => new ProfileImage
            {
                OwnerType = ownerType,
                OwnerId = ownerId,
                FileName = SanitizeFileName(img.FileName),
                ContentType = img.ContentType,
                Base64Data = img.Base64Data,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            if (toInsert.Count == 0)
                throw new InvalidOperationException($"You can upload at most {availableSlots} more images.");

            await _db.ProfileImages.AddRangeAsync(toInsert, ct);
            await _db.SaveChangesAsync(ct);

            // Eğer gelen sayının bir kısmı slot nedeniyle eklenmediyse bilgi amaçlı exception yerine
            // kalanların eklenmediğini response header veya mesajla da belirtebilirsin.
            return toInsert
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new ImageResponse
                {
                    Id = x.Id,
                    FileName = x.FileName,
                    ContentType = x.ContentType,
                    Base64Data = x.Base64Data,
                    CreatedAt = x.CreatedAt
                }).ToList();
        }

        public async Task<IReadOnlyList<ImageResponse>> ListAsync(
            ImageOwnerType ownerType,
            int ownerId,
            CancellationToken ct = default)
        {
            var list = await _db.ProfileImages
                .Where(x => x.OwnerType == ownerType && x.OwnerId == ownerId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);

            return list.Select(x => new ImageResponse
            {
                Id = x.Id,
                FileName = x.FileName,
                ContentType = x.ContentType,
                Base64Data = x.Base64Data,
                CreatedAt = x.CreatedAt
            }).ToList();
        }

        public async Task<bool> DeleteAsync(
            ImageOwnerType ownerType,
            int ownerId,
            int imageId,
            CancellationToken ct = default)
        {
            var entity = await _db.ProfileImages
                .FirstOrDefaultAsync(x =>
                    x.Id == imageId &&
                    x.OwnerType == ownerType &&
                    x.OwnerId == ownerId, ct);

            if (entity == null)
                return false;

            _db.ProfileImages.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        private static string SanitizeFileName(string fileName)
        {
            // Basit normalizasyon: boşlukları tire yap, aşırı karakterleri at
            var sanitized = fileName.Trim();
            sanitized = string.Join("-", sanitized.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
            return string.IsNullOrWhiteSpace(sanitized) ? "image" : sanitized;
        }
    }
}
