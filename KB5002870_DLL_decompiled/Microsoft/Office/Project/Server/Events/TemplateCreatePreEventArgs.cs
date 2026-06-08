using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TemplateCreatePreEventArgs : PreEventArgs
{
	private SecurityTemplatesDataSet _ds;

	public SecurityTemplatesDataSet TemplateInfo => _ds;

	protected TemplateCreatePreEventArgs()
	{
	}

	public TemplateCreatePreEventArgs(SecurityTemplatesDataSet items)
	{
		_ds = items;
	}
}
