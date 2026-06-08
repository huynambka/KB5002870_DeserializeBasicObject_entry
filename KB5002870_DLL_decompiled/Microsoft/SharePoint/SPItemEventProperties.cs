using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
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
public sealed class SPItemEventProperties : SPEventPropertiesBase, IDisposable
{
	[NonSerialized]
	private NotificationParser m_notificationParser;

	[NonSerialized]
	private ItemEventReceiverParams m_itemEventParams;

	[NonSerialized]
	private SPEventContext m_eventContext;

	private bool m_versionless;

	private string m_userDisplayName;

	private string m_userLoginName;

	private SPResourcePath m_webAbsPath;

	private SPResourcePath m_webRelPath;

	private string m_listTitle;

	private Guid m_webId;

	private Guid m_listId;

	private int m_listItemId;

	private Guid m_listItemGuid;

	private Guid m_siteSubscriptionId;

	private SPEventReceiverListItemVersionType m_listItemVersionType;

	private int m_listItemVersion;

	private SPResourcePath m_beforePath;

	private SPResourcePath m_afterPath;

	private byte[] m_externalNotificationMessage;

	private bool m_restrictedList;

	private string m_strUserAgent;

	private string m_strAppPrincipal;

	private SPItemEventDataCollection m_beforeProperties;

	private SPItemEventDataCollection m_afterProperties;

	[NonSerialized]
	private SPSite m_site;

	[NonSerialized]
	private bool m_siteCreatedByThis;

	[NonSerialized]
	private SPWeb m_web;

	[NonSerialized]
	private SPList m_list;

	[NonSerialized]
	private SPListItem m_listItem;

	public SPUrlZone Zone
	{
		get
		{
			if (m_site != null)
			{
				return m_site.Zone;
			}
			return SPUrlZone.Default;
		}
	}

	public bool Versionless => m_versionless;

	internal bool IsRestrictedList => m_restrictedList;

	public string UserDisplayName
	{
		get
		{
			if (m_userDisplayName == null && base.MarshalOnDemand)
			{
				m_userDisplayName = m_itemEventParams.bstrUserDisplayName;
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
				m_userLoginName = m_itemEventParams.bstrUserLoginName;
			}
			return m_userLoginName;
		}
	}

	public bool IsBackgroundSave
	{
		get
		{
			object obj = BeforeProperties["vti_backgroundsave"];
			if (obj == null || (int)obj == 0)
			{
				return false;
			}
			return true;
		}
	}

	public int CurrentUserId => m_itemEventParams.currentUserId;

	[PoundPercentUnsafe(Message = "Use RelativeWebPath instead", ID = "7901445d-ab8c-49d6-a06d-90db99e1737d")]
	public string RelativeWebUrl => SPResourcePath.GetDecodedUrlOrDefault(RelativeWebPath);

	public SPResourcePath RelativeWebPath
	{
		get
		{
			if (null == m_webRelPath && base.MarshalOnDemand)
			{
				m_webRelPath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrRelWebUrl);
			}
			return m_webRelPath;
		}
	}

	public string WebUrl => SPResourcePath.GetDecodedUrlOrDefault(WebPath);

	public SPResourcePath WebPath
	{
		get
		{
			if (null == m_webAbsPath && base.MarshalOnDemand)
			{
				m_webAbsPath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrAbsWebUrl);
			}
			return m_webAbsPath;
		}
	}

	public string ListTitle
	{
		get
		{
			if (m_listTitle == null && base.MarshalOnDemand)
			{
				m_listTitle = m_itemEventParams.bstrListTitle;
			}
			return m_listTitle;
		}
	}

	public Guid ListId => m_listId;

	public int ListItemId => m_listItemId;

	public Guid ListItemUniqueId
	{
		get
		{
			if (m_listItemGuid == Guid.Empty)
			{
				ULS.SendTraceTag(20714641u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Event ListItemUniqueId is empty");
				if (ListItem != null)
				{
					m_listItemGuid = ListItem.UniqueId;
				}
			}
			return m_listItemGuid;
		}
	}

	internal Guid WebId => m_webId;

	internal Guid SiteSubscriptionId => m_siteSubscriptionId;

	public SPEventReceiverListItemVersionType ListItemVersionType => m_listItemVersionType;

	public int ListItemVersion
	{
		get
		{
			if (ListItemVersionType != SPEventReceiverListItemVersionType.SpecificVersion)
			{
				string message = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverListItemVersionTypeInvalid");
				throw new InvalidOperationException(message);
			}
			return m_listItemVersion;
		}
	}

	public SPSite Site
	{
		get
		{
			OpenSite();
			return m_site;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = OpenWeb();
			}
			return m_web;
		}
	}

	internal bool HasClosedWeb
	{
		get
		{
			if (m_web != null)
			{
				return m_web.IsClosed;
			}
			return false;
		}
	}

	public SPList List
	{
		get
		{
			if (m_list == null && ListId != Guid.Empty && Web != null)
			{
				if (ListId == Web.UserInfoListId)
				{
					m_list = Web.SiteUserInfoList;
					return m_list;
				}
				SPListCollection lists = Web.Lists;
				m_list = lists[ListId];
			}
			return m_list;
		}
	}

	public SPListItem ListItem
	{
		get
		{
			if (m_listItem == null)
			{
				try
				{
					string empty = string.Empty;
					int listItemId = ListItemId;
					if (listItemId != 0 && listItemId != -1 && !List.HasExternalDataSource)
					{
						empty = ListItemId.ToString(CultureInfo.InvariantCulture);
						if (Web != null)
						{
							m_listItem = List.GetItemById(empty, listItemId, null, cacheRowsetAndId: false, null);
						}
					}
					else if (m_externalNotificationMessage != null && List.HasExternalDataSource)
					{
						EnsureNotificationParser();
						SPListDataSource dataSource = List.DataSource;
						IEntityInstance changedEntityInstance = m_notificationParser.ChangedEntityInstance;
						if (changedEntityInstance != null)
						{
							SPListItemCollection itemcoll = new SPListItemCollection(List, new SPQuery());
							m_listItem = dataSource.GetListItemByEntityInstance(itemcoll, changedEntityInstance);
						}
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(947483193u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event ListItem throws an argument exception on web url {0} and item id {1}", SPResourcePath.GetDecodedUrlOrDefault(WebPath), ListItemId);
					m_listItem = null;
				}
				catch (SPException ex2)
				{
					ULS.SendTraceTag(947483233u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event ListItem throws an exception on web url {0} and item id {1}. {2}.", SPResourcePath.GetDecodedUrlOrDefault(WebPath), ListItemId, ex2.Message);
					m_listItem = null;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1343701u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event ListItem throws an exception on web url {0} and item id {1}. {2}.", SPResourcePath.GetDecodedUrlOrDefault(WebPath), ListItemId, ex3.ToString());
					throw;
				}
			}
			return m_listItem;
		}
	}

	public ReadOnlyCollection<byte> ExternalNotificationMessage
	{
		get
		{
			if (m_externalNotificationMessage == null)
			{
				return null;
			}
			return new ReadOnlyCollection<byte>(m_externalNotificationMessage);
		}
	}

	[PoundPercentUnsafe(Message = "Use BeforePath instead", ID = "a5517aa7-135b-4950-80d9-1768d9e6d27a")]
	public string BeforeUrl => SPResourcePath.GetDecodedUrlOrDefault(BeforePath);

	public SPResourcePath BeforePath
	{
		get
		{
			if (null == m_beforePath && base.MarshalOnDemand)
			{
				m_beforePath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrUrlPre);
			}
			return m_beforePath;
		}
	}

	[PoundPercentUnsafe(Message = "Use AfterPath instead", ID = "3067afc8-5e8e-44c3-a4e3-21e7c229af83")]
	public string AfterUrl => SPResourcePath.GetDecodedUrlOrDefault(AfterPath);

	public SPResourcePath AfterPath
	{
		get
		{
			if (null == m_afterPath && base.MarshalOnDemand)
			{
				m_afterPath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrUrlPost);
			}
			return m_afterPath;
		}
	}

	internal string UserAgent
	{
		get
		{
			if (m_strUserAgent == null && base.MarshalOnDemand)
			{
				m_strUserAgent = m_itemEventParams.bstrUserAgent;
			}
			return m_strUserAgent;
		}
	}

	internal string AppPrincipalName
	{
		get
		{
			if (m_strAppPrincipal == null && base.MarshalOnDemand)
			{
				m_strAppPrincipal = m_itemEventParams.bstrAppPrincipal;
			}
			return m_strAppPrincipal;
		}
	}

	public SPEventContext Context => m_eventContext;

	public SPItemEventDataCollection BeforeProperties
	{
		get
		{
			if (m_beforeProperties == null)
			{
				SetBeforeProperties(marshalOnDemand: true);
			}
			return m_beforeProperties;
		}
	}

	public SPItemEventDataCollection AfterProperties
	{
		get
		{
			if (m_afterProperties == null)
			{
				SetAfterProperties(marshalOnDemand: true);
			}
			return m_afterProperties;
		}
	}

	public bool IsMoveOperation
	{
		get
		{
			object obj = AfterProperties["vti_moveop"];
			if (obj == null || (int)obj == 0)
			{
				return false;
			}
			return true;
		}
	}

	private bool AllowChanges
	{
		get
		{
			switch (base.EventType)
			{
			case SPEventReceiverType.ItemAdding:
			case SPEventReceiverType.ItemUpdating:
				return true;
			default:
				return false;
			}
		}
	}

	public string FileSystemObjectTypePropertyName => SPEventManager.FileSystemObjectTypePropertyName;

	internal NameValueCollection ExternalNotificationHeaders { get; set; }

	internal SPItemEventProperties(byte[] userToken, ItemEventReceiverParams itemEventParams, bool marshalOnDemand)
		: base(marshalOnDemand)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected I4, but got Unknown
		m_itemEventParams = itemEventParams;
		base.EventType = (SPEventReceiverType)itemEventParams.eventType;
		m_versionless = ((itemEventParams.bVersionless != 0) ? true : false);
		m_restrictedList = ((itemEventParams.bRestrictedList != 0) ? true : false);
		base.SiteId = itemEventParams.guidSiteId;
		m_webId = itemEventParams.guidWebId;
		m_listId = itemEventParams.guidListId;
		m_listItemId = itemEventParams.iListItemId;
		m_listItemGuid = itemEventParams.guidItemId;
		m_siteSubscriptionId = itemEventParams.guidSubscriptionId;
		m_listItemVersionType = (SPEventReceiverListItemVersionType)itemEventParams.listItemVersionType;
		m_listItemVersion = itemEventParams.iListItemVersion;
		SetUserTokens(userToken);
		base.CachedSubSettingFlags = itemEventParams.ulCacheFlags;
		base.MarshalOnDemand = marshalOnDemand;
		if (!base.MarshalOnDemand)
		{
			MarshalItemEventData();
		}
	}

	internal SPItemEventProperties(SPSite site)
		: base(marshalOnDemand: false)
	{
		if (site == null)
		{
			throw new ArgumentNullException();
		}
		m_site = site;
		base.SiteId = site.ID;
		m_siteCreatedByThis = false;
		base.EventType = SPEventReceiverType.ContextEvent;
		SetUserTokens();
	}

	private void MarshalItemEventData()
	{
		m_userDisplayName = m_itemEventParams.bstrUserDisplayName;
		m_userLoginName = m_itemEventParams.bstrUserLoginName;
		m_webAbsPath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrAbsWebUrl);
		m_webRelPath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrRelWebUrl);
		m_listTitle = m_itemEventParams.bstrListTitle;
		m_beforePath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrUrlPre);
		m_afterPath = SPResourcePath.FromDecodedUrl(m_itemEventParams.bstrUrlPost);
		m_strUserAgent = m_itemEventParams.bstrUserAgent;
		m_strAppPrincipal = m_itemEventParams.bstrAppPrincipal;
		SetBeforeProperties(marshalOnDemand: false);
		SetAfterProperties(marshalOnDemand: false);
	}

	internal override void MarshalData()
	{
		MarshalItemEventData();
	}

	public SPSite OpenSite()
	{
		if (m_site == null && WebPath != null)
		{
			if (base.EventUserToken != null)
			{
				m_site = new SPSite(SPResourcePath.GetDecodedUrlOrDefault(WebPath), base.EventUserToken);
			}
			else
			{
				m_site = new SPSite(WebPath);
			}
			m_siteCreatedByThis = true;
		}
		return m_site;
	}

	public SPWeb OpenWeb()
	{
		OpenSite();
		if (m_site != null)
		{
			return m_site.OpenWeb(SPResourcePath.GetDecodedUrlOrDefault(RelativeWebPath));
		}
		return null;
	}

	public void SetDoNotTrimVersions()
	{
		if (SPEventReceiverType.ItemUpdating == base.EventType)
		{
			AfterProperties["vti_donottrimversions"] = 1;
			return;
		}
		throw new InvalidOperationException();
	}

	public void SetForceCreateDocumentVersion()
	{
		if (SPEventReceiverType.ItemUpdating == base.EventType && List is SPDocumentLibrary)
		{
			AfterProperties["vti_forcecreatedocumentversion"] = 1;
		}
	}

	internal void SetReceiverContext(SPEventContext context)
	{
		m_eventContext = context;
	}

	private void SetBeforeProperties(bool marshalOnDemand)
	{
		m_beforeProperties = new SPItemEventDataCollection(m_itemEventParams.varPropertiesPre, marshalOnDemand, allowChanges: false);
	}

	private void SetAfterProperties(bool marshalOnDemand)
	{
		m_afterProperties = new SPItemEventDataCollection(m_itemEventParams.varPropertiesPost, marshalOnDemand, AllowChanges);
	}

	internal object[,] ArrayOfChangedProperties()
	{
		if (m_afterProperties != null)
		{
			return m_afterProperties.GetChangedProperties();
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		try
		{
			InvalidateWeb();
			if (m_site != null && m_siteCreatedByThis)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPItemEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[1] { m_site.Request.m_AllocationId });
				ULS.SendTraceTag(1593499u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				m_site.Dispose();
				m_site = null;
				m_siteCreatedByThis = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684484719u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
		}
	}

	public void InvalidateWeb()
	{
		InvalidateListItem();
		m_list = null;
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
	}

	public void InvalidateListItem()
	{
		m_listItem = null;
	}

	internal void SetExternalNotificationMessage(byte[] notificationMessage)
	{
		m_externalNotificationMessage = notificationMessage;
	}

	private void EnsureNotificationParser()
	{
		if (m_notificationParser == null)
		{
			SPList list = List;
			SPListDataSource dataSource = list.DataSource;
			NotificationParser notificationParser = NotificationParserFactory.GetNotificationParser(dataSource.Entity, dataSource.LobSystemInstance, ExternalNotificationHeaders, m_externalNotificationMessage);
			m_notificationParser = notificationParser;
		}
	}
}
