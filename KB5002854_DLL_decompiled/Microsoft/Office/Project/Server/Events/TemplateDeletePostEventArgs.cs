using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TemplateDeletePostEventArgs : AdminDeletePostEventArgs
{
	protected TemplateDeletePostEventArgs()
	{
	}

	public TemplateDeletePostEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
