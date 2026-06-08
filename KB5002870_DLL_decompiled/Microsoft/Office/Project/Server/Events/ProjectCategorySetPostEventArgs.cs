using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectCategorySetPostEventArgs : AdminPostEventArgs
{
	protected ProjectCategorySetPostEventArgs()
	{
	}

	public ProjectCategorySetPostEventArgs(Guid[] createdCatUids)
		: base(createdCatUids)
	{
	}
}
