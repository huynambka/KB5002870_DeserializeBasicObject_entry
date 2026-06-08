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

namespace Microsoft.SharePoint
{
	// Token: 0x02001369 RID: 4969
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPItemEventProperties : SPEventPropertiesBase, IDisposable
	{
		// Token: 0x0600C64E RID: 50766 RVA: 0x004FD6D4 File Offset: 0x004FB8D4
		internal SPItemEventProperties(byte[] userToken, ItemEventReceiverParams itemEventParams, bool marshalOnDemand)
			: base(marshalOnDemand)
		{
			this.m_itemEventParams = itemEventParams;
			base.EventType = (SPEventReceiverType)itemEventParams.eventType;
			this.m_versionless = itemEventParams.bVersionless != 0;
			this.m_restrictedList = itemEventParams.bRestrictedList != 0;
			base.SiteId = itemEventParams.guidSiteId;
			this.m_webId = itemEventParams.guidWebId;
			this.m_listId = itemEventParams.guidListId;
			this.m_listItemId = itemEventParams.iListItemId;
			this.m_listItemGuid = itemEventParams.guidItemId;
			this.m_siteSubscriptionId = itemEventParams.guidSubscriptionId;
			this.m_listItemVersionType = (SPEventReceiverListItemVersionType)itemEventParams.listItemVersionType;
			this.m_listItemVersion = itemEventParams.iListItemVersion;
			base.SetUserTokens(userToken);
			base.CachedSubSettingFlags = itemEventParams.ulCacheFlags;
			base.MarshalOnDemand = marshalOnDemand;
			if (!base.MarshalOnDemand)
			{
				this.MarshalItemEventData();
			}
		}

		// Token: 0x0600C64F RID: 50767 RVA: 0x004FD7B3 File Offset: 0x004FB9B3
		internal SPItemEventProperties(SPSite site)
			: base(false)
		{
			if (site == null)
			{
				throw new ArgumentNullException();
			}
			this.m_site = site;
			base.SiteId = site.ID;
			this.m_siteCreatedByThis = false;
			base.EventType = SPEventReceiverType.ContextEvent;
			base.SetUserTokens();
		}

		// Token: 0x0600C650 RID: 50768 RVA: 0x004FD7F0 File Offset: 0x004FB9F0
		private void MarshalItemEventData()
		{
			this.m_userDisplayName = this.m_itemEventParams.bstrUserDisplayName;
			this.m_userLoginName = this.m_itemEventParams.bstrUserLoginName;
			this.m_webAbsPath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrAbsWebUrl);
			this.m_webRelPath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrRelWebUrl);
			this.m_listTitle = this.m_itemEventParams.bstrListTitle;
			this.m_beforePath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrUrlPre);
			this.m_afterPath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrUrlPost);
			this.m_strUserAgent = this.m_itemEventParams.bstrUserAgent;
			this.m_strAppPrincipal = this.m_itemEventParams.bstrAppPrincipal;
			this.SetBeforeProperties(false);
			this.SetAfterProperties(false);
		}

		// Token: 0x0600C651 RID: 50769 RVA: 0x004FD8B8 File Offset: 0x004FBAB8
		internal override void MarshalData()
		{
			this.MarshalItemEventData();
		}

		// Token: 0x0600C652 RID: 50770 RVA: 0x004FD8C0 File Offset: 0x004FBAC0
		public SPSite OpenSite()
		{
			if (this.m_site == null && this.WebPath != null)
			{
				if (base.EventUserToken != null)
				{
					this.m_site = new SPSite(SPResourcePath.GetDecodedUrlOrDefault(this.WebPath), base.EventUserToken);
				}
				else
				{
					this.m_site = new SPSite(this.WebPath);
				}
				this.m_siteCreatedByThis = true;
			}
			return this.m_site;
		}

		// Token: 0x0600C653 RID: 50771 RVA: 0x004FD927 File Offset: 0x004FBB27
		public SPWeb OpenWeb()
		{
			this.OpenSite();
			if (this.m_site != null)
			{
				return this.m_site.OpenWeb(SPResourcePath.GetDecodedUrlOrDefault(this.RelativeWebPath));
			}
			return null;
		}

		// Token: 0x17003BDE RID: 15326
		// (get) Token: 0x0600C654 RID: 50772 RVA: 0x004FD950 File Offset: 0x004FBB50
		public SPUrlZone Zone
		{
			get
			{
				if (this.m_site != null)
				{
					return this.m_site.Zone;
				}
				return SPUrlZone.Default;
			}
		}

		// Token: 0x17003BDF RID: 15327
		// (get) Token: 0x0600C655 RID: 50773 RVA: 0x004FD967 File Offset: 0x004FBB67
		public bool Versionless
		{
			get
			{
				return this.m_versionless;
			}
		}

		// Token: 0x17003BE0 RID: 15328
		// (get) Token: 0x0600C656 RID: 50774 RVA: 0x004FD96F File Offset: 0x004FBB6F
		internal bool IsRestrictedList
		{
			get
			{
				return this.m_restrictedList;
			}
		}

		// Token: 0x17003BE1 RID: 15329
		// (get) Token: 0x0600C657 RID: 50775 RVA: 0x004FD977 File Offset: 0x004FBB77
		public string UserDisplayName
		{
			get
			{
				if (this.m_userDisplayName == null && base.MarshalOnDemand)
				{
					this.m_userDisplayName = this.m_itemEventParams.bstrUserDisplayName;
				}
				return this.m_userDisplayName;
			}
		}

		// Token: 0x17003BE2 RID: 15330
		// (get) Token: 0x0600C658 RID: 50776 RVA: 0x004FD9A0 File Offset: 0x004FBBA0
		public string UserLoginName
		{
			get
			{
				if (this.m_userLoginName == null && base.MarshalOnDemand)
				{
					this.m_userLoginName = this.m_itemEventParams.bstrUserLoginName;
				}
				return this.m_userLoginName;
			}
		}

		// Token: 0x17003BE3 RID: 15331
		// (get) Token: 0x0600C659 RID: 50777 RVA: 0x004FD9CC File Offset: 0x004FBBCC
		public bool IsBackgroundSave
		{
			get
			{
				object obj = this.BeforeProperties["vti_backgroundsave"];
				return obj != null && (int)obj != 0;
			}
		}

		// Token: 0x0600C65A RID: 50778 RVA: 0x004FD9F8 File Offset: 0x004FBBF8
		public void SetDoNotTrimVersions()
		{
			if (SPEventReceiverType.ItemUpdating == base.EventType)
			{
				this.AfterProperties["vti_donottrimversions"] = 1;
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600C65B RID: 50779 RVA: 0x004FDA1F File Offset: 0x004FBC1F
		public void SetForceCreateDocumentVersion()
		{
			if (SPEventReceiverType.ItemUpdating == base.EventType && this.List is SPDocumentLibrary)
			{
				this.AfterProperties["vti_forcecreatedocumentversion"] = 1;
			}
		}

		// Token: 0x17003BE4 RID: 15332
		// (get) Token: 0x0600C65C RID: 50780 RVA: 0x004FDA4D File Offset: 0x004FBC4D
		public int CurrentUserId
		{
			get
			{
				return this.m_itemEventParams.currentUserId;
			}
		}

		// Token: 0x17003BE5 RID: 15333
		// (get) Token: 0x0600C65D RID: 50781 RVA: 0x004FDA5A File Offset: 0x004FBC5A
		[PoundPercentUnsafe(Message = "Use RelativeWebPath instead", ID = "7901445d-ab8c-49d6-a06d-90db99e1737d")]
		public string RelativeWebUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.RelativeWebPath);
			}
		}

		// Token: 0x17003BE6 RID: 15334
		// (get) Token: 0x0600C65E RID: 50782 RVA: 0x004FDA67 File Offset: 0x004FBC67
		public SPResourcePath RelativeWebPath
		{
			get
			{
				if (null == this.m_webRelPath && base.MarshalOnDemand)
				{
					this.m_webRelPath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrRelWebUrl);
				}
				return this.m_webRelPath;
			}
		}

		// Token: 0x17003BE7 RID: 15335
		// (get) Token: 0x0600C65F RID: 50783 RVA: 0x004FDA9B File Offset: 0x004FBC9B
		public string WebUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.WebPath);
			}
		}

		// Token: 0x17003BE8 RID: 15336
		// (get) Token: 0x0600C660 RID: 50784 RVA: 0x004FDAA8 File Offset: 0x004FBCA8
		public SPResourcePath WebPath
		{
			get
			{
				if (null == this.m_webAbsPath && base.MarshalOnDemand)
				{
					this.m_webAbsPath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrAbsWebUrl);
				}
				return this.m_webAbsPath;
			}
		}

		// Token: 0x17003BE9 RID: 15337
		// (get) Token: 0x0600C661 RID: 50785 RVA: 0x004FDADC File Offset: 0x004FBCDC
		public string ListTitle
		{
			get
			{
				if (this.m_listTitle == null && base.MarshalOnDemand)
				{
					this.m_listTitle = this.m_itemEventParams.bstrListTitle;
				}
				return this.m_listTitle;
			}
		}

		// Token: 0x17003BEA RID: 15338
		// (get) Token: 0x0600C662 RID: 50786 RVA: 0x004FDB05 File Offset: 0x004FBD05
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x17003BEB RID: 15339
		// (get) Token: 0x0600C663 RID: 50787 RVA: 0x004FDB0D File Offset: 0x004FBD0D
		public int ListItemId
		{
			get
			{
				return this.m_listItemId;
			}
		}

		// Token: 0x17003BEC RID: 15340
		// (get) Token: 0x0600C664 RID: 50788 RVA: 0x004FDB18 File Offset: 0x004FBD18
		public Guid ListItemUniqueId
		{
			get
			{
				if (this.m_listItemGuid == Guid.Empty)
				{
					ULS.SendTraceTag(20714641U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Event ListItemUniqueId is empty");
					if (this.ListItem != null)
					{
						this.m_listItemGuid = this.ListItem.UniqueId;
					}
				}
				return this.m_listItemGuid;
			}
		}

		// Token: 0x17003BED RID: 15341
		// (get) Token: 0x0600C665 RID: 50789 RVA: 0x004FDB6C File Offset: 0x004FBD6C
		internal Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17003BEE RID: 15342
		// (get) Token: 0x0600C666 RID: 50790 RVA: 0x004FDB74 File Offset: 0x004FBD74
		internal Guid SiteSubscriptionId
		{
			get
			{
				return this.m_siteSubscriptionId;
			}
		}

		// Token: 0x17003BEF RID: 15343
		// (get) Token: 0x0600C667 RID: 50791 RVA: 0x004FDB7C File Offset: 0x004FBD7C
		public SPEventReceiverListItemVersionType ListItemVersionType
		{
			get
			{
				return this.m_listItemVersionType;
			}
		}

		// Token: 0x17003BF0 RID: 15344
		// (get) Token: 0x0600C668 RID: 50792 RVA: 0x004FDB84 File Offset: 0x004FBD84
		public int ListItemVersion
		{
			get
			{
				if (this.ListItemVersionType != SPEventReceiverListItemVersionType.SpecificVersion)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverListItemVersionTypeInvalid", new object[0]);
					throw new InvalidOperationException(@string);
				}
				return this.m_listItemVersion;
			}
		}

		// Token: 0x17003BF1 RID: 15345
		// (get) Token: 0x0600C669 RID: 50793 RVA: 0x004FDBBD File Offset: 0x004FBDBD
		public SPSite Site
		{
			get
			{
				this.OpenSite();
				return this.m_site;
			}
		}

		// Token: 0x17003BF2 RID: 15346
		// (get) Token: 0x0600C66A RID: 50794 RVA: 0x004FDBCC File Offset: 0x004FBDCC
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = this.OpenWeb();
				}
				return this.m_web;
			}
		}

		// Token: 0x17003BF3 RID: 15347
		// (get) Token: 0x0600C66B RID: 50795 RVA: 0x004FDBE8 File Offset: 0x004FBDE8
		internal bool HasClosedWeb
		{
			get
			{
				return this.m_web != null && this.m_web.IsClosed;
			}
		}

		// Token: 0x17003BF4 RID: 15348
		// (get) Token: 0x0600C66C RID: 50796 RVA: 0x004FDC00 File Offset: 0x004FBE00
		public SPList List
		{
			get
			{
				if (this.m_list == null && this.ListId != Guid.Empty && this.Web != null)
				{
					if (this.ListId == this.Web.UserInfoListId)
					{
						this.m_list = this.Web.SiteUserInfoList;
						return this.m_list;
					}
					SPListCollection lists = this.Web.Lists;
					this.m_list = lists[this.ListId];
				}
				return this.m_list;
			}
		}

		// Token: 0x17003BF5 RID: 15349
		// (get) Token: 0x0600C66D RID: 50797 RVA: 0x004FDC84 File Offset: 0x004FBE84
		public SPListItem ListItem
		{
			get
			{
				if (this.m_listItem == null)
				{
					try
					{
						string text = string.Empty;
						int listItemId = this.ListItemId;
						if (listItemId != 0 && listItemId != -1 && !this.List.HasExternalDataSource)
						{
							text = this.ListItemId.ToString(CultureInfo.InvariantCulture);
							if (this.Web != null)
							{
								this.m_listItem = this.List.GetItemById(text, listItemId, null, false, null);
							}
						}
						else if (this.m_externalNotificationMessage != null && this.List.HasExternalDataSource)
						{
							this.EnsureNotificationParser();
							SPListDataSource dataSource = this.List.DataSource;
							IEntityInstance changedEntityInstance = this.m_notificationParser.ChangedEntityInstance;
							if (changedEntityInstance != null)
							{
								SPListItemCollection splistItemCollection = new SPListItemCollection(this.List, new SPQuery());
								this.m_listItem = dataSource.GetListItemByEntityInstance(splistItemCollection, changedEntityInstance);
							}
						}
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(947483193U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event ListItem throws an argument exception on web url {0} and item id {1}", new object[]
						{
							SPResourcePath.GetDecodedUrlOrDefault(this.WebPath),
							this.ListItemId
						});
						this.m_listItem = null;
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(947483233U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event ListItem throws an exception on web url {0} and item id {1}. {2}.", new object[]
						{
							SPResourcePath.GetDecodedUrlOrDefault(this.WebPath),
							this.ListItemId,
							ex.Message
						});
						this.m_listItem = null;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1343701U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event ListItem throws an exception on web url {0} and item id {1}. {2}.", new object[]
						{
							SPResourcePath.GetDecodedUrlOrDefault(this.WebPath),
							this.ListItemId,
							ex2.ToString()
						});
						throw;
					}
				}
				return this.m_listItem;
			}
		}

		// Token: 0x17003BF6 RID: 15350
		// (get) Token: 0x0600C66E RID: 50798 RVA: 0x004FDE68 File Offset: 0x004FC068
		public ReadOnlyCollection<byte> ExternalNotificationMessage
		{
			get
			{
				if (this.m_externalNotificationMessage == null)
				{
					return null;
				}
				return new ReadOnlyCollection<byte>(this.m_externalNotificationMessage);
			}
		}

		// Token: 0x17003BF7 RID: 15351
		// (get) Token: 0x0600C66F RID: 50799 RVA: 0x004FDE7F File Offset: 0x004FC07F
		[PoundPercentUnsafe(Message = "Use BeforePath instead", ID = "a5517aa7-135b-4950-80d9-1768d9e6d27a")]
		public string BeforeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.BeforePath);
			}
		}

		// Token: 0x17003BF8 RID: 15352
		// (get) Token: 0x0600C670 RID: 50800 RVA: 0x004FDE8C File Offset: 0x004FC08C
		public SPResourcePath BeforePath
		{
			get
			{
				if (null == this.m_beforePath && base.MarshalOnDemand)
				{
					this.m_beforePath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrUrlPre);
				}
				return this.m_beforePath;
			}
		}

		// Token: 0x17003BF9 RID: 15353
		// (get) Token: 0x0600C671 RID: 50801 RVA: 0x004FDEC0 File Offset: 0x004FC0C0
		[PoundPercentUnsafe(Message = "Use AfterPath instead", ID = "3067afc8-5e8e-44c3-a4e3-21e7c229af83")]
		public string AfterUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.AfterPath);
			}
		}

		// Token: 0x17003BFA RID: 15354
		// (get) Token: 0x0600C672 RID: 50802 RVA: 0x004FDECD File Offset: 0x004FC0CD
		public SPResourcePath AfterPath
		{
			get
			{
				if (null == this.m_afterPath && base.MarshalOnDemand)
				{
					this.m_afterPath = SPResourcePath.FromDecodedUrl(this.m_itemEventParams.bstrUrlPost);
				}
				return this.m_afterPath;
			}
		}

		// Token: 0x17003BFB RID: 15355
		// (get) Token: 0x0600C673 RID: 50803 RVA: 0x004FDF01 File Offset: 0x004FC101
		internal string UserAgent
		{
			get
			{
				if (this.m_strUserAgent == null && base.MarshalOnDemand)
				{
					this.m_strUserAgent = this.m_itemEventParams.bstrUserAgent;
				}
				return this.m_strUserAgent;
			}
		}

		// Token: 0x17003BFC RID: 15356
		// (get) Token: 0x0600C674 RID: 50804 RVA: 0x004FDF2A File Offset: 0x004FC12A
		internal string AppPrincipalName
		{
			get
			{
				if (this.m_strAppPrincipal == null && base.MarshalOnDemand)
				{
					this.m_strAppPrincipal = this.m_itemEventParams.bstrAppPrincipal;
				}
				return this.m_strAppPrincipal;
			}
		}

		// Token: 0x0600C675 RID: 50805 RVA: 0x004FDF53 File Offset: 0x004FC153
		internal void SetReceiverContext(SPEventContext context)
		{
			this.m_eventContext = context;
		}

		// Token: 0x17003BFD RID: 15357
		// (get) Token: 0x0600C676 RID: 50806 RVA: 0x004FDF5C File Offset: 0x004FC15C
		public SPEventContext Context
		{
			get
			{
				return this.m_eventContext;
			}
		}

		// Token: 0x17003BFE RID: 15358
		// (get) Token: 0x0600C677 RID: 50807 RVA: 0x004FDF64 File Offset: 0x004FC164
		public SPItemEventDataCollection BeforeProperties
		{
			get
			{
				if (this.m_beforeProperties == null)
				{
					this.SetBeforeProperties(true);
				}
				return this.m_beforeProperties;
			}
		}

		// Token: 0x0600C678 RID: 50808 RVA: 0x004FDF7B File Offset: 0x004FC17B
		private void SetBeforeProperties(bool marshalOnDemand)
		{
			this.m_beforeProperties = new SPItemEventDataCollection(this.m_itemEventParams.varPropertiesPre, marshalOnDemand, false);
		}

		// Token: 0x17003BFF RID: 15359
		// (get) Token: 0x0600C679 RID: 50809 RVA: 0x004FDF95 File Offset: 0x004FC195
		public SPItemEventDataCollection AfterProperties
		{
			get
			{
				if (this.m_afterProperties == null)
				{
					this.SetAfterProperties(true);
				}
				return this.m_afterProperties;
			}
		}

		// Token: 0x17003C00 RID: 15360
		// (get) Token: 0x0600C67A RID: 50810 RVA: 0x004FDFAC File Offset: 0x004FC1AC
		public bool IsMoveOperation
		{
			get
			{
				object obj = this.AfterProperties["vti_moveop"];
				return obj != null && (int)obj != 0;
			}
		}

		// Token: 0x0600C67B RID: 50811 RVA: 0x004FDFD8 File Offset: 0x004FC1D8
		private void SetAfterProperties(bool marshalOnDemand)
		{
			this.m_afterProperties = new SPItemEventDataCollection(this.m_itemEventParams.varPropertiesPost, marshalOnDemand, this.AllowChanges);
		}

		// Token: 0x0600C67C RID: 50812 RVA: 0x004FDFF7 File Offset: 0x004FC1F7
		internal object[,] ArrayOfChangedProperties()
		{
			if (this.m_afterProperties != null)
			{
				return this.m_afterProperties.GetChangedProperties();
			}
			return null;
		}

		// Token: 0x17003C01 RID: 15361
		// (get) Token: 0x0600C67D RID: 50813 RVA: 0x004FE010 File Offset: 0x004FC210
		private bool AllowChanges
		{
			get
			{
				bool flag;
				switch (base.EventType)
				{
				case SPEventReceiverType.ItemAdding:
				case SPEventReceiverType.ItemUpdating:
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				return flag;
			}
		}

		// Token: 0x0600C67E RID: 50814 RVA: 0x004FE040 File Offset: 0x004FC240
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			try
			{
				this.InvalidateWeb();
				if (this.m_site != null && this.m_siteCreatedByThis)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPItemEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[] { this.m_site.Request.m_AllocationId });
					ULS.SendTraceTag(1593499U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					this.m_site.Dispose();
					this.m_site = null;
					this.m_siteCreatedByThis = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684484719U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x0600C67F RID: 50815 RVA: 0x004FE0EC File Offset: 0x004FC2EC
		public void InvalidateWeb()
		{
			this.InvalidateListItem();
			this.m_list = null;
			if (this.m_web != null)
			{
				this.m_web.Dispose();
				this.m_web = null;
			}
		}

		// Token: 0x0600C680 RID: 50816 RVA: 0x004FE115 File Offset: 0x004FC315
		public void InvalidateListItem()
		{
			this.m_listItem = null;
		}

		// Token: 0x17003C02 RID: 15362
		// (get) Token: 0x0600C681 RID: 50817 RVA: 0x004FE11E File Offset: 0x004FC31E
		public string FileSystemObjectTypePropertyName
		{
			get
			{
				return SPEventManager.FileSystemObjectTypePropertyName;
			}
		}

		// Token: 0x0600C682 RID: 50818 RVA: 0x004FE125 File Offset: 0x004FC325
		internal void SetExternalNotificationMessage(byte[] notificationMessage)
		{
			this.m_externalNotificationMessage = notificationMessage;
		}

		// Token: 0x17003C03 RID: 15363
		// (get) Token: 0x0600C683 RID: 50819 RVA: 0x004FE12E File Offset: 0x004FC32E
		// (set) Token: 0x0600C684 RID: 50820 RVA: 0x004FE136 File Offset: 0x004FC336
		internal NameValueCollection ExternalNotificationHeaders { get; set; }

		// Token: 0x0600C685 RID: 50821 RVA: 0x004FE140 File Offset: 0x004FC340
		private void EnsureNotificationParser()
		{
			if (this.m_notificationParser == null)
			{
				SPList list = this.List;
				SPListDataSource dataSource = list.DataSource;
				NotificationParser notificationParser = NotificationParserFactory.GetNotificationParser(dataSource.Entity, dataSource.LobSystemInstance, this.ExternalNotificationHeaders, this.m_externalNotificationMessage);
				this.m_notificationParser = notificationParser;
			}
		}

		// Token: 0x0400805C RID: 32860
		[NonSerialized]
		private NotificationParser m_notificationParser;

		// Token: 0x0400805D RID: 32861
		[NonSerialized]
		private ItemEventReceiverParams m_itemEventParams;

		// Token: 0x0400805E RID: 32862
		[NonSerialized]
		private SPEventContext m_eventContext;

		// Token: 0x0400805F RID: 32863
		private bool m_versionless;

		// Token: 0x04008060 RID: 32864
		private string m_userDisplayName;

		// Token: 0x04008061 RID: 32865
		private string m_userLoginName;

		// Token: 0x04008062 RID: 32866
		private SPResourcePath m_webAbsPath;

		// Token: 0x04008063 RID: 32867
		private SPResourcePath m_webRelPath;

		// Token: 0x04008064 RID: 32868
		private string m_listTitle;

		// Token: 0x04008065 RID: 32869
		private Guid m_webId;

		// Token: 0x04008066 RID: 32870
		private Guid m_listId;

		// Token: 0x04008067 RID: 32871
		private int m_listItemId;

		// Token: 0x04008068 RID: 32872
		private Guid m_listItemGuid;

		// Token: 0x04008069 RID: 32873
		private Guid m_siteSubscriptionId;

		// Token: 0x0400806A RID: 32874
		private SPEventReceiverListItemVersionType m_listItemVersionType;

		// Token: 0x0400806B RID: 32875
		private int m_listItemVersion;

		// Token: 0x0400806C RID: 32876
		private SPResourcePath m_beforePath;

		// Token: 0x0400806D RID: 32877
		private SPResourcePath m_afterPath;

		// Token: 0x0400806E RID: 32878
		private byte[] m_externalNotificationMessage;

		// Token: 0x0400806F RID: 32879
		private bool m_restrictedList;

		// Token: 0x04008070 RID: 32880
		private string m_strUserAgent;

		// Token: 0x04008071 RID: 32881
		private string m_strAppPrincipal;

		// Token: 0x04008072 RID: 32882
		private SPItemEventDataCollection m_beforeProperties;

		// Token: 0x04008073 RID: 32883
		private SPItemEventDataCollection m_afterProperties;

		// Token: 0x04008074 RID: 32884
		[NonSerialized]
		private SPSite m_site;

		// Token: 0x04008075 RID: 32885
		[NonSerialized]
		private bool m_siteCreatedByThis;

		// Token: 0x04008076 RID: 32886
		[NonSerialized]
		private SPWeb m_web;

		// Token: 0x04008077 RID: 32887
		[NonSerialized]
		private SPList m_list;

		// Token: 0x04008078 RID: 32888
		[NonSerialized]
		private SPListItem m_listItem;
	}
}
