using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class GroupRestrictionConverter
{
	internal static SqlString Convert(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return SqlString.Tab + queryObject.GroupRestriction.GetSqlExpression();
	}

	internal static bool ContainsGroupRestriction(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.GroupRestriction != null;
	}
}
