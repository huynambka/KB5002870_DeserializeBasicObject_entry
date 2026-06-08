using System;

namespace Microsoft.Office.Project.Server.Library;

[PSObsolete]
[Serializable]
public class ProjectFarmQuiescingException : ProjectServerDownException
{
	public ProjectFarmQuiescingException(string message)
		: base(message)
	{
	}
}
