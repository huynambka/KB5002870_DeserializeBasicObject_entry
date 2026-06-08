using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusUpdatePreEventArgs : PreEventArgs
{
	private string _changexml;

	public string ChangeXml => _changexml;

	protected StatusUpdatePreEventArgs()
	{
	}

	public StatusUpdatePreEventArgs(string changexml)
	{
		_changexml = changexml;
	}
}
