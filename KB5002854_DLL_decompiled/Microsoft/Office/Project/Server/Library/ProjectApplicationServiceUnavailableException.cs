using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class ProjectApplicationServiceUnavailableException : ProjectServerDownException
{
	public ProjectApplicationServiceUnavailableException(string message)
		: base(message)
	{
	}
}
