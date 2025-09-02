using Company_s.data;

namespace Company_s.Services
{
    public interface IDepartmentServices
    {
        string Add(Department department);
        IReadOnlyList<Department> GetAll();
    }
}