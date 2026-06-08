using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class ProjectServerDownException : Exception
{
	public ProjectServerDownException(string message)
		: base(message)
	{
	}
}
