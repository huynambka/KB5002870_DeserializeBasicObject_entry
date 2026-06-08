using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectCategoryCreatePostEventArgs : AdminPostEventArgs
{
	protected ProjectCategoryCreatePostEventArgs()
	{
	}

	public ProjectCategoryCreatePostEventArgs(Guid[] createdCatUids)
		: base(createdCatUids)
	{
	}
}
