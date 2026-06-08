using System.Data;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal class ShadowSqlParameter
{
	internal string ParamName { get; set; }

	internal SqlDbType ParamType { get; set; }

	internal object ParamValue { get; set; }

	internal string ParamTypeName { get; set; }

	internal ShadowSqlParameter(string paramName, SqlDbType paramType, object paramValue, string paramTypeName)
	{
		ParamName = paramName;
		ParamType = paramType;
		ParamValue = paramValue;
		ParamTypeName = paramTypeName;
	}

	internal ShadowSqlParameter(string paramName, SqlDbType paramType, object paramValue)
		: this(paramName, paramType, paramValue, null)
	{
	}
}
