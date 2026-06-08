using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001602 RID: 5634
	internal class SPRecentlySharedItemsManager : IDisposable
	{
		// Token: 0x0600E56B RID: 58731 RVA: 0x005A2BF7 File Offset: 0x005A0DF7
		internal static SPRecentlySharedItemsManager GetRecentlySharedItemsManager(Guid siteSubscriptionId)
		{
			return SPRecentlySharedItemsManager.GetRecentlySharedItemsManager(siteSubscriptionId, false);
		}

		// Token: 0x0600E56C RID: 58732 RVA: 0x005A2C00 File Offset: 0x005A0E00
		internal static SPRecentlySharedItemsManager GetRecentlySharedItemsManager(Guid siteSubscriptionId, bool ensureSchema)
		{
			SPRecentlySharedItemsManager sprecentlySharedItemsManager = new SPRecentlySharedItemsManager(siteSubscriptionId, ensureSchema);
			sprecentlySharedItemsManager.Initialize();
			return sprecentlySharedItemsManager;
		}

		// Token: 0x0600E56D RID: 58733 RVA: 0x005A2C1C File Offset: 0x005A0E1C
		private void Initialize()
		{
			if (this.m_RecentlySharedItemsList == null)
			{
				using (new SPMonitoredScope("SPRecentlySharedItemsManager.get_RecentlySharedItemsList: Fetching Recently Shared Items List", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter()
				}))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Get_TenantStore_RecentlySharedItemsList", TaggingUtilities.ReserveTag(5894669U), TaggingUtilities.ReserveTag(5894670U), TaggingUtilities.ReserveTag(5894671U), SPLogType.Engagement, null))
					{
						if (this.HasRecentlyStoredItemsStore())
						{
							this.m_RecentlySharedItemsList = this.RecentlySharedItemsList;
							if (this.m_RecentlySharedItemsList == null)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5894672U), "RSI List not found.", null);
							}
							else
							{
								spreliabilityMonitor.Success(null);
							}
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8941963U), "SPRecentlySharedItemsManager: Can not find where RSI List stores. ", null);
						}
					}
				}
			}
		}

		// Token: 0x0600E56E RID: 58734 RVA: 0x005A2D0C File Offset: 0x005A0F0C
		private bool HasRecentlyStoredItemsStore()
		{
			if (SPGlobal.IsSPO)
			{
				if (this.TenantStore != null)
				{
					ULS.SendTraceTag(16831455U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RecentlySharedItemsList: TenantStore instantiated. ");
					return true;
				}
				ULS.SendTraceTag(16831456U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RecentlySharedItemsList: TenantStore could not be instantiated for SPO. ");
				return false;
			}
			else
			{
				if (!string.IsNullOrEmpty(this.MySiteHostUrl))
				{
					ULS.SendTraceTag(16831457U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RecentlySharedItemsList: MySiteHost site found. ");
					return true;
				}
				ULS.SendTraceTag(16831458U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RecentlySharedItemsList: MySiteHost site not found for onPrem. ");
				return false;
			}
		}

		// Token: 0x17004610 RID: 17936
		// (get) Token: 0x0600E56F RID: 58735 RVA: 0x005A2D94 File Offset: 0x005A0F94
		internal SPList RecentlySharedItemsList
		{
			get
			{
				if (this.m_RecentlySharedItemsList == null)
				{
					if (SPGlobal.IsSPO)
					{
						this.m_RecentlySharedItemsList = this.TenantStore.TryGetList("Recently Shared Items");
					}
					else if (!string.IsNullOrEmpty(this.MySiteHostUrl))
					{
						this.m_RecentlySharedItemsList = this.MySiteHost.RootWeb.Lists.TryGetList("Recently Shared Items");
					}
					else
					{
						ULS.SendTraceTag(16831459U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RecentlySharedItemsList: Cannot retrieve RSI list since MySiteHost site not found. ");
					}
				}
				return this.m_RecentlySharedItemsList;
			}
		}

		// Token: 0x0600E570 RID: 58736 RVA: 0x005A2E14 File Offset: 0x005A1014
		private SPFolder GetTodayPartitionFolder()
		{
			string text = DateTime.Now.ToString("yyyyMMdd");
			if (this.m_TodayPartitionFolder != null)
			{
				if (this.m_TodayPartitionFolder.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					goto IL_00F0;
				}
			}
			try
			{
				this.m_TodayPartitionFolder = this.RecentlySharedItemsList.ParentWeb.GetFolder(this.RecentlySharedItemsList.RootFolderUrl + "/" + text);
			}
			catch (ArgumentException)
			{
			}
			if (this.m_TodayPartitionFolder == null || !this.m_TodayPartitionFolder.Exists)
			{
				ULS.SendTraceTag(5788308U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "TodayPartitionFolder: Creating partition folder '{0}' in list '{1}'.", new object[]
				{
					text,
					this.RecentlySharedItemsList.RootFolder.Url
				});
				bool allowUnsafeUpdates = this.RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates;
				this.RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = true;
				try
				{
					this.m_TodayPartitionFolder = this.CreateRecentlySharedItemsPartitionFolder(text);
				}
				finally
				{
					this.RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			IL_00F0:
			return this.m_TodayPartitionFolder;
		}

		// Token: 0x0600E571 RID: 58737 RVA: 0x005A2F34 File Offset: 0x005A1134
		private SPFolder CreateRecentlySharedItemsPartitionFolder(string folderName)
		{
			SPFolder spfolder = null;
			using (new SPMonitoredScope("SPRecentlySharedItemsManager.CreateRecentlySharedItemsPartitionFolder: Creating new daily partition folder.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateRecentlySharedItemsPartitionFolder", TaggingUtilities.ReserveTag(5894677U), TaggingUtilities.ReserveTag(5894678U), TaggingUtilities.ReserveTag(5894679U), SPLogType.Engagement, null))
				{
					try
					{
						SPListItem splistItem = this.RecentlySharedItemsList.Items.Add(this.RecentlySharedItemsList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, folderName);
						splistItem.Update();
						spfolder = splistItem.Folder;
						spreliabilityMonitor.Success(null);
					}
					catch (SPException ex)
					{
						if (ex.ErrorCode == -2130245363)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5894680U), "Race condition creating RSI partition folder: " + folderName, null);
							ULS.SendTraceTag(5788310U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "CreateRecentlySharedItemsPartitionFolder: Another request created today partition folder '{0}' in list '{1}': {2}.", new object[]
							{
								folderName,
								this.RecentlySharedItemsList.RootFolder.Url,
								ex
							});
							spfolder = this.RecentlySharedItemsList.ParentWeb.GetFolder(this.RecentlySharedItemsList.RootFolderUrl + "/" + folderName);
							if (spfolder == null || !spfolder.Exists)
							{
								SPException ex2 = new SPException(string.Format(CultureInfo.InvariantCulture, "Failed to fetch '{0}' folder after concurrent create failure.", new object[] { "Recently Shared Items" }));
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5894681U), ex2, null);
								throw ex2;
							}
						}
						else
						{
							ULS.SendTraceTag(5894682U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "CreateRecentlySharedItemsPartitionFolder: Failure creating new daily partition folder '{0}' in list '{1}'. Exception: {2}", new object[]
							{
								folderName,
								this.RecentlySharedItemsList.RootFolder.Url,
								ex.ToString()
							});
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794567U), ex, null);
						}
					}
				}
			}
			return spfolder;
		}

		// Token: 0x0600E572 RID: 58738 RVA: 0x005A3174 File Offset: 0x005A1374
		private SPRecentlySharedItemsManager()
		{
			string text = "SPRecentlySharedItemsManager.ctor: parameterless constructor not supported - must provide site subscription id.";
			ULS.SendTraceTag(5788311U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x0600E573 RID: 58739 RVA: 0x005A31A5 File Offset: 0x005A13A5
		private SPRecentlySharedItemsManager(Guid siteSubscriptionId, bool ensureSchema)
		{
			if (siteSubscriptionId == Guid.Empty && SPGlobal.IsSPO)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			this.m_SiteSubscriptionId = siteSubscriptionId;
			this.m_EnsureSchema = ensureSchema;
		}

		// Token: 0x0600E574 RID: 58740 RVA: 0x005A3A3C File Offset: 0x005A1C3C
		internal bool CacheRecentlySharedItem(SPListItem item, SPFieldUserValueCollection sharedWithUsersFieldValue, List<string> newlyAddedLoginNames)
		{
			bool flag = false;
			SPListItem rsiItem = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPRecentlySharedItemsManager.CacheRecentlySharedItem: Caching recently shared item '{0}'", new object[] { item.Url });
			using (new SPMonitoredScope(text, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				using (SPReliabilityMonitor cacheMonitor = new SPReliabilityMonitor("CacheRecentlySharedItem", TaggingUtilities.ReserveTag(5894683U), TaggingUtilities.ReserveTag(5894684U), TaggingUtilities.ReserveTag(5894685U), SPLogType.Engagement, null))
				{
					try
					{
						if (this.RecentlySharedItemsList == null)
						{
							ULS.SendTraceTag(6299723U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "CacheRecentlySharedItem: RSI list does not exist.  Skipping caching item '{0}'", new object[] { item.Url });
							cacheMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8778773U), "RSI list does not exist", null);
						}
						else
						{
							bool allowUnsafeUpdates = this.RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates;
							List<string> fieldsWithLongValue = new List<string>();
							try
							{
								this.RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = true;
								SPFieldUserValueCollection existingUsers;
								List<string> pendingUsers;
								this.ParseSharedWithUsers(sharedWithUsersFieldValue, newlyAddedLoginNames, out existingUsers, out pendingUsers);
								using (new SPMonitoredScope("SPRecentlySharedItemsManager.CacheRecentlySharedItem: Writing cached item.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
								{
									new SPExecutionTimeCounter(),
									new SPSqlQueryCounter()
								}))
								{
									this.RunWithConcurrencyRetries(delegate
									{
										rsiItem = this.FetchRecentlySharedItem(item);
										if (rsiItem == null)
										{
											rsiItem = this.RecentlySharedItemsList.Items.Add(this.GetTodayPartitionFolder().ServerRelativeUrl, SPFileSystemObjectType.File);
										}
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ItemUniqueId] = item.UniqueId;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.WebId] = item.Web.ID;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteId] = item.Web.Site.ID;
										rsiItem["ListId"] = item.ParentList.ID;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedDate] = DateTime.Now;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.FileSystemObjectType] = item.FileSystemObjectType;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ItemId] = item.ID;
										if (item.Folder != null)
										{
											this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl + "_Folder", item.Folder.ServerRelativeUrl, ref fieldsWithLongValue);
											rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl] = item.Folder.ServerRelativeUrl;
										}
										else if (item.File != null)
										{
											this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl + "_File", item.File.ServerRelativeUrl, ref fieldsWithLongValue);
											rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl] = item.File.ServerRelativeUrl;
										}
										this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath, (string)item.GetValue("EncodedAbsUrl"), ref fieldsWithLongValue);
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath] = (string)item.GetValue("EncodedAbsUrl");
										SPList parentList = item.ParentList;
										if (parentList != null)
										{
											string defaultViewUrl = parentList.DefaultViewUrl;
											if (!string.IsNullOrWhiteSpace(defaultViewUrl))
											{
												this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ParentListViewUrl, item.Web.Site.MakeFullUrl(defaultViewUrl), ref fieldsWithLongValue);
												rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ParentListViewUrl] = item.Web.Site.MakeFullUrl(defaultViewUrl);
											}
										}
										this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteUrl, item.Web.Site.Url, ref fieldsWithLongValue);
										this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedUrl, item.ServerRedirectedUrl, ref fieldsWithLongValue);
										this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedEmbedUrl, item.ServerRedirectedEmbedUrl, ref fieldsWithLongValue);
										this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedPreviewUrl, item.ServerRedirectedPreviewUrl, ref fieldsWithLongValue);
										this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ProgId, item.ProgId, ref fieldsWithLongValue);
										this.CheckLongTextValue("Title", item.Name, ref fieldsWithLongValue);
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteUrl] = item.Web.Site.Url;
										rsiItem["Web Url"] = item.Web.Url;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedUrl] = item.ServerRedirectedUrl;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedEmbedUrl] = item.ServerRedirectedEmbedUrl;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedPreviewUrl] = item.ServerRedirectedPreviewUrl;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ProgId] = item.ProgId;
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedWith] = existingUsers;
										rsiItem["PendingSharedWithUsersList"] = string.Join<string>(";", pendingUsers);
										rsiItem["Title"] = item.Name;
										rsiItem["Modified"] = item.Web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)item["Modified"]);
										SPUserInfo spuserInfo = default(SPUserInfo);
										List<string> list = new List<string> { "Editor" };
										Dictionary<string, SPUserInfo> userFieldsInfo = SPSharedWithUserCacheHelper.GetUserFieldsInfo(item, list);
										if (userFieldsInfo.TryGetValue("Editor", out spuserInfo))
										{
											this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SourceItemModifiedBy, string.Concat(new string[] { spuserInfo.Email, " | ", spuserInfo.Name, " | ", spuserInfo.LoginName }), ref fieldsWithLongValue);
											rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SourceItemModifiedBy] = string.Concat(new string[] { spuserInfo.Email, " | ", spuserInfo.Name, " | ", spuserInfo.LoginName });
										}
										if (rsiItem.Fields.GetFieldByDisplayName(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, false) != null)
										{
											this.CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, item.LinkingUrl, ref fieldsWithLongValue);
											rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl] = item.LinkingUrl;
										}
										else
										{
											cacheMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8794568U), "LinkingUrl field does not exist on RSI", null);
										}
										ULS.SendTraceTag(5788313U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "CacheRecentlySharedItem: Successfully cached shared item '{0}'", new object[] { item.Url });
										rsiItem.Update();
									});
									cacheMonitor.Success(null);
									flag = true;
								}
							}
							catch (Exception ex)
							{
								if (fieldsWithLongValue.Count > 0)
								{
									cacheMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8778774U), ex, new Dictionary<string, object> { 
									{
										"FieldName",
										string.Join(",", fieldsWithLongValue.ToArray())
									} });
								}
								throw;
							}
							finally
							{
								this.RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(5788314U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to cache recently shared item '{0}': {1}", new object[]
						{
							item.Url,
							ex2.ToString()
						});
						cacheMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8709014U), ex2, null);
					}
				}
			}
			return flag;
		}

		// Token: 0x0600E575 RID: 58741 RVA: 0x005A3D9C File Offset: 0x005A1F9C
		private void CheckLongTextValue(string fieldName, string fieldValue, ref List<string> longTextFields)
		{
			if (fieldValue != null && fieldValue.Length > 255)
			{
				longTextFields.Add(fieldName);
			}
		}

		// Token: 0x0600E576 RID: 58742 RVA: 0x005A3DB8 File Offset: 0x005A1FB8
		private void ParseSharedWithUsers(SPFieldUserValueCollection sharedWithUsersFieldValue, List<string> newlyAddedLoginNames, out SPFieldUserValueCollection existingUsers, out List<string> pendingUsers)
		{
			existingUsers = new SPFieldUserValueCollection();
			pendingUsers = new List<string>();
			using (new SPMonitoredScope("SPRecentlySharedItemsManager.CacheRecentlySharedItem: Ensuring all users.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ParseSharedUsers", TaggingUtilities.ReserveTag(5894686U), TaggingUtilities.ReserveTag(5894687U), TaggingUtilities.ReserveTag(5894688U), SPLogType.Engagement, null))
				{
					try
					{
						Hashtable hashtable = new Hashtable();
						try
						{
							foreach (SPFieldUserValue spfieldUserValue in sharedWithUsersFieldValue)
							{
								if (!string.IsNullOrEmpty(spfieldUserValue.LoginName))
								{
									ULS.SendTraceTag(8709015U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found resolved user <name>'{0}'</name>", new object[] { spfieldUserValue.LoginName });
									hashtable[spfieldUserValue.LoginName] = spfieldUserValue.LoginName;
								}
								else
								{
									ULS.SendTraceTag(6689880U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found unresolved user '{0}': {1}", new object[] { spfieldUserValue.LookupId, spfieldUserValue.LookupValue });
								}
							}
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794570U), ex, null);
							throw;
						}
						foreach (string text in newlyAddedLoginNames)
						{
							ULS.SendTraceTag(6689881U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found user to resolve '{0}'", new object[] { text });
							hashtable[text] = text;
						}
						string[] array = new string[hashtable.Count];
						hashtable.Values.CopyTo(array, 0);
						SPUserCollection collectionCore;
						try
						{
							collectionCore = this.RecentlySharedItemsList.ParentWeb.AllUsers.GetCollectionCore(array.ToArray<string>(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794571U), ex2, null);
							throw;
						}
						foreach (string text2 in array)
						{
							ULS.SendTraceTag(8709016U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Checking if user can be resolved '{0}'", new object[] { text2 });
							SPUser byLoginNoThrow = collectionCore.GetByLoginNoThrow(text2);
							if (byLoginNoThrow == null)
							{
								ULS.SendTraceTag(8709017U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "User '{0}' does not yet exist.", new object[] { text2 });
								pendingUsers.Add(text2);
							}
							else
							{
								existingUsers.Add(new SPFieldUserValue(this.RecentlySharedItemsList.ParentWeb, byLoginNoThrow.ID, byLoginNoThrow.Name));
							}
						}
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(8709018U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failure parsing shared with users: {0}", new object[] { ex3.ToString() });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8709019U), ex3, null);
						throw;
					}
				}
			}
		}

		// Token: 0x0600E577 RID: 58743 RVA: 0x005A416C File Offset: 0x005A236C
		private SPListItem FetchRecentlySharedItem(SPListItem item)
		{
			SPListItem splistItem = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPRecentlySharedItemsManager.FetchRecentlySharedItem: Fetching recently shared item from RSI list: {0}", new object[] { item.Url });
			using (new SPMonitoredScope(text, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				SPQuery spquery = new SPQuery();
				SPField spfield = this.RecentlySharedItemsList.Fields["SiteId"];
				SPField spfield2 = this.RecentlySharedItemsList.Fields["ItemUniqueId"];
				spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <ViewFields>\r\n                    <FieldRef Name='{0}' />\r\n                    <FieldRef Name='{2}' />\r\n                </ViewFields>\r\n                <Where>\r\n                    <And>\r\n                    <Eq>\r\n                        <FieldRef Name='{0}' />\r\n                        <Value Type='Guid'>{1}</Value>\r\n                    </Eq>\r\n                    <Eq>\r\n                        <FieldRef Name='{2}' />\r\n                        <Value Type='Guid'>{3}</Value>\r\n                    </Eq>\r\n                    </And>\r\n                </Where>\r\n            ", new object[]
				{
					spfield2.InternalName,
					item.UniqueId.ToString("B"),
					spfield.InternalName,
					item.Web.Site.ID.ToString("B")
				});
				spquery.ViewAttributes = "Scope=\"Recursive\"";
				SPListItemCollection items = this.RecentlySharedItemsList.GetItems(spquery);
				if (items.Count > 0)
				{
					splistItem = items[0];
				}
			}
			return splistItem;
		}

		// Token: 0x17004611 RID: 17937
		// (get) Token: 0x0600E578 RID: 58744 RVA: 0x005A42B4 File Offset: 0x005A24B4
		private SPTenantStore TenantStore
		{
			get
			{
				if (this.m_TenantStore == null)
				{
					ULS.SendTraceTag(5788315U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Instantiating SPTenantStore for site subscription '{0}'", new object[] { this.m_SiteSubscriptionId });
					this.m_TenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.m_SiteSubscriptionId, false);
					if (this.m_EnsureSchema)
					{
						this.m_TenantStore.EnsureSiteFeatureUpgraded(SPRecentlySharedItemsFeatureReceiver.FeatureId);
					}
				}
				return this.m_TenantStore;
			}
		}

		// Token: 0x17004612 RID: 17938
		// (get) Token: 0x0600E579 RID: 58745 RVA: 0x005A4325 File Offset: 0x005A2525
		private SPSite MySiteHost
		{
			get
			{
				if (this.m_mySiteHost == null)
				{
					this.m_mySiteHost = new SPSite(this.MySiteHostUrl, SPUserToken.SystemAccount);
				}
				return this.m_mySiteHost;
			}
		}

		// Token: 0x17004613 RID: 17939
		// (get) Token: 0x0600E57A RID: 58746 RVA: 0x005A434C File Offset: 0x005A254C
		private string MySiteHostUrl
		{
			get
			{
				if (this.m_MySiteHostUrl == null)
				{
					ULS.SendTraceTag(16831488U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Retrieving My Site Host URL");
					try
					{
						this.m_MySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(16831489U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPRecentlySharedItemsManager: Cannot retrieve My Site Host URL. Exception: {0}", new object[] { ex });
					}
				}
				return this.m_MySiteHostUrl;
			}
		}

		// Token: 0x0600E57B RID: 58747 RVA: 0x005A43C0 File Offset: 0x005A25C0
		private void RunWithConcurrencyRetries(SPRecentlySharedItemsManager.CodeToRunWithRetries codeToRunWithRetries)
		{
			this.RunWithRetries<SPConcurrencyException>(3, codeToRunWithRetries);
		}

		// Token: 0x0600E57C RID: 58748 RVA: 0x005A43CA File Offset: 0x005A25CA
		private void RunWithConcurrencyRetries(int maxAttempts, SPRecentlySharedItemsManager.CodeToRunWithRetries codeToRunWithRetries)
		{
			this.RunWithRetries<SPConcurrencyException>(maxAttempts, codeToRunWithRetries);
		}

		// Token: 0x0600E57D RID: 58749 RVA: 0x005A43D4 File Offset: 0x005A25D4
		private void RunWithRetries<T>(int maxAttempts, SPRecentlySharedItemsManager.CodeToRunWithRetries codeToRunWithRetries)
		{
			if (maxAttempts < 2)
			{
				throw new ArgumentOutOfRangeException("maxAttempts");
			}
			int num = 1;
			try
			{
				IL_0011:
				codeToRunWithRetries();
			}
			catch (RuntimeException ex)
			{
				ULS.SendTraceTag(8913229U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "RuntimeException on try [{0}].", new object[] { num });
				if ((ex.InnerException is T || SPUtility.IsSaveConflictException(ex)) && num++ < maxAttempts)
				{
					ULS.SendTraceTag(8913230U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Concurrent update exception updating item.  Will retry.");
					Thread.Sleep(5000);
					goto IL_0011;
				}
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8913231U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Non-runtime exception on try [{0}] [{1}].", new object[]
				{
					num,
					ex2.GetType().ToString()
				});
				if ((ex2 is T || SPUtility.IsSaveConflictException(ex2)) && num++ < maxAttempts)
				{
					ULS.SendTraceTag(8913232U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Concurrent update updating item.  Will retry.");
					Thread.Sleep(5000);
					goto IL_0011;
				}
				throw;
			}
		}

		// Token: 0x0600E57E RID: 58750 RVA: 0x005A44FC File Offset: 0x005A26FC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600E57F RID: 58751 RVA: 0x005A450B File Offset: 0x005A270B
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.m_TenantStore != null)
				{
					this.m_TenantStore.Dispose();
					this.m_TenantStore = null;
				}
				if (this.m_mySiteHost != null)
				{
					this.m_mySiteHost.Dispose();
					this.m_mySiteHost = null;
				}
			}
		}

		// Token: 0x0400907A RID: 36986
		private const int s_ExpireTimeInDays = 1;

		// Token: 0x0400907B RID: 36987
		private Guid m_SiteSubscriptionId;

		// Token: 0x0400907C RID: 36988
		private bool m_EnsureSchema;

		// Token: 0x0400907D RID: 36989
		private SPTenantStore m_TenantStore;

		// Token: 0x0400907E RID: 36990
		private string m_MySiteHostUrl;

		// Token: 0x0400907F RID: 36991
		private SPSite m_mySiteHost;

		// Token: 0x04009080 RID: 36992
		private SPList m_RecentlySharedItemsList;

		// Token: 0x04009081 RID: 36993
		private SPFolder m_TodayPartitionFolder;

		// Token: 0x02001603 RID: 5635
		// (Invoke) Token: 0x0600E581 RID: 58753
		private delegate void CodeToRunWithRetries();
	}
}
