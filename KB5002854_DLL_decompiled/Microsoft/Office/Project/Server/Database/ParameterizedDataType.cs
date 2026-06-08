using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ParameterizedDataType : DataType, IParameterizedDataType, IDataType
{
	public IEnumerable<string> Parameters { get; private set; }

	public ParameterizedDataType(string name, IEnumerable<string> parameters)
		: base(name)
	{
		Parameters = parameters;
	}
}
