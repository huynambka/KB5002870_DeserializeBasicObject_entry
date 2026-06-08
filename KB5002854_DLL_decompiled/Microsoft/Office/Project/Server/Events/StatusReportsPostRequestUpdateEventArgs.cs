using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportsPostRequestUpdateEventArgs : PostEventArgs
{
	private Guid _requestGUID;

	public Guid RequestGUID => _requestGUID;

	protected StatusReportsPostRequestUpdateEventArgs()
	{
	}

	public StatusReportsPostRequestUpdateEventArgs(Guid requestGUID)
	{
		_requestGUID = requestGUID;
	}
}
