using Microsoft.EntityFrameworkCore;
using Personal_Budget_Tracker_Api.Entity;
using Personal_Budget_Tracker_Api.Model;


namespace Personal_Budget_Tracker_Api.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly DBContext context;

        public TransactionRepository(DBContext _context)
        {
            context = _context;
        }

        public void Add(Transaction transaction)
        {
            
            context.transactions.Add(transaction);

        }

        public void Delete(Transaction transaction)
        {
           
            context.transactions.Remove(transaction);
        }

        public void  Update (Transaction transaction)
        {
            context.transactions.Update(transaction);

        }

     

        public async Task<IEnumerable<Transaction>> GetAllAsync(Guid id)
        {
            return await context.transactions.Where(t => t.UserId==id).Include(T => T.Category).ToListAsync();
        }

        public async Task<Transaction> GetByIdAsync(int id,Guid UserId)
        {
            
            return await context.transactions.FirstOrDefaultAsync(T => T.Id==id && T.UserId == UserId);
            
        }

        public async Task<int> SaveAsync() {
            return await context.SaveChangesAsync();
        }
        public async Task LoadCategory(Transaction transaction)
        {
            await context.Entry(transaction).Reference(T => T.Category).LoadAsync();
            
        }
        

       
    }
}
