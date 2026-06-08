using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class OutputsConverter
{
	internal static SqlString Convert(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context)
	{
		return GetOutputs(queryObject, context).SeparateBy(",\r\n");
	}

	private static IEnumerable<SqlString> GetOutputs(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context)
	{
		foreach (QueryObjectOutputBase output in queryObject.Outputs)
		{
			if (output is QueryObjectOutputDirect directOutput)
			{
				if (string.IsNullOrEmpty(directOutput.Alias))
				{
					yield return SqlString.Tab + SqlString.QualifiedIdentifier(directOutput.Source.DisplayName, directOutput.Name);
				}
				else
				{
					yield return SqlString.Tab + SqlScript.AsClause(SqlString.QualifiedIdentifier(directOutput.Source.DisplayName, directOutput.Name), SqlString.Identifier(directOutput.DisplayName));
				}
			}
			else if (output is QueryObjectOutputCalculated calculatedOutput)
			{
				SqlString expression = calculatedOutput.Expression.GetSqlExpression();
				expression = context.WrapProjectionExpression(expression);
				yield return SqlString.Tab + SqlScript.AsClause(expression, SqlString.Identifier(calculatedOutput.DisplayName));
			}
		}
	}

	internal static bool ContainsOutputs(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.Outputs.Count > 0;
	}
}
