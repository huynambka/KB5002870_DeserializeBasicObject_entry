using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableUserDefinedDataTypeDefinition : IUserDefinedDataTypeDefinition
{
	private INullableConstraint _nullableConstraint;

	public string Name { get; set; }

	public string FullText { get; set; }

	public IDataType DataType { get; set; }

	public INullableConstraint NullableConstraint
	{
		get
		{
			return _nullableConstraint;
		}
		set
		{
			_nullableConstraint = value;
		}
	}

	public IEnumerable<string> Dependencies => new string[0];

	public ModifiableUserDefinedDataTypeDefinition(IUserDefinedDataTypeDefinition UserDefinedDataTypeDefinition)
	{
		Name = UserDefinedDataTypeDefinition.Name;
		FullText = UserDefinedDataTypeDefinition.FullText;
		DataType = UserDefinedDataTypeDefinition.DataType;
		_nullableConstraint = UserDefinedDataTypeDefinition.NullableConstraint;
	}

	public ModifiableUserDefinedDataTypeDefinition(string name, string fullText, IDataType dataType, INullableConstraint nullableConstraint)
	{
		Name = name;
		FullText = fullText;
		DataType = dataType;
		_nullableConstraint = nullableConstraint;
	}
}
