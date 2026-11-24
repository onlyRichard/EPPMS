using EPPMS.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Services
{
    public class SampleService : ISampleService
    {
        public int CalculateAverage(int a, int b)
        {
            throw new NotImplementedException();
        }

        public int CalculateSum(int a, int b)
        {
            int sum = a + b;
            //Console.WriteLine($"The sum of {a} and {b} is: {sum}");
            return sum;
        }   

    }
}
