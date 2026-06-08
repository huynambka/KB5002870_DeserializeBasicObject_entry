using System.ComponentModel;
using System.Reflection;

namespace System.Web.Http.Internal;

internal static class ParameterInfoExtensions
{
	public static bool TryGetDefaultValue(this ParameterInfo parameterInfo, out object value)
	{
		if (parameterInfo == null)
		{
			throw Error.ArgumentNull("parameterInfo");
		}
		object defaultValue = parameterInfo.DefaultValue;
		if (defaultValue != DBNull.Value)
		{
			value = defaultValue;
			return true;
		}
		DefaultValueAttribute[] array = (DefaultValueAttribute[])parameterInfo.GetCustomAttributes(typeof(DefaultValueAttribute), inherit: false);
		if (array == null || array.Length == 0)
		{
			value = null;
			return false;
		}
		value = array[0].Value;
		return true;
	}
}
