using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal interface IQueryConverterContext
{
	bool UseRemoteJoinHint { get; }

	Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject GetNestedSource(string source);

	IEnumerable<string> QualifySource(string schema, string source);

	bool ForceAlias(string source);

	SqlString WrapProjectionExpression(SqlString expression);

	int GetExternalReferenceCount(string source);
}
