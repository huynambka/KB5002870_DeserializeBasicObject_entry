using System;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class TableReferenceAndTypeResolver : IExpressionReferenceAndTypeResolver, IExpressionResolver
{
	private Table m_contextTable;

	internal TableReferenceAndTypeResolver(Table table)
	{
		m_contextTable = table;
	}

	public void ResolveReference(string referenceName, bool isUpdateFunctionArgument, out string variableName, out TypeInformation typeInfo, out bool isParameter)
	{
		string alias;
		string nameWithAlias = StringUtilities.GetNameWithAlias(referenceName, allowFiveParts: false, out alias);
		if (!string.IsNullOrEmpty(alias) && !alias.Equals(m_contextTable.Name, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(2361548u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TableReferenceAndTypeResolver.ResolveReference: Source '{0}' is undefined in the context table.", alias);
			throw new TableException(AccessServerMessageId.TableException_InvalidObjectInExpression, alias);
		}
		variableName = referenceName;
		isParameter = false;
		if (m_contextTable.Columns.TryGetValue(nameWithAlias, out var value))
		{
			typeInfo = new TypeInformation(value);
			return;
		}
		ULS.SendTraceTag(2361549u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TableReferenceAndTypeResolver.ResolveReference: Object '{0}' is undefined in the context table.", referenceName);
		throw new TableException(AccessServerMessageId.TableException_InvalidFieldInExpression, referenceName);
	}
}
