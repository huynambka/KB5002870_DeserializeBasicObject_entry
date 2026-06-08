using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class SqlDataType : ParameterizedDataType, ISqlDataType, IParameterizedDataType, IDataType
{
	public string SqlDataTypeOption { get; private set; }

	public SqlDataType(string name, IEnumerable<string> parameters, string sqlDataTypeOption)
		: base(name, parameters)
	{
		SqlDataTypeOption = sqlDataTypeOption;
	}
}
