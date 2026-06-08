using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.Expressions;

internal interface IExpressionReferenceAndTypeResolver : IExpressionResolver
{
	void ResolveReference(string referenceName, bool isUpdateFunctionArgument, out string variableName, out TypeInformation type, out bool isParameter);
}
