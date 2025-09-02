using Company_s.data;

namespace Company_s.Services
{
    public interface IShiftServices
    {
        string Assign(Shift shift);
        IReadOnlyList<Shift> GetAll();
    }
}