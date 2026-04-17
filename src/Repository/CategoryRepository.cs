using Personal_Budget_Tracker_Api.Model;
using Personal_Budget_Tracker_Api.Entity;
using Personal_Budget_Tracker_Api.DTO;
using Microsoft.EntityFrameworkCore;
namespace Personal_Budget_Tracker_Api.Repository
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly DBContext context;

        public CategoryRepository(DBContext context) {
            this.context = context;
        }

        public void Add(Category category)
        {
            context.categories.Add(category);
        }

        public void Delete(Category category)
        {
            context.categories.Remove(category);
        }

        public async Task<IEnumerable<Category>> GetAllAsync(Guid id)
        {
            return await context.categories.Where(c => c.Transactions.All(t => t.UserId == id)).Include(c=> c.Transactions).ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await context.categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task LoadTransactions(Category category)
        {
            await context.Entry(category).Reference(c => c.Transactions).LoadAsync();
        }

        public async Task<int> SaveAsync()
        {
           return await context.SaveChangesAsync();
        }
        public void Update(Category category)
        {
            context.categories.Update(category);
        }
    }
}
