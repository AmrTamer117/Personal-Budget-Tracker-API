namespace Personal_Budget_Tracker_Api.Cache
{
    public interface ICacheService
    {
        public Task<T> GetByKeyAsync<T>(string key);
        public Task<bool> SetByKeyAsync<T>(string key, T value,DateTime Expiration);
        public Task<bool> Delete<T>(string key);


    }
}
