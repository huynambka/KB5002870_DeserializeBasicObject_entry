using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class RestrictionConverter
{
	internal static SqlString Convert(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return SqlString.Tab + queryObject.Restriction.GetSqlExpression();
	}

	internal static bool ContainsRestriction(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.Restriction != null;
	}
}
