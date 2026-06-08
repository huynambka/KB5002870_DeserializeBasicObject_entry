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
public sealed class SPListEventProperties : SPEventPropertiesBase, IDisposable
{
	[NonSerialized]
	private ListEventReceiverParams m_listEventParams;

	private string m_userDisplayName;

	private string m_userLoginName;

	private SPResourcePath m_webPath;

	private Guid m_webId;

	private string m_listTitle;

	private Guid m_listId;

	private string m_fieldXml;

	private string m_fieldName;

	private string m_strUserAgent;

	[NonSerialized]
	private SPSite m_site;

	[NonSerialized]
	private SPWeb m_web;

	[NonSerialized]
	private SPList m_list;

	[NonSerialized]
	private SPField m_field;

	private int m_templateId;

	private Guid m_featureId = Guid.Empty;

	public SPWeb Web
	{
		get
		{
			if (m_web == null && null != WebPath)
			{
				if (m_site == null)
				{
					m_site = new SPSite(WebPath);
				}
				m_web = m_site.OpenWeb();
			}
			return m_web;
		}
	}

	public SPList List
	{
		get
		{
			if (m_list == null && Web != null && base.EventType != SPEventReceiverType.ListAdding && base.EventType != SPEventReceiverType.ListDeleted)
			{
				if (ListId != Guid.Empty)
				{
					m_list = Web.Lists[ListId];
				}
				else
				{
					m_list = Web.Lists[ListTitle];
				}
			}
			return m_list;
		}
	}

	public SPField Field
	{
		get
		{
			if (m_field == null && List != null && FieldName != null)
			{
				m_field = List.Fields.GetFieldByInternalName(FieldName);
			}
			return m_field;
		}
	}

	public string UserDisplayName
	{
		get
		{
			if (m_userDisplayName == null && base.MarshalOnDemand)
			{
				m_userDisplayName = m_listEventParams.bstrUserDisplayName;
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
				m_userLoginName = m_listEventParams.bstrUserLoginName;
			}
			return m_userLoginName;
		}
	}

	[PoundPercentUnsafe(Message = "Use WebPath instead", ID = "846643ce-c2d7-478c-a4c1-03217369320a")]
	public string WebUrl => SPResourcePath.GetDecodedUrlOrDefault(WebPath);

	public SPResourcePath WebPath
	{
		get
		{
			if (null == m_webPath && base.MarshalOnDemand)
			{
				m_webPath = SPResourcePath.FromDecodedUrl(m_listEventParams.bstrWebUrl);
			}
			return m_webPath;
		}
	}

	public Guid WebId => m_webId;

	public string ListTitle
	{
		get
		{
			if (m_listTitle == null && base.MarshalOnDemand)
			{
				m_listTitle = m_listEventParams.bstrListTitle;
			}
			return m_listTitle;
		}
	}

	public Guid ListId => m_listId;

	public string FieldXml
	{
		get
		{
			if (m_fieldXml == null && base.MarshalOnDemand)
			{
				m_fieldXml = m_listEventParams.bstrFieldXml;
			}
			return m_fieldXml;
		}
	}

	internal string UserAgent
	{
		get
		{
			if (m_strUserAgent == null && base.MarshalOnDemand)
			{
				m_strUserAgent = m_listEventParams.bstrUserAgent;
			}
			return m_strUserAgent;
		}
	}

	public string FieldName
	{
		get
		{
			if (m_fieldName == null && base.MarshalOnDemand)
			{
				m_fieldName = m_listEventParams.bstrFieldName;
			}
			return m_fieldName;
		}
	}

	public int TemplateId => m_templateId;

	public Guid FeatureId => m_featureId;

	internal SPListEventProperties(byte[] userToken, ListEventReceiverParams listEventParams, bool marshalOnDemand)
		: base(marshalOnDemand)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		m_listEventParams = listEventParams;
		base.EventType = (SPEventReceiverType)listEventParams.eventType;
		m_userDisplayName = null;
		m_userLoginName = null;
		base.SiteId = listEventParams.guidSiteId;
		m_webPath = null;
		m_webId = listEventParams.guidWebId;
		m_listTitle = null;
		m_listId = listEventParams.guidListId;
		m_fieldXml = null;
		m_fieldName = null;
		m_templateId = listEventParams.iTemplateId;
		m_featureId = listEventParams.guidFeatureId;
		base.Status = SPEventReceiverStatus.Continue;
		base.ErrorMessage = null;
		m_web = null;
		m_list = null;
		base.CachedSubSettingFlags = listEventParams.ulCacheFlags;
		SetUserTokens(userToken);
		if (!base.MarshalOnDemand)
		{
			MarshalListEventProperties();
		}
	}

	private void MarshalListEventProperties()
	{
		m_userDisplayName = m_listEventParams.bstrUserDisplayName;
		m_userLoginName = m_listEventParams.bstrUserLoginName;
		m_webPath = SPResourcePath.FromDecodedUrl(m_listEventParams.bstrWebUrl);
		m_listTitle = m_listEventParams.bstrListTitle;
		m_fieldXml = m_listEventParams.bstrFieldXml;
		m_fieldName = m_listEventParams.bstrFieldName;
		m_strUserAgent = m_listEventParams.bstrUserAgent;
	}

	internal override void MarshalData()
	{
		MarshalListEventProperties();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		try
		{
			InvalidateWeb();
			if (m_site != null)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPListEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[1] { m_site.Request.m_AllocationId });
				ULS.SendTraceTag(1593500u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				m_site.Dispose();
				m_site = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684484720u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
		}
	}

	public void InvalidateWeb()
	{
		InvalidateList();
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
	}

	public void InvalidateList()
	{
		m_field = null;
		m_list = null;
	}
}
