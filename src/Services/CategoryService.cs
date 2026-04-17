using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Repository;
using Personal_Budget_Tracker_Api.Cache;
using Personal_Budget_Tracker_Api.Model;
namespace Personal_Budget_Tracker_Api.Services
{
    public class CategoryService:ICategoryService

    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICacheService cache;

        public CategoryService(ICategoryRepository categoryRepository,ICacheService cache)
        {
            this.categoryRepository = categoryRepository;
            this.cache = cache;
        }

        public async Task<bool> Add(CategoryRequestDTO request,Guid userid)
        {
            if (request != null)
            {
                var new_catecory = new Category()
                {
                    Name = request.Name,
                    BudgetLimit = request.BudgetLimit,
                    

                };
                categoryRepository.Add(new_catecory);
                await categoryRepository.SaveAsync();
                await cache.Delete<IEnumerable<Category>>($"Category_{userid}");
                return true;

            }
            return false;
        }

        public async Task<bool> DeleteByIdAsync(int id, Guid userid)
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if(category != null)
            {
                categoryRepository.Delete(category);
                await categoryRepository.SaveAsync();
                await cache.Delete<IEnumerable<Category>>($"Category_{userid}");
                return true;
            }
            return false;
        }

        public async Task<bool> Edit(int id, CategoryRequestDTO request, Guid userid)
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if(category != null)
            {
                category.Name = request.Name;
                category.BudgetLimit = request.BudgetLimit;
                categoryRepository.Update(category);
                await categoryRepository.SaveAsync();
                await cache.Delete<IEnumerable<Category>>($"Category_{userid}");
                return true;

            }
            return false;
        }

        public async Task<IEnumerable<CategoryRequestDTO>> GetAllAsync(Guid UserId)
        {
            var data = await cache.GetByKeyAsync<IEnumerable<CategoryRequestDTO>>($"Category_{UserId}");
            if (data != null)
            {
                return data;

            }
            else
            {
                var categories = await categoryRepository.GetAllAsync(UserId);
                if (categories !=null)
                {
                    var result = categories.Select(c => new CategoryRequestDTO()
                    {
                        Name = c.Name,
                        BudgetLimit = c.BudgetLimit,
                    });
                    await cache.SetByKeyAsync<IEnumerable<CategoryRequestDTO>>($"Category_{UserId}", result, DateTime.UtcNow.AddDays(1));
                    return result;
                }
            }
            return null;
        }

        public async Task<CategoryRequestDTO> GetByIdAsync(int id, Guid userid)
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if (category != null)
            {
                return new CategoryRequestDTO()
                {
                    Name = category.Name,
                    BudgetLimit = category.BudgetLimit
                };
            }
            return null;
        }

        
    }
}
