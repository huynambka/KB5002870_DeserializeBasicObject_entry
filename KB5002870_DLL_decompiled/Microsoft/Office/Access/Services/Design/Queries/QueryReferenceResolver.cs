using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries;

internal class QueryReferenceResolver : IExpressionReferenceResolver, IExpressionResolver
{
	private QueryObjectParameters m_parameters;

	public QueryReferenceResolver(QueryObjectParameters parameters)
	{
		m_parameters = parameters;
	}

	public void ResolveReference(string referenceName, bool isUpdateFunctionArgument, out string variableName, out bool isParameter)
	{
		QueryObjectParameter queryObjectParameter = m_parameters.Find(referenceName);
		variableName = referenceName;
		isParameter = queryObjectParameter != null;
	}
}
