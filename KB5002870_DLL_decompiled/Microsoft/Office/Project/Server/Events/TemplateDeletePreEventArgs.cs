using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TemplateDeletePreEventArgs : AdminDeletePreEventArgs
{
	protected TemplateDeletePreEventArgs()
	{
	}

	public TemplateDeletePreEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
