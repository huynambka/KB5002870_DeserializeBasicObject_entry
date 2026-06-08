using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TemplateSetPreEventArgs : PreEventArgs
{
	private SecurityTemplatesDataSet _ds;

	public SecurityTemplatesDataSet TemplateInfo => _ds;

	protected TemplateSetPreEventArgs()
	{
	}

	public TemplateSetPreEventArgs(SecurityTemplatesDataSet items)
	{
		_ds = items;
	}
}
