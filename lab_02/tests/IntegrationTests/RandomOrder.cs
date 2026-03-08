using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegrationTests
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class RandomOrderAttribute : PropertyAttribute
    {
        public int Order { get; private set; }

        public RandomOrderAttribute()
        {
            Order = new Random().Next();
        }
    }
}
