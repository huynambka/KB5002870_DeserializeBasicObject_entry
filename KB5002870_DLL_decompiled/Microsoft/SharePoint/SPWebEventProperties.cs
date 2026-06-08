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
public sealed class SPWebEventProperties : SPEventPropertiesBase, IDisposable
{
	[NonSerialized]
	private WebEventReceiverParams m_webEventParams;

	private string m_userDisplayName;

	private string m_userLoginName;

	private SPResourcePath m_fullPath;

	private SPResourcePath m_serverRelativePath;

	private Guid m_parentWebId;

	private Guid m_webId;

	private SPResourcePath m_newServerRelativePath;

	private bool m_CheckComplianceFlags = true;

	private string m_strUserAgent;

	private Guid m_siteSubscriptionId;

	[NonSerialized]
	private SPSite m_site;

	[NonSerialized]
	private SPWeb m_web;

	public SPWeb Web
	{
		get
		{
			SPResourcePath sPResourcePath = ((SPEventReceiverType.WebMoved == base.EventType) ? NewServerRelativePath : ServerRelativePath);
			if (m_web == null && null != sPResourcePath && Site != null)
			{
				m_web = Site.OpenWeb(SPResourcePath.GetDecodedUrlOrDefault(sPResourcePath));
			}
			return m_web;
		}
	}

	public string UserDisplayName
	{
		get
		{
			if (m_userDisplayName == null && base.MarshalOnDemand)
			{
				m_userDisplayName = m_webEventParams.bstrUserDisplayName;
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
				m_userLoginName = m_webEventParams.bstrUserLoginName;
			}
			return m_userLoginName;
		}
	}

	internal string UserAgent
	{
		get
		{
			if (m_strUserAgent == null && base.MarshalOnDemand)
			{
				m_strUserAgent = m_webEventParams.bstrUserAgent;
			}
			return m_strUserAgent;
		}
	}

	[PoundPercentUnsafe(Message = "Use FullPath instead", ID = "f6730687-85fc-41bb-a1f9-e289836edf7d")]
	public string FullUrl => SPResourcePath.GetDecodedUrlOrDefault(FullPath);

	public SPResourcePath FullPath
	{
		get
		{
			if (null == m_fullPath && base.MarshalOnDemand)
			{
				m_fullPath = SPResourcePath.FromDecodedUrl(m_webEventParams.bstrFullUrl);
			}
			return m_fullPath;
		}
	}

	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "57c07328-b0ce-4c45-910f-6a09e3685dcf")]
	public string ServerRelativeUrl => SPResourcePath.GetDecodedUrlOrDefault(ServerRelativePath);

	public SPResourcePath ServerRelativePath
	{
		get
		{
			if (null == m_serverRelativePath && base.MarshalOnDemand)
			{
				m_serverRelativePath = SPResourcePath.FromDecodedUrl(m_webEventParams.bstrServerRelativeUrl);
			}
			return m_serverRelativePath;
		}
	}

	public Guid ParentWebId => m_parentWebId;

	public Guid WebId => m_webId;

	public Guid SiteSubscriptionId => m_siteSubscriptionId;

	[PoundPercentUnsafe(Message = "Use NewServerRelativePath instead", ID = "ac7a39fd-4591-4a68-bf14-f41e5b88ed51")]
	public string NewServerRelativeUrl => SPResourcePath.GetDecodedUrlOrDefault(NewServerRelativePath);

	public SPResourcePath NewServerRelativePath
	{
		get
		{
			if (null == m_newServerRelativePath && base.MarshalOnDemand)
			{
				m_newServerRelativePath = SPResourcePath.FromDecodedUrl(m_webEventParams.bstrNewServerRelativeUrl);
			}
			return m_newServerRelativePath;
		}
	}

	internal bool CheckComplianceFlags => m_CheckComplianceFlags;

	private SPSite Site
	{
		get
		{
			if (m_site == null)
			{
				m_site = new SPSite(FullPath);
			}
			return m_site;
		}
	}

	internal SPWebEventProperties(byte[] userToken, WebEventReceiverParams webEventParams, bool marshalOnDemand)
		: base(marshalOnDemand)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		m_webEventParams = webEventParams;
		base.EventType = (SPEventReceiverType)webEventParams.eventType;
		base.SiteId = webEventParams.guidSiteId;
		m_siteSubscriptionId = webEventParams.guidSiteSubscriptionId;
		if (base.EventType == SPEventReceiverType.WebAdding)
		{
			m_parentWebId = webEventParams.guidWebId;
			m_webId = Guid.Empty;
		}
		else
		{
			m_parentWebId = Guid.Empty;
			m_webId = webEventParams.guidWebId;
			if (base.EventType == SPEventReceiverType.WebDeleting || base.EventType == SPEventReceiverType.SiteDeleting)
			{
				m_CheckComplianceFlags = ((m_webEventParams.bCheckComplianceFlags != 0) ? true : false);
			}
		}
		base.CachedSubSettingFlags = webEventParams.ulCacheFlags;
		SetUserTokens(userToken);
		if (!base.MarshalOnDemand)
		{
			MarshalWebEventProperties();
		}
	}

	private void MarshalWebEventProperties()
	{
		m_userDisplayName = m_webEventParams.bstrUserDisplayName;
		m_userLoginName = m_webEventParams.bstrUserLoginName;
		m_fullPath = SPResourcePath.FromDecodedUrl(m_webEventParams.bstrFullUrl);
		m_serverRelativePath = SPResourcePath.FromDecodedUrl(m_webEventParams.bstrServerRelativeUrl);
		m_newServerRelativePath = SPResourcePath.FromDecodedUrl(m_webEventParams.bstrNewServerRelativeUrl);
		m_strUserAgent = m_webEventParams.bstrUserAgent;
	}

	internal override void MarshalData()
	{
		MarshalWebEventProperties();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		try
		{
			InvalidateWeb();
			if (m_site != null)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPWebEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[1] { m_site.Request.m_AllocationId });
				ULS.SendTraceTag(1593501u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				m_site.Dispose();
				m_site = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684484721u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
		}
	}

	public void InvalidateWeb()
	{
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
	}
}
