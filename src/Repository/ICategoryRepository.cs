using Personal_Budget_Tracker_Api.Model;
namespace Personal_Budget_Tracker_Api.Repository
{
    public interface ICategoryRepository
    {
        public Task<IEnumerable<Category>> GetAllAsync(Guid id);
        public Task<Category> GetByIdAsync(int id);
        public void Add(Category category);
        public void Update(Category category);
        public void Delete(Category category);
        public Task<int> SaveAsync();
        public Task LoadTransactions(Category category);
    }
}
