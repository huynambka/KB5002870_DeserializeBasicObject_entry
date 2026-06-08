using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class DeleteWssSiteMessage
{
	private Guid _projectUID;

	private Guid _wstsServerUID;

	private string _wstsSubwebName;

	public Guid ProjectUID => _projectUID;

	public Guid WSTSServerUID => _wstsServerUID;

	public string WSTSSubwebName => _wstsSubwebName;

	public DeleteWssSiteMessage(Guid projectUID, Guid wstsServerUID, string wstsSubwebName)
	{
		_projectUID = projectUID;
		_wstsServerUID = wstsServerUID;
		_wstsSubwebName = wstsSubwebName;
	}
}
