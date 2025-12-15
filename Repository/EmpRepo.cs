using Microsoft.EntityFrameworkCore;
using WebApplication2mvc.Data;
using WebApplication2mvc.Models;
using WebApplication2mvc.Repository.Base;

namespace WebApplication2mvc.Repository
{
    public class EmpRepo : MainRepository<Employee>, IEmpRepo
    {
        public EmpRepo(AppdbContext context) : base(context)
        {
            _context = context;
        }

        private readonly AppdbContext _context;

        public decimal getSalary(Employee employee)
        {
            throw new NotImplementedException();
        }

        public void setPayRool(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
