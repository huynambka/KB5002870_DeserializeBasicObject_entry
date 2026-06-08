using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CategorySetPostEventArgs : AdminPostEventArgs
{
	protected CategorySetPostEventArgs()
	{
	}

	public CategorySetPostEventArgs(Guid[] createdCats)
		: base(createdCats)
	{
	}
}
