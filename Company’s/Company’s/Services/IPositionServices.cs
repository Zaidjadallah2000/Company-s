using Company_s.data;

namespace Company_s.Services
{
    public interface IPositionServices
    {
        string Add(Position position);
        IReadOnlyList<Position> GetAll();
    }
}