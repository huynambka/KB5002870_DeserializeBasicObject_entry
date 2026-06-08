using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CategoryCreatePostEventArgs : AdminPostEventArgs
{
	protected CategoryCreatePostEventArgs()
	{
	}

	public CategoryCreatePostEventArgs(Guid[] createdCats)
		: base(createdCats)
	{
	}
}
