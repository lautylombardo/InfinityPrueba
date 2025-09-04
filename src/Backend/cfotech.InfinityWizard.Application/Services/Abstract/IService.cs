namespace cfotech.InfinityWizard.Application.Services.Abstract
{
    public interface IService<T> where T : class 
    {
        int PriorityLevel { get; set; }
        bool IsValid(T? model);

        void SetCurrentUser(string id, string email);

        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Guid id);
        Task<string?> CreateAsync(T model);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> UpdateAsync(T model);
    }
}
