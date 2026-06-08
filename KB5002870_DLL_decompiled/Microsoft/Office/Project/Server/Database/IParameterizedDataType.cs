using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IParameterizedDataType : IDataType
{
	IEnumerable<string> Parameters { get; }
}
