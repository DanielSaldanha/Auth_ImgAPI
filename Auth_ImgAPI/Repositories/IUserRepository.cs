namespace Auth_ImgAPI.Repositories
{
    public interface IUserRepository<T> where T : class
    {
        Task register(T entity);
        Task<T> getMe(int id);
    }
}
