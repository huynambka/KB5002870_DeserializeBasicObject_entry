using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IColumnDefinition
{
	string ColumnIdentifier { get; }

	IEnumerable<IConstraint> Constraints { get; }

	IDataType DataType { get; }

	bool IsIdentity { get; }

	bool IsComputed { get; }
}
