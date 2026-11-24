using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ISampleService
    {
        int CalculateSum(int a, int b); 
        int CalculateAverage(int a, int b);
    }
}
