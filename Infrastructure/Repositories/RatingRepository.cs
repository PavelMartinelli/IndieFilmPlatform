using Domain.Entitie;
using Domain.Interface;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class RatingRepository : Repository<Rating>, IRatingRepository
{
    public RatingRepository(AppDbContext context) : base(context)
    { }
}