using WebApplication2mvc.Models;

namespace WebApplication2mvc.Repository.Base
{
    public interface IEmpRepo : IRepository<Employee>
    {
        void setPayRool(Employee employee);
        decimal getSalary(Employee employee);

    }
}
