using System.Collections.Generic;
using System.Text;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class UriFunctionsHelper
{
	public static string BuildFunctionSignatureListDescription(string name, IEnumerable<FunctionSignatureWithReturnType> signatures)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = "";
		foreach (FunctionSignatureWithReturnType signature in signatures)
		{
			stringBuilder.Append(value);
			value = "; ";
			string value2 = "";
			stringBuilder.Append(name);
			stringBuilder.Append('(');
			IEdmTypeReference[] argumentTypes = signature.ArgumentTypes;
			foreach (IEdmTypeReference val in argumentTypes)
			{
				stringBuilder.Append(value2);
				value2 = ", ";
				if (val.IsODataPrimitiveTypeKind() && val.IsNullable)
				{
					stringBuilder.Append(ExtensionMethods.FullName(val));
					stringBuilder.Append(" Nullable=true");
				}
				else
				{
					stringBuilder.Append(ExtensionMethods.FullName(val));
				}
			}
			stringBuilder.Append(')');
		}
		return stringBuilder.ToString();
	}
}
