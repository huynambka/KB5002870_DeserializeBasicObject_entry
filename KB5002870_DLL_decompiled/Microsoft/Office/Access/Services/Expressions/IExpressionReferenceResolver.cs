namespace Microsoft.Office.Access.Services.Expressions;

internal interface IExpressionReferenceResolver : IExpressionResolver
{
	void ResolveReference(string referenceName, bool isUpdateFunctionArgument, out string variableName, out bool isParameter);
}
