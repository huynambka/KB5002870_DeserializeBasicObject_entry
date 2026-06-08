using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportsPostRequestCreateEventArgs : PostEventArgs
{
	private Guid _requestGUID;

	public Guid RequestGUID => _requestGUID;

	protected StatusReportsPostRequestCreateEventArgs()
	{
	}

	public StatusReportsPostRequestCreateEventArgs(Guid requestGUID)
	{
		_requestGUID = requestGUID;
	}
}
