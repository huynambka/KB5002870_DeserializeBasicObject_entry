using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Query.Expressions;

internal static class UriFunctionsBinder
{
	private static Dictionary<string, MethodInfo> methodLiteralSignaturesToMethodInfo = new Dictionary<string, MethodInfo>();

	private static object locker = new object();

	public static void BindUriFunctionName(string functionName, MethodInfo methodInfo)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(functionName))
		{
			throw Error.ArgumentNull("functionName");
		}
		if (methodInfo == null)
		{
			throw Error.ArgumentNull("methodInfo");
		}
		string methodLiteralSignature = GetMethodLiteralSignature(functionName, methodInfo);
		lock (locker)
		{
			if (methodLiteralSignaturesToMethodInfo.ContainsKey(methodLiteralSignature))
			{
				throw new ODataException(string.Format(CultureInfo.InvariantCulture, SRResources.UriFunctionClrBinderAlreadyBound, new object[1] { methodLiteralSignature }));
			}
			methodLiteralSignaturesToMethodInfo.Add(methodLiteralSignature, methodInfo);
		}
	}

	public static bool UnbindUriFunctionName(string functionName, MethodInfo methodInfo)
	{
		if (string.IsNullOrEmpty(functionName))
		{
			throw Error.ArgumentNull("functionName");
		}
		if (methodInfo == null)
		{
			throw Error.ArgumentNull("methodInfo");
		}
		string methodLiteralSignature = GetMethodLiteralSignature(functionName, methodInfo);
		lock (locker)
		{
			return methodLiteralSignaturesToMethodInfo.Remove(methodLiteralSignature);
		}
	}

	public static bool TryGetMethodInfo(string functionName, IEnumerable<Type> methodArgumentsType, out MethodInfo methodInfo)
	{
		if (string.IsNullOrEmpty(functionName))
		{
			throw Error.ArgumentNull("functionName");
		}
		if (methodArgumentsType == null)
		{
			throw Error.ArgumentNull("methodArgumentsType");
		}
		string methodLiteralSignature = GetMethodLiteralSignature(functionName, methodArgumentsType);
		lock (locker)
		{
			return methodLiteralSignaturesToMethodInfo.TryGetValue(methodLiteralSignature, out methodInfo);
		}
	}

	private static string GetMethodLiteralSignature(string methodName, MethodInfo methodInfo)
	{
		IEnumerable<Type> enumerable = from parameter in methodInfo.GetParameters()
			select parameter.ParameterType;
		if (!methodInfo.IsStatic)
		{
			enumerable = new Type[1] { methodInfo.DeclaringType }.Concat(enumerable);
		}
		return GetMethodLiteralSignature(methodName, enumerable);
	}

	private static string GetMethodLiteralSignature(string methodName, IEnumerable<Type> methodArgumentsType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = string.Empty;
		stringBuilder.Append(methodName);
		stringBuilder.Append('(');
		foreach (Type item in methodArgumentsType)
		{
			stringBuilder.Append(value);
			value = ", ";
			stringBuilder.Append(item.FullName);
		}
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}
}
