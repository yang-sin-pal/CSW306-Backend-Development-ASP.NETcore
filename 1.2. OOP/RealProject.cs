using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2.OOP
{
   public interface IRepository<T> where T : class
    {
        Task<TemplateApi<T>> GetAllAsync(int pageNumber, int pageSize);
        Task<TemplateApi<T>> GetById(Guid id);
        Task<TemplateApi<T>> GetAllAvailable(int pageNumber, int pageSize);
        Task<TemplateApi<T>> Update(T model, Guid idUserCurrent, string fullName);
        Task<TemplateApi<T>> Insert(T model, Guid idUserCurrent, string fullName);
        Task<TemplateApi<T>> RemoveByList(List<Guid> ids, Guid idUserCurrent, string fullname);
        Task<TemplateApir<T>> HideByList(List<Guid> ids, bool isLock, Guid idUserCurrent, string fullName);
    }

    public interface IEmployeeRepository : IRepositoty<EmployeeDto>
    {
        #region===[ CRUD TABLE Employee ]==============================================================================
        Task<TemplateApi<EmployeeAndBenefits>> GetEmployeeAndBenefits(Guid idEmployee);
        Task<Template<EmployeeAndAllowance>> GetEmployeeAndAllowance(Guid idEmployee);
        Task<TemplateApi<EmployeeDto>> GetEmployeeResigned(int pageNumber, int pageSize);
        Task<TemplateApi<EmployeeDto>> FilterEmployee(FilterEmployeeModel model, int pageNumber, int pageSize);

        Task<TemplateApi<EmployeeDto>> UpdateEmployeeType(Guid idEmployee, Guid typeOfEmployee, Guid idUserCurrent, string fullName);
        #endregion
    }
}
