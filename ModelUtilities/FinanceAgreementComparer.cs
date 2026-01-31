using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Informatics.FinancingDepartmentClient.Models;

namespace Informatics.FinancingDepartmentClient.ModelUtilities;

//Custom class for comparing two finance agreements:
class FinanceAgreementComparer : IEqualityComparer<FinanceAgreement>
{
    public bool Equals(FinanceAgreement? x, FinanceAgreement? y)
    {
        //Return if all properties are equal:
        if (x is null || y is null)
        {
            return false;
        }
        else
        {
            return (x.Id == y.Id &&
                    x.FinancingNumber.Equals(y.FinancingNumber) &&
                    x.InterestRate == y.InterestRate &&
                    DateTime.Equals(x.LastPaymentDate, y.LastPaymentDate) &&
                    x.MonthlyPaymentAmount == y.MonthlyPaymentAmount &&
                    x.Cars.Count == y.Cars.Count);
        }
    }

    public int GetHashCode(FinanceAgreement x)
    {
        return x.Id.GetHashCode();
    }
}
