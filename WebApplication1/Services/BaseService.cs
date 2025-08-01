namespace WebApplication1.Services
{
    public class BaseService<T>
    {
        public virtual List<T> GetAllItems()
        {
            return new List<T>(); 
        }
    }
}
