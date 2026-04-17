using Personal_Budget_Tracker_Api.DTO;

namespace Personal_Budget_Tracker_Api.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryRequestDTO>> GetAllAsync(Guid UserId);
        Task<CategoryRequestDTO> GetByIdAsync(int id, Guid userid);

        Task<bool> DeleteByIdAsync(int id, Guid userid);

        Task<bool> Edit(int id, CategoryRequestDTO request, Guid userid);
        Task<bool> Add(CategoryRequestDTO request, Guid userid);
        

    }
}
