using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectCheckinParamsMessage
{
	private Guid m_projectGuid;

	private Guid m_userGuid;

	private Guid m_sessionGuid;

	private bool m_force;

	private byte[] m_oauthToken;

	internal Guid ProjectGuid => m_projectGuid;

	internal Guid UserGuid => m_userGuid;

	internal Guid SessionGuid => m_sessionGuid;

	internal bool Force => m_force;

	internal byte[] OAuthToken => m_oauthToken;

	internal ProjectCheckinParamsMessage(Guid projectGuid, Guid userGuid, Guid sessionGuid, bool force, byte[] oauthToken)
	{
		m_projectGuid = projectGuid;
		m_userGuid = userGuid;
		m_sessionGuid = sessionGuid;
		m_force = force;
		m_oauthToken = oauthToken;
	}
}
