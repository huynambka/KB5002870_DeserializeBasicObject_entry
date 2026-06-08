using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPObjectImportedEventArgs : EventArgs
{
	internal delegate void TargetURLAndIdCallback(DeploymentObject deployObject, out string targetUrl, out Guid targetId);

	private string m_sourceUrl;

	private string m_targetUrl;

	private Guid m_sourceId;

	private Guid m_targetId;

	private SPDeploymentObjectType m_type;

	private TargetURLAndIdCallback m_targetUrlIdCallback;

	private DeploymentObject m_deployObject;

	public string SourceUrl => m_sourceUrl;

	public string TargetUrl
	{
		get
		{
			if (m_targetUrlIdCallback != null)
			{
				m_targetUrlIdCallback(m_deployObject, out m_targetUrl, out m_targetId);
				m_targetUrlIdCallback = null;
				m_deployObject = null;
			}
			return m_targetUrl;
		}
	}

	public Guid SourceId => m_sourceId;

	public Guid TargetId
	{
		get
		{
			if (m_targetUrlIdCallback != null)
			{
				m_targetUrlIdCallback(m_deployObject, out m_targetUrl, out m_targetId);
				m_targetUrlIdCallback = null;
				m_deployObject = null;
			}
			return m_targetId;
		}
	}

	public SPDeploymentObjectType Type => m_type;

	public SPObjectImportedEventArgs(SPDeploymentObjectType type, string sourceUrl, string targetUrl, Guid sourceId, Guid tagetId)
	{
		m_sourceUrl = sourceUrl;
		m_targetUrl = targetUrl;
		m_sourceId = sourceId;
		m_targetId = tagetId;
		m_type = type;
	}

	internal SPObjectImportedEventArgs(SPDeploymentObjectType type, DeploymentObject deployObject, TargetURLAndIdCallback callback)
	{
		m_sourceUrl = deployObject.Url;
		m_targetUrl = null;
		m_sourceId = deployObject.Id;
		m_targetId = Guid.Empty;
		m_type = type;
		m_deployObject = deployObject;
		m_targetUrlIdCallback = callback;
	}
}
