using System.Reflection;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Responses;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TR.Connectors.Api.Helpers
{
    public static class UserPropertyHelper
    {
        public static UserPropertyData Get(IList<UserProperty> list)
        {
            var result = new UserPropertyData();

            var props = new List<PropertyInfo>(typeof(UserPropertyData).GetProperties());

            foreach (PropertyInfo prop in props)
            {
                var item = list.FirstOrDefault(x => x.Name == prop.Name);
                if (item != null)
                {
                    var value = item.Value;
                    if (prop.PropertyType == typeof(bool))
                    {
                        prop.SetValue(result, ParseHelper.StringToBool(value));
                    }
                    else
                    {
                        prop.SetValue(result, value);
                    }
                }
            }

            return result;
        }

        public static UserPropertyData Merge(UserPropertyData current, IDictionary<string, string> values)
        {
            var result = new UserPropertyData();

            var props = new List<PropertyInfo>(typeof(UserPropertyData).GetProperties());

            foreach (var item in values)
            {
                foreach (PropertyInfo prop in props)
                {

                    if (item.Key == prop.Name)
                    {
                        object propValue = prop.GetValue(current, null);
                        var val = propValue.ToString();
                        if (item.Value != val)
                        {
                            // result
                        }
                    }
                }
            }

            return result;
        }

        public static IList<UserProperty> GetProperties(string userLogin, UserPropertyData data)
        {
            var result = new List<UserProperty>();

            var props = new List<PropertyInfo>(typeof(UserPropertyData).GetProperties());

            foreach (PropertyInfo prop in props)
            {
                object propValue = prop.GetValue(data, null);
                result.Add(new UserProperty(prop.Name, propValue.ToString(), userLogin));
            }

            return result;
        }

        public static IDictionary<string, string> GetDict(UserPropertyData data)
        {
            var result = new Dictionary<string, string>();

            var props = new List<PropertyInfo>(typeof(UserPropertyData).GetProperties());

            foreach (PropertyInfo prop in props)
            {
                object propValue = prop.GetValue(data, null);
                result.Add(prop.Name, propValue.ToString());
            }

            return result;
        }
    }
}