using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal abstract class WorkflowWithOAuthMessage
{
	private Guid _projectUid;

	private byte[] _oauthToken;

	public Guid ProjectUid => _projectUid;

	public byte[] OAuthToken => _oauthToken;

	public WorkflowWithOAuthMessage(Guid projectUid, byte[] oauthToken)
	{
		_projectUid = projectUid;
		_oauthToken = oauthToken;
	}
}
