using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPSecurityEventProperties : SPEventPropertiesBase, IDisposable
{
	[NonSerialized]
	private SecurityEventReceiverParams m_securityEventParams;

	private string m_userDisplayName;

	private string m_userLoginName;

	private Guid m_webId;

	private SPResourcePath m_webFullPath;

	private string m_groupName;

	private int m_groupId;

	private int m_groupOwnerId;

	private int m_groupNewOwnerId;

	private int m_groupUserId;

	private string m_groupUserLoginName;

	private string m_roleDefinitionName;

	private SPBasePermissions m_roleDefinitionPermissions;

	private int m_roleDefinitionId;

	private SPObjectType m_objectType;

	private SPResourcePath m_scopePath;

	private int m_principalId;

	[NonSerialized]
	private SPSite m_site;

	[NonSerialized]
	private SPWeb m_web;

	public string UserDisplayName
	{
		get
		{
			if (m_userDisplayName == null && base.MarshalOnDemand)
			{
				m_userDisplayName = m_securityEventParams.bstrUserDisplayName;
			}
			return m_userDisplayName;
		}
	}

	public string UserLoginName
	{
		get
		{
			if (m_userLoginName == null && base.MarshalOnDemand)
			{
				m_userLoginName = m_securityEventParams.bstrUserLoginName;
			}
			return m_userLoginName;
		}
	}

	public Guid WebId => m_webId;

	[PoundPercentUnsafe(Message = "Use WebFullPath instead", ID = "3e23c62e-b393-4a54-bbe2-f25ddb94be80")]
	public string WebFullUrl => SPResourcePath.GetDecodedUrlOrDefault(WebFullPath);

	public SPResourcePath WebFullPath
	{
		get
		{
			if (null == m_webFullPath && base.MarshalOnDemand)
			{
				m_webFullPath = SPResourcePath.FromDecodedUrl(m_securityEventParams.bstrWebFullUrl);
			}
			return m_webFullPath;
		}
	}

	public string GroupName
	{
		get
		{
			if (m_groupName == null && base.MarshalOnDemand)
			{
				m_groupName = m_securityEventParams.bstrGroupName;
			}
			return m_groupName;
		}
	}

	public int GroupId => m_groupId;

	public int GroupOwnerId => m_groupOwnerId;

	public int GroupNewOwnerId => m_groupNewOwnerId;

	public int GroupUserId => m_groupUserId;

	public string GroupUserLoginName
	{
		get
		{
			if (m_groupUserLoginName == null && base.MarshalOnDemand)
			{
				m_groupUserLoginName = m_securityEventParams.bstrGroupUserLoginName;
			}
			return m_groupUserLoginName;
		}
	}

	public string RoleDefinitionName
	{
		get
		{
			if (m_roleDefinitionName == null && base.MarshalOnDemand)
			{
				m_roleDefinitionName = m_securityEventParams.bstrRoleDefinitionName;
			}
			return m_roleDefinitionName;
		}
	}

	public SPBasePermissions RoleDefinitionPermissions => m_roleDefinitionPermissions;

	public int RoleDefinitionId => m_roleDefinitionId;

	[PoundPercentUnsafe(Message = "Use ScopePath instead", ID = "02309bd3-a4fb-47fa-97d4-f325edb85c88")]
	public string ScopeUrl => SPResourcePath.GetDecodedUrlOrDefault(ScopePath);

	public SPResourcePath ScopePath
	{
		get
		{
			if (null == m_scopePath && base.MarshalOnDemand)
			{
				m_scopePath = SPResourcePath.FromDecodedUrl(m_securityEventParams.bstrScopeUrl);
			}
			return m_scopePath;
		}
	}

	public SPObjectType ObjectType => m_objectType;

	public int PrincipalId => m_principalId;

	public SPWeb Web
	{
		get
		{
			if (m_web == null && WebId != Guid.Empty)
			{
				SPSite site = Site;
				if (site != null)
				{
					m_web = site.OpenWeb(WebId);
				}
			}
			return m_web;
		}
	}

	private SPSite Site
	{
		get
		{
			if (m_site == null && Guid.Empty != base.SiteId)
			{
				m_site = new SPSite(base.SiteId);
			}
			return m_site;
		}
	}

	internal SPSecurityEventProperties(SecurityEventReceiverParams securityEventParams, bool marshalOnDemand)
		: base(marshalOnDemand)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected I4, but got Unknown
		m_securityEventParams = securityEventParams;
		base.EventType = (SPEventReceiverType)securityEventParams.eventType;
		base.SiteId = securityEventParams.guidSiteId;
		m_webId = securityEventParams.guidWebId;
		m_groupId = securityEventParams.groupId;
		m_groupOwnerId = securityEventParams.groupOwnerId;
		m_groupNewOwnerId = securityEventParams.groupNewOwnerId;
		m_groupUserId = securityEventParams.groupUserId;
		m_roleDefinitionPermissions = (SPBasePermissions)securityEventParams.roleDefinitionPermissions;
		m_roleDefinitionId = securityEventParams.roleDefinitionId;
		m_objectType = (SPObjectType)securityEventParams.objectType;
		m_principalId = securityEventParams.principalId;
		if (!base.MarshalOnDemand)
		{
			MarshalSecurityEventProperties();
		}
	}

	private void MarshalSecurityEventProperties()
	{
		m_userDisplayName = m_securityEventParams.bstrUserDisplayName;
		m_userLoginName = m_securityEventParams.bstrUserLoginName;
		m_webFullPath = SPResourcePath.FromDecodedUrl(m_securityEventParams.bstrWebFullUrl);
		m_groupName = m_securityEventParams.bstrGroupName;
		m_groupUserLoginName = m_securityEventParams.bstrGroupUserLoginName;
		m_roleDefinitionName = m_securityEventParams.bstrRoleDefinitionName;
		m_scopePath = SPResourcePath.FromDecodedUrl(m_securityEventParams.bstrScopeUrl);
	}

	internal override void MarshalData()
	{
		MarshalSecurityEventProperties();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		try
		{
			InvalidateWeb();
			if (m_site != null)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPSecurityEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[1] { m_site.Request.m_AllocationId });
				ULS.SendTraceTag(1593502u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				m_site.Dispose();
				m_site = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1066200u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
		}
	}

	private void InvalidateWeb()
	{
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
	}
}
