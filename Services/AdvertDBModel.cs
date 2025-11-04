using Amazon.DynamoDBv2.DataModel;
using WebAdvert.Api.Models;

namespace WebAdvert.Api.Services
{
    [DynamoDBTable("Adverts")]
    public class AdvertDBModel
    {
        [DynamoDBHashKey]
        public string? Id { get; set; }
        [DynamoDBProperty]
        [Required]
        public string? Title { get; set; }
        [DynamoDBProperty]
        [Required]
        public string? Description { get; set; }
        [DynamoDBProperty]
        [Required]
        public double Price { get; set; }
        [DynamoDBProperty]
        public DateTime CreationDateTime { get; set; }
        [DynamoDBProperty]
        public AdvertStatus Status { get; set; }
        [DynamoDBProperty]
        [Required]
        public string FilePath { get; set; }
        [DynamoDBProperty]
        [Required]
        public string UserName { get; set; }
    }
}
