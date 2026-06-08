using System.Reflection;
using System.Web.OData.Query.Expressions;
using Microsoft.OData.UriParser;

namespace System.Web.OData;

public static class ODataUriFunctions
{
	public static void AddCustomUriFunction(string functionName, FunctionSignatureWithReturnType functionSignature, MethodInfo methodInfo)
	{
		try
		{
			CustomUriFunctions.AddCustomUriFunction(functionName, functionSignature);
			UriFunctionsBinder.BindUriFunctionName(functionName, methodInfo);
		}
		catch
		{
			RemoveCustomUriFunction(functionName, functionSignature, methodInfo);
			throw;
		}
	}

	public static bool RemoveCustomUriFunction(string functionName, FunctionSignatureWithReturnType functionSignature, MethodInfo methodInfo)
	{
		if (CustomUriFunctions.RemoveCustomUriFunction(functionName, functionSignature))
		{
			return UriFunctionsBinder.UnbindUriFunctionName(functionName, methodInfo);
		}
		return false;
	}
}
