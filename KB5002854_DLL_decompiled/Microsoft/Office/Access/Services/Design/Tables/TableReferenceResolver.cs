using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class TableReferenceResolver : IExpressionReferenceResolver, IExpressionResolver
{
	public void ResolveReference(string referenceName, bool isUpdateFunctionArgument, out string variableName, out bool isParameter)
	{
		ULS.SendTraceTag(2361550u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TableReferenceResolver.ResolveReference: Resolving source '{0}'.", referenceName);
		variableName = referenceName;
		isParameter = false;
	}
}
