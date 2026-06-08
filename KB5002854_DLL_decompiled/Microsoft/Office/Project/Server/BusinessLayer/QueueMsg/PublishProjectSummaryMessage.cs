using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PublishProjectSummaryMessage
{
	private Guid _projectUid;

	private Guid _resourceUid;

	private Guid _sessionUid;

	public Guid ProjectUid => _projectUid;

	public Guid ResourceUid => _resourceUid;

	public Guid SessionUid => _sessionUid;

	public PublishProjectSummaryMessage(Guid projectUid, Guid resourceUid, Guid sessionUid)
	{
		_projectUid = projectUid;
		_resourceUid = resourceUid;
		_sessionUid = sessionUid;
	}
}
