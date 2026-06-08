using System;

namespace Microsoft.Office.Access.Services;

internal sealed class EcsInstanceInformation
{
	private string m_serverId;

	private Uri m_url;

	private bool m_isLocal;

	internal string ServerId => m_serverId;

	internal Uri Url => m_url;

	internal bool IsLocal => m_isLocal;

	internal EcsInstanceInformation(string serverId, Uri url, bool isLocal)
	{
		m_serverId = serverId;
		m_url = url;
		m_isLocal = isLocal;
	}
}
