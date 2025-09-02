using Company_s.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_s.Services
{
    public class PositionServices : IPositionServices
    {
        public PositionServices(Context _context)
        {
            context = _context;
        }
        private readonly Context context;

        public string Add(Position position)
        {
            if (position.Title == null) throw new ArgumentException("Position title cannot be empty");
            if(position.MonthlySalary<0)    throw new ArgumentException("Monthly salary cannot be negative");
            if (context.Positions.Any(p => p.Id == position.Id || p.Title == position.Title)) throw new InvalidOperationException("Position already exists");
            context.Positions.Add(position);
            return "success";
        }
        public IReadOnlyList<Position> GetAll()
        {
            IReadOnlyList<Position> postions = context.Positions;
            return postions;
        }
    }
}
