using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ColumnDefinition : IColumnDefinition
{
	public string ColumnIdentifier { get; private set; }

	public IEnumerable<IConstraint> Constraints { get; private set; }

	public IDataType DataType { get; private set; }

	public bool IsIdentity { get; private set; }

	public bool IsComputed { get; private set; }

	public ColumnDefinition(string columnIdentifier, IEnumerable<IConstraint> constraints, IDataType dataType, bool isIdentity = false, bool isComputed = false)
	{
		ColumnIdentifier = columnIdentifier;
		Constraints = constraints;
		DataType = dataType;
		IsIdentity = isIdentity;
		IsComputed = isComputed;
	}
}
