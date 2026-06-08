using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusUpdatePostEventArgs : PostEventArgs
{
	private string _changexml;

	public string ChangeXml => _changexml;

	protected StatusUpdatePostEventArgs()
	{
	}

	public StatusUpdatePostEventArgs(string changexml)
	{
		_changexml = changexml;
	}
}
