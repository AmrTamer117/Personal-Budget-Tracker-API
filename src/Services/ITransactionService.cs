using Personal_Budget_Tracker_Api.DTO;

namespace Personal_Budget_Tracker_Api.Services
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionsRequestDTO>> GetAllAsync(Guid id);

        Task<TransactionsRequestDTO> GetByIdAsync(int id, Guid UserId);

        Task<bool> DeleteByIdAsync(int id, Guid UserId);

        Task<bool> Edit(int id, TransactionsRequestDTO request, Guid UserId);
        Task<bool>Add(TransactionsRequestDTO request, Guid UserId);
    }
}
