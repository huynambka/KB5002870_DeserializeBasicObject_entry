using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPImportObject : SPDeploymentObject
{
	private string m_targetParentUrl;

	private bool m_isDependency;

	private string m_sourceUrl;

	private string m_targetName;

	public string SourceUrl
	{
		get
		{
			return m_sourceUrl;
		}
		internal set
		{
			m_sourceUrl = value;
		}
	}

	public string TargetParentUrl
	{
		get
		{
			return m_targetParentUrl;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_targetParentUrl = value;
			if (m_targetParentUrl.StartsWith("http"))
			{
				m_targetParentUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(m_targetParentUrl);
			}
			if (!m_targetParentUrl.EndsWith("/"))
			{
				m_targetParentUrl += "/";
			}
			if (!m_targetParentUrl.StartsWith("/"))
			{
				m_targetParentUrl = "/" + m_targetParentUrl;
			}
		}
	}

	public string TargetName
	{
		get
		{
			return m_targetName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (base.Type != SPDeploymentObjectType.Web)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Target name is only supported for objects of type SPDeploymentObjectType.Web"));
			}
			m_targetName = value;
		}
	}

	public bool IsDependency => m_isDependency;

	internal string ListItemTargetIntId { get; set; }

	internal string ListItemSourceIntId { get; set; }

	internal SPImportObject()
	{
	}

	internal SPImportObject(Guid objectId, SPDeploymentObjectType objectType, Guid parentId, string sourceUrl, string targetParentUrl, string targetName, bool isDependency)
		: base(objectId, objectType, parentId)
	{
		m_sourceUrl = sourceUrl;
		m_targetParentUrl = targetParentUrl;
		m_isDependency = isDependency;
		m_targetName = targetName;
	}

	internal SPImportObject(Guid objectId, SPDeploymentObjectType objectType, string sourceUrl)
		: base(objectId, objectType, Guid.Empty)
	{
		m_sourceUrl = sourceUrl;
	}
}
