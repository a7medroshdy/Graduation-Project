using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class RecommendationRepo : Repository<Recommendation>, IRecommendationRepo
    {
        public RecommendationRepo(ApplicationDBContext context) : base(context) {}
    }
}
