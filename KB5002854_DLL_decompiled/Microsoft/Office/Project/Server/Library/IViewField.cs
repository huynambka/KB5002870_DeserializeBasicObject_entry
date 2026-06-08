using System;

namespace Microsoft.Office.Project.Server.Library;

public interface IViewField
{
	Guid Uid { get; }

	string SQLName { get; }
}
