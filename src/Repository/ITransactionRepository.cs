using Personal_Budget_Tracker_Api.DTO;
using System.Linq.Expressions;
using Personal_Budget_Tracker_Api.Model;
using System.Collections;

namespace Personal_Budget_Tracker_Api.Repository
{
    public interface ITransactionRepository
    {
        public Task<IEnumerable<Transaction>> GetAllAsync(Guid id);
        public Task<Transaction> GetByIdAsync(int id, Guid UserId);
        public void Add(Transaction transaction);
        public void  Update(Transaction transaction);
        public void Delete(Transaction transaction);
        public  Task<int> SaveAsync();
        public Task LoadCategory(Transaction transaction);
        
       





    }
}
