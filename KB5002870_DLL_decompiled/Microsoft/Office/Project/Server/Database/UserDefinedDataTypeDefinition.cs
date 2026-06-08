using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class UserDefinedDataTypeDefinition : IUserDefinedDataTypeDefinition
{
	public string Name { get; private set; }

	public string FullText { get; private set; }

	public IDataType DataType { get; private set; }

	public INullableConstraint NullableConstraint { get; private set; }

	public IEnumerable<string> Dependencies { get; private set; }

	public UserDefinedDataTypeDefinition(string name, string fullText, IDataType dataType, INullableConstraint nullableConstraint, IEnumerable<string> dependencies)
	{
		Name = name;
		FullText = fullText;
		Dependencies = dependencies;
		DataType = dataType;
		NullableConstraint = nullableConstraint;
	}
}
