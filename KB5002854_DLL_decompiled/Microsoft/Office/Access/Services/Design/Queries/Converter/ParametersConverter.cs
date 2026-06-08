using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class ParametersConverter
{
	internal static bool ContainsParameters(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.Parameters.Count > 0;
	}

	internal static SqlString Convert(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return GetParameters(queryObject).SeparateBy(",\r\n");
	}

	private static IEnumerable<SqlString> GetParameters(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		foreach (QueryObjectParameter parameter in queryObject.Parameters)
		{
			string name = parameter.Name;
			SqlString type = SqlString.ValueAsConstant(parameter.TypeInfo);
			yield return SqlString.Format("\t@{0} {1}", SqlString.SafeVariableName(name), type);
		}
	}
}
