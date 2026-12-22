using System.Net.WebSockets;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayHolmProject.Dtos.ReviewDtos;
using MYAcademy_StayHolmProject.Entities;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;
        
        public ReviewService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            _reviewCollection = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName).GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _mapper = mapper;
        }

        public Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var review = _mapper.Map<Review>(createReviewDto);
            return _reviewCollection.InsertOneAsync(review);
        }

        public Task DeleteReviewAsync(string id)
        {
            return _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var reviews = _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<Task<List<ResultReviewDto>>>(reviews);

        }

        public Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<Task<GetByIdReviewDto>>(value);
        }

        public Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            return _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == value.ReviewId, value);
        }
    }
}
