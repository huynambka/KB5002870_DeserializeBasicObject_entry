using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoProperty
{
	private DataColumn propertyColumn;

	public string Name => propertyColumn.ExtendedProperties["MemberPropertyUnqualifiedName"] as string;

	public string Namespace => propertyColumn.Namespace;

	public Type Type => FormattersHelpers.GetColumnType(propertyColumn);

	internal OlapInfoProperty(DataColumn propertyColumn)
	{
		this.propertyColumn = propertyColumn;
	}
}
