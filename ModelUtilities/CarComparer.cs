using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Informatics.FinancingDepartmentClient.Models;

namespace Informatics.FinancingDepartmentClient.ModelUtilities;

//Custom class for comparing two cars:
public class CarComparer : IEqualityComparer<Car>
{
    public bool Equals(Car? x, Car? y)
    {
        //Return if all properties are equal:
        if (x is null || y is null)
        {
            return false;
        }
        else
        {
            return (x.Id == y.Id &&
                    x.RegistrationNumber == y.RegistrationNumber &&
                    String.Equals(x.Make, y.Make, StringComparison.Ordinal) &&
                    String.Equals(x.Model, y.Model, StringComparison.Ordinal) &&
                    x.Price == y.Price &&
                    x.FinanceAgreement == y.FinanceAgreement);
        }
    }

    public int GetHashCode(Car x)
    {
        return x.Id.GetHashCode();
    }
}
