using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class UserDataType : ParameterizedDataType, IUserDataType, IParameterizedDataType, IDataType
{
	public UserDataType(string name, IEnumerable<string> parameters)
		: base(name, parameters)
	{
	}
}
