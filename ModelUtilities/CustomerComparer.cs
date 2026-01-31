using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Informatics.FinancingDepartmentClient.Models;

namespace Informatics.FinancingDepartmentClient.ModelUtilities;

//Custom class for comparing two customers:
public class CustomerComparer : IEqualityComparer<Customer>
{
    public bool Equals(Customer? x, Customer? y)
    {
        //Return if all properties are equal:
        if (x is null || y is null)
        {
            return false;
        }            
        else
        {
            return (x.Id == y.Id &&
                    x.Name.Equals(y.Name) &&
                    x.Number.Equals(y.Number) &&
                    x.Age == y.Age &&
                    x.Debt == y.Debt &&
                    string.Equals(x.PhoneNumber, y.PhoneNumber, StringComparison.Ordinal) &&
                    x.Salary == y.Salary &&
                    x.FinanceAgreements.Count == y.FinanceAgreements.Count);
        }   
    }

    public int GetHashCode(Customer x)
    {
        return x.Id.GetHashCode();
    }
}
