using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TemplateSetPostEventArgs : AdminPostEventArgs
{
	protected TemplateSetPostEventArgs()
	{
	}

	public TemplateSetPostEventArgs(Guid[] updatedItems)
		: base(updatedItems)
	{
	}
}
