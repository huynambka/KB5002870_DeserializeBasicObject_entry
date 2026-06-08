using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportsPostResponseCreateEventArgs : PostEventArgs
{
	private Guid _responseGUID;

	public Guid ResponseGUID => _responseGUID;

	protected StatusReportsPostResponseCreateEventArgs()
	{
	}

	public StatusReportsPostResponseCreateEventArgs(Guid responseGUID)
	{
		_responseGUID = responseGUID;
	}
}
