using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Hosting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Audit", ServerTypeId = "{1307502C-2A94-4C1E-8BA6-30DA4B0391F1}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAudit
{
	private sealed class AppDomainUnloadListener : IRegisteredObject
	{
		public AppDomainUnloadListener()
		{
			HostingEnvironment.RegisterObject(this);
		}

		public void Stop(bool immediate)
		{
			try
			{
				if (!immediate)
				{
					using (new SPMonitoredScope("Flushing audit log for shutdown"))
					{
						using SPRequestAny sPRequestAny = SPFarm.RequestAny;
						sPRequestAny.Request.FlushAuditLog();
						return;
					}
				}
				ULS.SendTraceTag(4027345u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Auditing: Skipping flushing the audit log on immediate shutdown.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4027346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Auditing: Error flushing the audit log on shutdown. Error: {0}", ex.ToString());
			}
			finally
			{
				HostingEnvironment.UnregisterObject(this);
			}
		}
	}

	private const int CACHE_LIFETIME = 30;

	private Guid m_siteId;

	private SPAuditItemType m_itemType;

	private SPWeb m_Web;

	private SPAuditMaskType m_AuditFlags;

	private bool m_fAuditFlagsInited;

	private bool m_fAuditFlagsNeedUpdate;

	private bool m_fUseAuditFlagCache;

	private SPAuditMaskType m_EffectiveAuditMask;

	private bool m_fEffectiveAuditMaskInited;

	private string m_strDirName;

	private string m_strLeafName;

	private object m_oParent;

	private static SPVolatileCache<Guid, SPAuditMaskType> s_AuditFlagsCache = new SPVolatileCache<Guid, SPAuditMaskType>();

	private static DateTime s_ExpireCache = DateTime.UtcNow;

	private static readonly Dictionary<string, IAuditLogTrimmingCallout> s_CalloutCache = new Dictionary<string, IAuditLogTrimmingCallout>(3);

	private static object s_lockObj = new object();

	private static AppDomainUnloadListener s_unloadListener;

	public bool UseAuditFlagCache
	{
		get
		{
			return m_fUseAuditFlagCache;
		}
		set
		{
			if (m_itemType != SPAuditItemType.Site)
			{
				throw new InvalidOperationException();
			}
			m_fUseAuditFlagCache = value;
		}
	}

	[ClientCallable]
	public SPAuditMaskType AuditFlags
	{
		get
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			if (!m_fAuditFlagsInited)
			{
				if (m_fUseAuditFlagCache)
				{
					if (DateTime.UtcNow > s_ExpireCache)
					{
						s_AuditFlagsCache.Clear();
						s_ExpireCache = DateTime.UtcNow.AddMinutes(30.0);
					}
					else
					{
						m_fAuditFlagsInited = s_AuditFlagsCache.TryGetValue(m_siteId, out m_AuditFlags);
					}
				}
				if (!m_fAuditFlagsInited)
				{
					uint pAuditFlags = 0u;
					m_Web.Request.ReadAuditFlags(SPResourcePath.ToStorePath(m_Web.Path), m_siteId, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(m_strDirName)), SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(m_strLeafName)), (int)m_itemType, bEffectiveAuditMask: false, out pAuditFlags);
					m_AuditFlags = (SPAuditMaskType)pAuditFlags;
					if (m_fUseAuditFlagCache)
					{
						s_AuditFlagsCache[m_siteId] = m_AuditFlags;
					}
					m_fAuditFlagsInited = true;
				}
			}
			return m_AuditFlags;
		}
		set
		{
			if (!m_fAuditFlagsInited || value != m_AuditFlags)
			{
				m_fAuditFlagsNeedUpdate = true;
				m_fAuditFlagsInited = true;
			}
			m_AuditFlags = value;
		}
	}

	internal string CanonicalId
	{
		get
		{
			SPAuditItemType itemType = m_itemType;
			if (itemType == SPAuditItemType.Site)
			{
				return SPObjectFactory.GetAuditForSiteCanonicalId(m_Web.Site);
			}
			ULS.SendTraceTag(6640994u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.High, "Audit API is not supported on type {0}", m_itemType);
			throw new NotSupportedException();
		}
	}

	public SPAuditMaskType EffectiveAuditMask
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			if (!m_fEffectiveAuditMaskInited)
			{
				uint pAuditFlags = 0u;
				m_Web.Request.ReadAuditFlags(SPResourcePath.ToStorePath(m_Web.Path), m_siteId, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(m_strDirName)), SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(m_strLeafName)), (int)m_itemType, bEffectiveAuditMask: true, out pAuditFlags);
				m_EffectiveAuditMask = (SPAuditMaskType)pAuditFlags;
				m_fEffectiveAuditMaskInited = true;
			}
			return m_EffectiveAuditMask;
		}
	}

	internal SPAudit(SPWeb Web, string serverRelativeUrl, SPAuditItemType itemType, object parent)
	{
		m_oParent = parent;
		m_Web = Web;
		m_siteId = Web.Site.ID;
		m_itemType = itemType;
		Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrl, out m_strDirName, out m_strLeafName);
		m_AuditFlags = SPAuditMaskType.None;
	}

	private static bool WriteAuditEvent(SPWeb web, string strDirName, string strLeafName, SPAuditItemType itemType, SPAuditEventType eventId, string eventName, string eventSource, int userId, string xmlData, bool fValidateEventData, bool fThrowIfEventDataInvalid)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (xmlData == null)
		{
			xmlData = string.Empty;
		}
		int num = 4000;
		for (int i = 0; i <= xmlData.Length; i += num)
		{
			int length = ((i + num > xmlData.Length) ? (xmlData.Length - i) : num);
			string bstrEventData = xmlData.Substring(i, length);
			web.Request.CreateAuditEntryForUrl(web.Url, web.Site.ID, strDirName, strLeafName, (int)itemType, null, (HttpContext.Current != null) ? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"] : null, (int)eventId, (eventId == SPAuditEventType.Custom) ? eventName : null, 1, eventSource, userId, bstrEventData);
		}
		return true;
	}

	public static bool WriteAuditEvent(SPWeb web, string serverRelativeUrl, SPAuditItemType itemType, SPAuditEventType eventId, string eventName, string eventSource, string xmlData)
	{
		Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrl, out var dirName, out var leafName);
		return WriteAuditEvent(web, dirName, leafName, itemType, eventId, eventName, eventSource, 0, xmlData, fValidateEventData: true, fThrowIfEventDataInvalid: true);
	}

	public bool WriteAuditEvent(SPAuditEventType eventId, string eventSource, string xmlData)
	{
		return WriteAuditEvent(m_Web, m_strDirName, m_strLeafName, m_itemType, eventId, null, eventSource, 0, xmlData, fValidateEventData: true, fThrowIfEventDataInvalid: true);
	}

	public bool WriteAuditEvent(string eventName, string eventSource, int userId, string xmlData)
	{
		return WriteAuditEvent(m_Web, m_strDirName, m_strLeafName, m_itemType, SPAuditEventType.Custom, eventName, eventSource, userId, xmlData, fValidateEventData: true, fThrowIfEventDataInvalid: true);
	}

	public bool WriteAuditEvent(string eventName, string eventSource, string xmlData)
	{
		return WriteAuditEvent(m_Web, m_strDirName, m_strLeafName, m_itemType, SPAuditEventType.Custom, eventName, eventSource, 0, xmlData, fValidateEventData: true, fThrowIfEventDataInvalid: true);
	}

	public bool WriteAuditEventUnlimitedData(SPAuditEventType eventId, string eventSource, string xmlData)
	{
		return WriteAuditEvent(m_Web, m_strDirName, m_strLeafName, m_itemType, eventId, null, eventSource, 0, xmlData, fValidateEventData: false, fThrowIfEventDataInvalid: false);
	}

	public bool WriteAuditEventUnlimitedData(string eventName, string eventSource, string xmlData)
	{
		return WriteAuditEvent(m_Web, m_strDirName, m_strLeafName, m_itemType, SPAuditEventType.Custom, eventName, eventSource, 0, xmlData, fValidateEventData: false, fThrowIfEventDataInvalid: false);
	}

	private static bool ValidateEventData(string eventData, bool fThrowIfInvalid)
	{
		bool result = false;
		if (eventData.Length <= 4000)
		{
			result = true;
		}
		else if (fThrowIfInvalid)
		{
			throw new ArgumentException(SPResource.GetString("InvalidAuditEventData"));
		}
		return result;
	}

	[ClientCallable]
	public void Update()
	{
		if (m_fAuditFlagsNeedUpdate)
		{
			m_Web.Request.SetAuditFlags(m_Web.Url, m_siteId, m_strDirName, m_strLeafName, (int)m_itemType, (uint)m_AuditFlags);
		}
	}

	public int DeleteEntries(DateTime deleteEndDate)
	{
		if (!m_Web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		if (SPAppRequestContext.Current != null)
		{
			ULS.SendTraceTag(2446405u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "App cannot delete audit entries.");
			throw new UnauthorizedAccessException();
		}
		if (m_itemType != SPAuditItemType.Site)
		{
			throw new SPException(SPResource.GetString("InvalidAuditDeleteScope"));
		}
		if (deleteEndDate.Kind == DateTimeKind.Local)
		{
			deleteEndDate = deleteEndDate.ToUniversalTime();
		}
		SqlParameter EntriesDeleted;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_TrimAuditEntries(m_Web.Site.ID, m_Web.CurrentUser.ID, null, deleteEndDate, out EntriesDeleted);
		m_Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		long num = Convert.ToInt64(EntriesDeleted.Value, CultureInfo.InvariantCulture);
		ULS.SendTraceTag(909473080u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Auditing: Deleted {0} entries from AuditData for site {1}.", num, m_Web.Site.Url);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULSEvent.eventWSSAuditLogTrimmedWithoutRecord_ss.Send(num.ToString(CultureInfo.InvariantCulture), m_Web.Site.Url);
		}
		return (int)Math.Min(num, 2147483647L);
	}

	public SPAuditEntryCollection GetEntries()
	{
		SPAuditQuery sPAuditQuery = new SPAuditQuery(m_Web.Site);
		SPList sPList = null;
		SPListItem sPListItem = null;
		switch (m_itemType)
		{
		case SPAuditItemType.Folder:
		{
			SPFolder sPFolder = m_oParent as SPFolder;
			Guid containingDocumentLibrary = sPFolder.ContainingDocumentLibrary;
			if (containingDocumentLibrary != Guid.Empty)
			{
				sPList = m_Web.Lists[containingDocumentLibrary];
			}
			break;
		}
		case SPAuditItemType.List:
			sPList = m_oParent as SPList;
			break;
		case SPAuditItemType.Document:
		case SPAuditItemType.ListItem:
			sPListItem = m_oParent as SPListItem;
			sPList = sPListItem.ParentList;
			break;
		}
		if (sPList != null)
		{
			sPAuditQuery.RestrictToList(sPList);
		}
		if (sPListItem != null)
		{
			sPAuditQuery.RestrictToListItem(sPListItem);
		}
		return GetEntries(sPAuditQuery);
	}

	public SPAuditEntryCollection GetEntries(SPAuditQuery query)
	{
		if (!m_Web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		if (query == null)
		{
			throw new ArgumentException();
		}
		return new SPAuditEntryCollection(query);
	}

	private long GetAuditLogSize()
	{
		if (!m_Web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		if (m_itemType != SPAuditItemType.Site)
		{
			throw new InvalidOperationException();
		}
		SqlParameter Entries;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CountAuditEntries(m_Web.Site.ID, out Entries);
		m_Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return Convert.ToInt64(Entries.Value, CultureInfo.InvariantCulture);
	}

	internal void CheckAuditLogSize()
	{
		if (m_itemType != SPAuditItemType.Site)
		{
			throw new InvalidOperationException();
		}
		long auditLogSize = GetAuditLogSize();
		if (auditLogSize > 1000000)
		{
			SPSite site = m_Web.Site;
			if (site.TrimAuditLog)
			{
				int auditLogTrimmingRetention = site.AuditLogTrimmingRetention;
				ULSEvent.eventWSSAuditLogTrimmedTooBig_sss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), auditLogSize.ToString(CultureInfo.InvariantCulture), (auditLogTrimmingRetention > 0) ? auditLogTrimmingRetention.ToString(CultureInfo.InvariantCulture) : "N/A");
			}
			else
			{
				ULSEvent.eventWSSAuditLogTooBig_ss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), auditLogSize.ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	public void TrimAuditLog(DateTime deleteEndDate)
	{
		if (!m_Web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		if (m_itemType != SPAuditItemType.Site)
		{
			throw new SPException(SPResource.GetString("InvalidAuditDeleteScope"));
		}
		if (deleteEndDate.Kind == DateTimeKind.Local)
		{
			deleteEndDate = deleteEndDate.ToUniversalTime();
		}
		SPSite site = m_Web.Site;
		ULSEvent.eventWSSAuditLogTrimInformation_ss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), deleteEndDate.ToString(CultureInfo.InvariantCulture));
		IAuditLogTrimmingCallout value = null;
		string text = site.AuditLogTrimmingCallout;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && !site.ActualTrimAuditLogFlag && string.IsNullOrEmpty(text))
		{
			text = SPWebService.ContentService.DefaultAuditLogTrimmingCallout;
		}
		if (!string.IsNullOrEmpty(text) && !s_CalloutCache.TryGetValue(text, out value))
		{
			lock (s_CalloutCache)
			{
				if (!s_CalloutCache.TryGetValue(text, out value))
				{
					value = (s_CalloutCache[text] = (IAuditLogTrimmingCallout)Activator.CreateInstance(Type.GetType(text)));
				}
			}
		}
		if (value != null && !value.AuditLogTrimming(site, deleteEndDate))
		{
			ULSEvent.eventWSSAuditLogTrimmingCancelled_ss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), deleteEndDate.ToString(CultureInfo.InvariantCulture));
			return;
		}
		DeleteEntries(deleteEndDate);
		value?.AuditLogTrimmed(site, deleteEndDate);
	}

	internal static void Initialize()
	{
		if (s_unloadListener != null)
		{
			return;
		}
		lock (s_lockObj)
		{
			if (s_unloadListener == null)
			{
				s_unloadListener = new AppDomainUnloadListener();
			}
		}
	}
}
