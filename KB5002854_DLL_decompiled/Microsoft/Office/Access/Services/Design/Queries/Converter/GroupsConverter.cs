using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class GroupsConverter
{
	internal static SqlString Convert(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return GetGroups(queryObject).SeparateBy(",\r\n");
	}

	private static IEnumerable<SqlString> GetGroups(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		foreach (QueryObjectGroupBase group in queryObject.Groups)
		{
			if (group is QueryObjectGroupDirect directGroup)
			{
				yield return SqlString.Tab + SqlString.QualifiedIdentifier(directGroup.Source.DisplayName, directGroup.Name);
				continue;
			}
			if (group is QueryObjectGroupCalculated calculatedGroup)
			{
				yield return SqlString.Tab + calculatedGroup.Expression.GetSqlExpression();
				continue;
			}
			throw new InvalidOperationException("Group in a QueryObjectGroups can only be of type of QueryObjectGroupDirect or QueryObjectGroupCalculated.");
		}
	}

	internal static bool ContainsGroups(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.Groups.Count > 0;
	}
}
