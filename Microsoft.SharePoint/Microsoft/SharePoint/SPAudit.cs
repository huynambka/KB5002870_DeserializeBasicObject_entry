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

namespace Microsoft.SharePoint
{
	// Token: 0x02001295 RID: 4757
	[ClientCallableType(Name = "Audit", ServerTypeId = "{1307502C-2A94-4C1E-8BA6-30DA4B0391F1}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAudit
	{
		// Token: 0x0600BC69 RID: 48233 RVA: 0x004C70F4 File Offset: 0x004C52F4
		internal SPAudit(SPWeb Web, string serverRelativeUrl, SPAuditItemType itemType, object parent)
		{
			this.m_oParent = parent;
			this.m_Web = Web;
			this.m_siteId = Web.Site.ID;
			this.m_itemType = itemType;
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrl, out this.m_strDirName, out this.m_strLeafName);
			this.m_AuditFlags = SPAuditMaskType.None;
		}

		// Token: 0x17003857 RID: 14423
		// (get) Token: 0x0600BC6A RID: 48234 RVA: 0x004C7147 File Offset: 0x004C5347
		// (set) Token: 0x0600BC6B RID: 48235 RVA: 0x004C714F File Offset: 0x004C534F
		public bool UseAuditFlagCache
		{
			get
			{
				return this.m_fUseAuditFlagCache;
			}
			set
			{
				if (this.m_itemType != SPAuditItemType.Site)
				{
					throw new InvalidOperationException();
				}
				this.m_fUseAuditFlagCache = value;
			}
		}

		// Token: 0x17003858 RID: 14424
		// (get) Token: 0x0600BC6C RID: 48236 RVA: 0x004C7168 File Offset: 0x004C5368
		// (set) Token: 0x0600BC6D RID: 48237 RVA: 0x004C7269 File Offset: 0x004C5469
		[ClientCallable]
		public SPAuditMaskType AuditFlags
		{
			get
			{
				if (!this.m_fAuditFlagsInited)
				{
					if (this.m_fUseAuditFlagCache)
					{
						if (DateTime.UtcNow > SPAudit.s_ExpireCache)
						{
							SPAudit.s_AuditFlagsCache.Clear();
							SPAudit.s_ExpireCache = DateTime.UtcNow.AddMinutes(30.0);
						}
						else
						{
							this.m_fAuditFlagsInited = SPAudit.s_AuditFlagsCache.TryGetValue(this.m_siteId, out this.m_AuditFlags);
						}
					}
					if (!this.m_fAuditFlagsInited)
					{
						uint num = 0U;
						this.m_Web.Request.ReadAuditFlags(SPResourcePath.ToStorePath(this.m_Web.Path), this.m_siteId, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(this.m_strDirName, false)), SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(this.m_strLeafName, false)), (int)this.m_itemType, false, out num);
						this.m_AuditFlags = (SPAuditMaskType)num;
						if (this.m_fUseAuditFlagCache)
						{
							SPAudit.s_AuditFlagsCache[this.m_siteId] = this.m_AuditFlags;
						}
						this.m_fAuditFlagsInited = true;
					}
				}
				return this.m_AuditFlags;
			}
			set
			{
				if (!this.m_fAuditFlagsInited || value != this.m_AuditFlags)
				{
					this.m_fAuditFlagsNeedUpdate = true;
					this.m_fAuditFlagsInited = true;
				}
				this.m_AuditFlags = value;
			}
		}

		// Token: 0x17003859 RID: 14425
		// (get) Token: 0x0600BC6E RID: 48238 RVA: 0x004C7294 File Offset: 0x004C5494
		internal string CanonicalId
		{
			get
			{
				SPAuditItemType itemType = this.m_itemType;
				if (itemType == SPAuditItemType.Site)
				{
					return SPObjectFactory.GetAuditForSiteCanonicalId(this.m_Web.Site);
				}
				ULS.SendTraceTag(6640994U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.High, "Audit API is not supported on type {0}", new object[] { this.m_itemType });
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700385A RID: 14426
		// (get) Token: 0x0600BC6F RID: 48239 RVA: 0x004C72F0 File Offset: 0x004C54F0
		public SPAuditMaskType EffectiveAuditMask
		{
			get
			{
				if (!this.m_fEffectiveAuditMaskInited)
				{
					uint num = 0U;
					this.m_Web.Request.ReadAuditFlags(SPResourcePath.ToStorePath(this.m_Web.Path), this.m_siteId, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(this.m_strDirName, false)), SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(this.m_strLeafName, false)), (int)this.m_itemType, true, out num);
					this.m_EffectiveAuditMask = (SPAuditMaskType)num;
					this.m_fEffectiveAuditMaskInited = true;
				}
				return this.m_EffectiveAuditMask;
			}
		}

		// Token: 0x0600BC70 RID: 48240 RVA: 0x004C736C File Offset: 0x004C556C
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
				int num2 = ((i + num > xmlData.Length) ? (xmlData.Length - i) : num);
				string text = xmlData.Substring(i, num2);
				web.Request.CreateAuditEntryForUrl(web.Url, web.Site.ID, strDirName, strLeafName, (int)itemType, null, (HttpContext.Current != null) ? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"] : null, (int)eventId, (eventId == SPAuditEventType.Custom) ? eventName : null, 1, eventSource, userId, text);
			}
			return true;
		}

		// Token: 0x0600BC71 RID: 48241 RVA: 0x004C7428 File Offset: 0x004C5628
		public static bool WriteAuditEvent(SPWeb web, string serverRelativeUrl, SPAuditItemType itemType, SPAuditEventType eventId, string eventName, string eventSource, string xmlData)
		{
			string text;
			string text2;
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrl, out text, out text2);
			return SPAudit.WriteAuditEvent(web, text, text2, itemType, eventId, eventName, eventSource, 0, xmlData, true, true);
		}

		// Token: 0x0600BC72 RID: 48242 RVA: 0x004C7454 File Offset: 0x004C5654
		public bool WriteAuditEvent(SPAuditEventType eventId, string eventSource, string xmlData)
		{
			return SPAudit.WriteAuditEvent(this.m_Web, this.m_strDirName, this.m_strLeafName, this.m_itemType, eventId, null, eventSource, 0, xmlData, true, true);
		}

		// Token: 0x0600BC73 RID: 48243 RVA: 0x004C7488 File Offset: 0x004C5688
		public bool WriteAuditEvent(string eventName, string eventSource, int userId, string xmlData)
		{
			return SPAudit.WriteAuditEvent(this.m_Web, this.m_strDirName, this.m_strLeafName, this.m_itemType, SPAuditEventType.Custom, eventName, eventSource, userId, xmlData, true, true);
		}

		// Token: 0x0600BC74 RID: 48244 RVA: 0x004C74BC File Offset: 0x004C56BC
		public bool WriteAuditEvent(string eventName, string eventSource, string xmlData)
		{
			return SPAudit.WriteAuditEvent(this.m_Web, this.m_strDirName, this.m_strLeafName, this.m_itemType, SPAuditEventType.Custom, eventName, eventSource, 0, xmlData, true, true);
		}

		// Token: 0x0600BC75 RID: 48245 RVA: 0x004C74F0 File Offset: 0x004C56F0
		public bool WriteAuditEventUnlimitedData(SPAuditEventType eventId, string eventSource, string xmlData)
		{
			return SPAudit.WriteAuditEvent(this.m_Web, this.m_strDirName, this.m_strLeafName, this.m_itemType, eventId, null, eventSource, 0, xmlData, false, false);
		}

		// Token: 0x0600BC76 RID: 48246 RVA: 0x004C7524 File Offset: 0x004C5724
		public bool WriteAuditEventUnlimitedData(string eventName, string eventSource, string xmlData)
		{
			return SPAudit.WriteAuditEvent(this.m_Web, this.m_strDirName, this.m_strLeafName, this.m_itemType, SPAuditEventType.Custom, eventName, eventSource, 0, xmlData, false, false);
		}

		// Token: 0x0600BC77 RID: 48247 RVA: 0x004C7558 File Offset: 0x004C5758
		private static bool ValidateEventData(string eventData, bool fThrowIfInvalid)
		{
			bool flag = false;
			if (eventData.Length <= 4000)
			{
				flag = true;
			}
			else if (fThrowIfInvalid)
			{
				throw new ArgumentException(SPResource.GetString("InvalidAuditEventData", new object[0]));
			}
			return flag;
		}

		// Token: 0x0600BC78 RID: 48248 RVA: 0x004C7594 File Offset: 0x004C5794
		[ClientCallable]
		public void Update()
		{
			if (this.m_fAuditFlagsNeedUpdate)
			{
				this.m_Web.Request.SetAuditFlags(this.m_Web.Url, this.m_siteId, this.m_strDirName, this.m_strLeafName, (int)this.m_itemType, (uint)this.m_AuditFlags);
			}
		}

		// Token: 0x0600BC79 RID: 48249 RVA: 0x004C75E4 File Offset: 0x004C57E4
		public int DeleteEntries(DateTime deleteEndDate)
		{
			if (!this.m_Web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (SPAppRequestContext.Current != null)
			{
				ULS.SendTraceTag(2446405U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "App cannot delete audit entries.");
				throw new UnauthorizedAccessException();
			}
			if (this.m_itemType != SPAuditItemType.Site)
			{
				throw new SPException(SPResource.GetString("InvalidAuditDeleteScope", new object[0]));
			}
			if (deleteEndDate.Kind == DateTimeKind.Local)
			{
				deleteEndDate = deleteEndDate.ToUniversalTime();
			}
			SqlParameter sqlParameter;
			int num2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TrimAuditEntries(new Guid?(this.m_Web.Site.ID), new int?(this.m_Web.CurrentUser.ID), null, new DateTime?(deleteEndDate), out sqlParameter))
			{
				this.m_Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				long num = Convert.ToInt64(sqlParameter.Value, CultureInfo.InvariantCulture);
				ULS.SendTraceTag(909473080U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Auditing: Deleted {0} entries from AuditData for site {1}.", new object[]
				{
					num,
					this.m_Web.Site.Url
				});
				if (spsqlCommand.ReturnValue != 0)
				{
					ULSEvent.eventWSSAuditLogTrimmedWithoutRecord_ss.Send(num.ToString(CultureInfo.InvariantCulture), this.m_Web.Site.Url);
				}
				num2 = (int)Math.Min(num, 2147483647L);
			}
			return num2;
		}

		// Token: 0x0600BC7A RID: 48250 RVA: 0x004C7764 File Offset: 0x004C5964
		public SPAuditEntryCollection GetEntries()
		{
			SPAuditQuery spauditQuery = new SPAuditQuery(this.m_Web.Site);
			SPList splist = null;
			SPListItem splistItem = null;
			switch (this.m_itemType)
			{
			case SPAuditItemType.Document:
			case SPAuditItemType.ListItem:
				splistItem = this.m_oParent as SPListItem;
				splist = splistItem.ParentList;
				break;
			case SPAuditItemType.List:
				splist = this.m_oParent as SPList;
				break;
			case SPAuditItemType.Folder:
			{
				SPFolder spfolder = this.m_oParent as SPFolder;
				Guid containingDocumentLibrary = spfolder.ContainingDocumentLibrary;
				if (containingDocumentLibrary != Guid.Empty)
				{
					splist = this.m_Web.Lists[containingDocumentLibrary];
				}
				break;
			}
			}
			if (splist != null)
			{
				spauditQuery.RestrictToList(splist);
			}
			if (splistItem != null)
			{
				spauditQuery.RestrictToListItem(splistItem);
			}
			return this.GetEntries(spauditQuery);
		}

		// Token: 0x0600BC7B RID: 48251 RVA: 0x004C7828 File Offset: 0x004C5A28
		public SPAuditEntryCollection GetEntries(SPAuditQuery query)
		{
			if (!this.m_Web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (query == null)
			{
				throw new ArgumentException();
			}
			return new SPAuditEntryCollection(query);
		}

		// Token: 0x0600BC7C RID: 48252 RVA: 0x004C7854 File Offset: 0x004C5A54
		private long GetAuditLogSize()
		{
			if (!this.m_Web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (this.m_itemType != SPAuditItemType.Site)
			{
				throw new InvalidOperationException();
			}
			SqlParameter sqlParameter;
			long num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CountAuditEntries(new Guid?(this.m_Web.Site.ID), out sqlParameter))
			{
				this.m_Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				num = Convert.ToInt64(sqlParameter.Value, CultureInfo.InvariantCulture);
			}
			return num;
		}

		// Token: 0x0600BC7D RID: 48253 RVA: 0x004C78F0 File Offset: 0x004C5AF0
		internal void CheckAuditLogSize()
		{
			if (this.m_itemType != SPAuditItemType.Site)
			{
				throw new InvalidOperationException();
			}
			long auditLogSize = this.GetAuditLogSize();
			if (auditLogSize > 1000000L)
			{
				SPSite site = this.m_Web.Site;
				if (site.TrimAuditLog)
				{
					int auditLogTrimmingRetention = site.AuditLogTrimmingRetention;
					ULSEvent.eventWSSAuditLogTrimmedTooBig_sss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), auditLogSize.ToString(CultureInfo.InvariantCulture), (auditLogTrimmingRetention > 0) ? auditLogTrimmingRetention.ToString(CultureInfo.InvariantCulture) : "N/A");
					return;
				}
				ULSEvent.eventWSSAuditLogTooBig_ss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), auditLogSize.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0600BC7E RID: 48254 RVA: 0x004C79B0 File Offset: 0x004C5BB0
		public void TrimAuditLog(DateTime deleteEndDate)
		{
			if (!this.m_Web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (this.m_itemType != SPAuditItemType.Site)
			{
				throw new SPException(SPResource.GetString("InvalidAuditDeleteScope", new object[0]));
			}
			if (deleteEndDate.Kind == DateTimeKind.Local)
			{
				deleteEndDate = deleteEndDate.ToUniversalTime();
			}
			SPSite site = this.m_Web.Site;
			ULSEvent.eventWSSAuditLogTrimInformation_ss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), deleteEndDate.ToString(CultureInfo.InvariantCulture));
			IAuditLogTrimmingCallout auditLogTrimmingCallout = null;
			string text = site.AuditLogTrimmingCallout;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && !site.ActualTrimAuditLogFlag && string.IsNullOrEmpty(text))
			{
				text = SPWebService.ContentService.DefaultAuditLogTrimmingCallout;
			}
			if (!string.IsNullOrEmpty(text) && !SPAudit.s_CalloutCache.TryGetValue(text, out auditLogTrimmingCallout))
			{
				lock (SPAudit.s_CalloutCache)
				{
					if (!SPAudit.s_CalloutCache.TryGetValue(text, out auditLogTrimmingCallout))
					{
						auditLogTrimmingCallout = (SPAudit.s_CalloutCache[text] = (IAuditLogTrimmingCallout)Activator.CreateInstance(Type.GetType(text)));
					}
				}
			}
			if (auditLogTrimmingCallout != null && !auditLogTrimmingCallout.AuditLogTrimming(site, deleteEndDate))
			{
				ULSEvent.eventWSSAuditLogTrimmingCancelled_ss.Send(site.ID.ToString("B", CultureInfo.InvariantCulture), deleteEndDate.ToString(CultureInfo.InvariantCulture));
				return;
			}
			this.DeleteEntries(deleteEndDate);
			if (auditLogTrimmingCallout != null)
			{
				auditLogTrimmingCallout.AuditLogTrimmed(site, deleteEndDate);
			}
		}

		// Token: 0x0600BC7F RID: 48255 RVA: 0x004C7B34 File Offset: 0x004C5D34
		internal static void Initialize()
		{
			if (SPAudit.s_unloadListener == null)
			{
				lock (SPAudit.s_lockObj)
				{
					if (SPAudit.s_unloadListener == null)
					{
						SPAudit.s_unloadListener = new SPAudit.AppDomainUnloadListener();
					}
				}
			}
		}

		// Token: 0x04006F30 RID: 28464
		private const int CACHE_LIFETIME = 30;

		// Token: 0x04006F31 RID: 28465
		private Guid m_siteId;

		// Token: 0x04006F32 RID: 28466
		private SPAuditItemType m_itemType;

		// Token: 0x04006F33 RID: 28467
		private SPWeb m_Web;

		// Token: 0x04006F34 RID: 28468
		private SPAuditMaskType m_AuditFlags;

		// Token: 0x04006F35 RID: 28469
		private bool m_fAuditFlagsInited;

		// Token: 0x04006F36 RID: 28470
		private bool m_fAuditFlagsNeedUpdate;

		// Token: 0x04006F37 RID: 28471
		private bool m_fUseAuditFlagCache;

		// Token: 0x04006F38 RID: 28472
		private SPAuditMaskType m_EffectiveAuditMask;

		// Token: 0x04006F39 RID: 28473
		private bool m_fEffectiveAuditMaskInited;

		// Token: 0x04006F3A RID: 28474
		private string m_strDirName;

		// Token: 0x04006F3B RID: 28475
		private string m_strLeafName;

		// Token: 0x04006F3C RID: 28476
		private object m_oParent;

		// Token: 0x04006F3D RID: 28477
		private static SPVolatileCache<Guid, SPAuditMaskType> s_AuditFlagsCache = new SPVolatileCache<Guid, SPAuditMaskType>();

		// Token: 0x04006F3E RID: 28478
		private static DateTime s_ExpireCache = DateTime.UtcNow;

		// Token: 0x04006F3F RID: 28479
		private static readonly Dictionary<string, IAuditLogTrimmingCallout> s_CalloutCache = new Dictionary<string, IAuditLogTrimmingCallout>(3);

		// Token: 0x04006F40 RID: 28480
		private static object s_lockObj = new object();

		// Token: 0x04006F41 RID: 28481
		private static SPAudit.AppDomainUnloadListener s_unloadListener;

		// Token: 0x02001296 RID: 4758
		private sealed class AppDomainUnloadListener : IRegisteredObject
		{
			// Token: 0x0600BC81 RID: 48257 RVA: 0x004C7BB3 File Offset: 0x004C5DB3
			public AppDomainUnloadListener()
			{
				HostingEnvironment.RegisterObject(this);
			}

			// Token: 0x0600BC82 RID: 48258 RVA: 0x004C7BC4 File Offset: 0x004C5DC4
			public void Stop(bool immediate)
			{
				try
				{
					if (!immediate)
					{
						using (new SPMonitoredScope("Flushing audit log for shutdown"))
						{
							using (SPRequestAny requestAny = SPFarm.RequestAny)
							{
								requestAny.Request.FlushAuditLog();
							}
							goto IL_004D;
						}
					}
					ULS.SendTraceTag(4027345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Auditing: Skipping flushing the audit log on immediate shutdown.");
					IL_004D:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4027346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Auditing: Error flushing the audit log on shutdown. Error: {0}", new object[] { ex.ToString() });
				}
				finally
				{
					HostingEnvironment.UnregisterObject(this);
				}
			}
		}
	}
}
