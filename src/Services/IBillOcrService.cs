using Personal_Budget_Tracker_Api.Model;

namespace Personal_Budget_Tracker_Api.Services
{
    public interface IBillOcrService
    {
        public Task<Bill> ProcessBillImageAsync(Stream imageStream, string fileName);
    }
}
