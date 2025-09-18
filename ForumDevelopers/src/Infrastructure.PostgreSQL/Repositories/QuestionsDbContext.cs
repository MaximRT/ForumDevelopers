using Domain.Questions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.PostgreSQL.Repositories
{
    public class QuestionsDbContext : DbContext
    {
        public DbSet<Question> Questions { get; set; }
    }
}