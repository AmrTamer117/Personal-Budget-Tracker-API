using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Model;
using Personal_Budget_Tracker_Api.Repository;
using Personal_Budget_Tracker_Api.Cache;
namespace Personal_Budget_Tracker_Api.Services

{
    public class TransactionService:ITransactionService
    {
        private readonly ITransactionRepository repository;
        private readonly ICacheService cache;

        public TransactionService(ITransactionRepository repository, ICacheService cache) {
            this.repository = repository;
            this.cache = cache;
        }
        public async Task<IEnumerable<TransactionsRequestDTO>> GetAllAsync(Guid UserId)
        {
            var data = await cache.GetByKeyAsync<IEnumerable<TransactionsRequestDTO>>($"transaction_{UserId}");
            if (data != null)
            {
                return data;

            }
            else
            {
                var transactions = await repository.GetAllAsync(UserId);
                if (transactions != null)
                {
                    
                    var result = transactions.Select(T =>
                    {
                        return new TransactionsRequestDTO()
                        {
                            Title = T.Title,
                            Amount = T.Amount,
                            CategoryId = T.CategoryId,
                            TransactionDate = T.TransactionDate,
                           



                        };
                    });
                    await cache.SetByKeyAsync($"transaction_{UserId}",result, DateTime.UtcNow.AddMinutes(10));
                    return result;
                }
                return null;


            }
        }
        public async Task<TransactionsRequestDTO> GetByIdAsync(int id,Guid UserId) { 
        
            Transaction transaction = await repository.GetByIdAsync(id,UserId);
            if (transaction != null)
            {
                
                return new TransactionsRequestDTO()
                {
                    Amount = transaction.Amount,
                    Title = transaction.Title,
                    TransactionDate = transaction.TransactionDate,
                    CategoryId = transaction.CategoryId,
                    
                };
            }
            return null;
        }
        public async Task<bool> DeleteByIdAsync(int id , Guid UserId) {
            Transaction transaction = await repository.GetByIdAsync(id,UserId);
            if (transaction != null) {
                repository.Delete(transaction);
                await repository.SaveAsync();
                await cache.Delete<IEnumerable<Transaction>>($"transaction_{transaction.UserId}");
                return true;
                
            
            }
            return false;
        
        }
        public async Task<bool> Edit(int id , TransactionsRequestDTO request, Guid UserId)
        {
            Transaction transaction = await repository.GetByIdAsync(id, UserId);
            if (transaction != null)
            {
                await repository.LoadCategory(transaction);
                transaction.Title = request.Title;
                transaction.Amount = request.Amount;
                transaction.TransactionDate = request.TransactionDate;
                transaction.CategoryId= request.CategoryId;
                repository.Update(transaction);
                await repository.SaveAsync();
                await cache.Delete<IEnumerable<Transaction>>($"transaction_{UserId}");
                return true;

            }
            return false;
        }

        public async Task<bool> Add(TransactionsRequestDTO request, Guid UserId)
        {
            if (request is not null) {

                Transaction transaction = new Transaction()
                {
                    Amount = request.Amount,
                    Title = request.Title,
                    TransactionDate = request.TransactionDate,
                    CategoryId = request.CategoryId,
                    UserId = UserId

                };

                repository.Add(transaction);
                await repository.SaveAsync();
                await cache.Delete<IEnumerable<Transaction>>($"transaction_{UserId}");
                return true;
            }
            return false;
        }
    }
}
