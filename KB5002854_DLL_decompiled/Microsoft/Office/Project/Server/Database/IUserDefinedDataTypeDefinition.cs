using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IUserDefinedDataTypeDefinition
{
	string Name { get; }

	string FullText { get; }

	IDataType DataType { get; }

	INullableConstraint NullableConstraint { get; }

	IEnumerable<string> Dependencies { get; }
}
