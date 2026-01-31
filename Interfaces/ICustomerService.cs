using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Informatics.FinancingDepartmentClient.Models;

namespace Informatics.FinancingDepartmentClient.Interfaces;
public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);
}
