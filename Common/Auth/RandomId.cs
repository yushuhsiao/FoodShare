/* web 小工具，隨機配置 id */
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class ServiceExtensions
    {
        public static IMvcBuilder AddRandomId(this IMvcBuilder mvc)
        {
            mvc.Services.TryAddTransient<System.RandomId>();
            return mvc;
        }
    }
}

namespace System
{
    public class RandomId
    {
        private Dictionary<object, string> _values;

        public RandomId()
        {
        }

        public string this[object key, int length = 20]
        {
            get
            {
                if (this._values == null)
                    this._values = new Dictionary<object, string>();
                object _key = key ?? _values;
                lock (_values)
                {
                    if (_values.TryGetValue(key, out string result))
                        return result;
                    if (length < 5)
                        length = 5;
                    for (int i = 0; i < 100; i++)
                    {
                        result = $"{RandomValue.GetRandomString(1, RandomValue.LowerLetter)}{RandomValue.GetRandomString(length - 1)}";
                        if (!_values.ContainsValue(result))
                            return _values[_key] = result;
                    }
                    return _key.ToString();
                }
            }
        }
    }
}
