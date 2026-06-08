using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TemplateCreatePostEventArgs : AdminPostEventArgs
{
	protected TemplateCreatePostEventArgs()
	{
	}

	public TemplateCreatePostEventArgs(Guid[] createdItems)
		: base(createdItems)
	{
	}
}
