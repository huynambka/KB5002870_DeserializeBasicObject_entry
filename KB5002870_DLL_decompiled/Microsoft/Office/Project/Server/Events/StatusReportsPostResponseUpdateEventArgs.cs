using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportsPostResponseUpdateEventArgs : PostEventArgs
{
	private Guid _responseGUID;

	public Guid ResponseGUID => _responseGUID;

	protected StatusReportsPostResponseUpdateEventArgs()
	{
	}

	public StatusReportsPostResponseUpdateEventArgs(Guid responseGUID)
	{
		_responseGUID = responseGUID;
	}
}
