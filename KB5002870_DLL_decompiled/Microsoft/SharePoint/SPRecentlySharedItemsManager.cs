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

namespace Microsoft.SharePoint;

internal class SPRecentlySharedItemsManager : IDisposable
{
	private delegate void CodeToRunWithRetries();

	private const int s_ExpireTimeInDays = 1;

	private Guid m_SiteSubscriptionId;

	private bool m_EnsureSchema;

	private SPTenantStore m_TenantStore;

	private string m_MySiteHostUrl;

	private SPSite m_mySiteHost;

	private SPList m_RecentlySharedItemsList;

	private SPFolder m_TodayPartitionFolder;

	internal SPList RecentlySharedItemsList
	{
		get
		{
			if (m_RecentlySharedItemsList == null)
			{
				if (SPGlobal.IsSPO)
				{
					m_RecentlySharedItemsList = TenantStore.TryGetList("Recently Shared Items");
				}
				else if (!string.IsNullOrEmpty(MySiteHostUrl))
				{
					m_RecentlySharedItemsList = MySiteHost.RootWeb.Lists.TryGetList("Recently Shared Items");
				}
				else
				{
					ULS.SendTraceTag(16831459u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RecentlySharedItemsList: Cannot retrieve RSI list since MySiteHost site not found. ");
				}
			}
			return m_RecentlySharedItemsList;
		}
	}

	private SPTenantStore TenantStore
	{
		get
		{
			if (m_TenantStore == null)
			{
				ULS.SendTraceTag(5788315u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Instantiating SPTenantStore for site subscription '{0}'", m_SiteSubscriptionId);
				m_TenantStore = SPTenantStore.LoadFromSiteSubscriptionId(m_SiteSubscriptionId, useTenantStoreCache: false);
				if (m_EnsureSchema)
				{
					m_TenantStore.EnsureSiteFeatureUpgraded(SPRecentlySharedItemsFeatureReceiver.FeatureId);
				}
			}
			return m_TenantStore;
		}
	}

	private SPSite MySiteHost
	{
		get
		{
			if (m_mySiteHost == null)
			{
				m_mySiteHost = new SPSite(MySiteHostUrl, SPUserToken.SystemAccount);
			}
			return m_mySiteHost;
		}
	}

	private string MySiteHostUrl
	{
		get
		{
			if (m_MySiteHostUrl == null)
			{
				ULS.SendTraceTag(16831488u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Retrieving My Site Host URL");
				try
				{
					m_MySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(16831489u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPRecentlySharedItemsManager: Cannot retrieve My Site Host URL. Exception: {0}", ex);
				}
			}
			return m_MySiteHostUrl;
		}
	}

	internal static SPRecentlySharedItemsManager GetRecentlySharedItemsManager(Guid siteSubscriptionId)
	{
		return GetRecentlySharedItemsManager(siteSubscriptionId, ensureSchema: false);
	}

	internal static SPRecentlySharedItemsManager GetRecentlySharedItemsManager(Guid siteSubscriptionId, bool ensureSchema)
	{
		SPRecentlySharedItemsManager sPRecentlySharedItemsManager = new SPRecentlySharedItemsManager(siteSubscriptionId, ensureSchema);
		sPRecentlySharedItemsManager.Initialize();
		return sPRecentlySharedItemsManager;
	}

	private void Initialize()
	{
		if (m_RecentlySharedItemsList != null)
		{
			return;
		}
		using (new SPMonitoredScope("SPRecentlySharedItemsManager.get_RecentlySharedItemsList: Fetching Recently Shared Items List", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Get_TenantStore_RecentlySharedItemsList", TaggingUtilities.ReserveTag(5894669u), TaggingUtilities.ReserveTag(5894670u), TaggingUtilities.ReserveTag(5894671u));
			if (HasRecentlyStoredItemsStore())
			{
				m_RecentlySharedItemsList = RecentlySharedItemsList;
				if (m_RecentlySharedItemsList == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5894672u), "RSI List not found.");
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8941963u), "SPRecentlySharedItemsManager: Can not find where RSI List stores. ");
			}
		}
	}

	private bool HasRecentlyStoredItemsStore()
	{
		if (SPGlobal.IsSPO)
		{
			if (TenantStore != null)
			{
				ULS.SendTraceTag(16831455u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RecentlySharedItemsList: TenantStore instantiated. ");
				return true;
			}
			ULS.SendTraceTag(16831456u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RecentlySharedItemsList: TenantStore could not be instantiated for SPO. ");
			return false;
		}
		if (!string.IsNullOrEmpty(MySiteHostUrl))
		{
			ULS.SendTraceTag(16831457u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RecentlySharedItemsList: MySiteHost site found. ");
			return true;
		}
		ULS.SendTraceTag(16831458u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RecentlySharedItemsList: MySiteHost site not found for onPrem. ");
		return false;
	}

	private SPFolder GetTodayPartitionFolder()
	{
		string text = DateTime.Now.ToString("yyyyMMdd");
		if (m_TodayPartitionFolder == null || !m_TodayPartitionFolder.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				m_TodayPartitionFolder = RecentlySharedItemsList.ParentWeb.GetFolder(RecentlySharedItemsList.RootFolderUrl + "/" + text);
			}
			catch (ArgumentException)
			{
			}
			if (m_TodayPartitionFolder == null || !m_TodayPartitionFolder.Exists)
			{
				ULS.SendTraceTag(5788308u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "TodayPartitionFolder: Creating partition folder '{0}' in list '{1}'.", text, RecentlySharedItemsList.RootFolder.Url);
				bool allowUnsafeUpdates = RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates;
				RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = true;
				try
				{
					m_TodayPartitionFolder = CreateRecentlySharedItemsPartitionFolder(text);
				}
				finally
				{
					RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}
		return m_TodayPartitionFolder;
	}

	private SPFolder CreateRecentlySharedItemsPartitionFolder(string folderName)
	{
		SPFolder sPFolder = null;
		using (new SPMonitoredScope("SPRecentlySharedItemsManager.CreateRecentlySharedItemsPartitionFolder: Creating new daily partition folder.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateRecentlySharedItemsPartitionFolder", TaggingUtilities.ReserveTag(5894677u), TaggingUtilities.ReserveTag(5894678u), TaggingUtilities.ReserveTag(5894679u));
			try
			{
				SPListItem sPListItem = RecentlySharedItemsList.Items.Add(RecentlySharedItemsList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, folderName);
				sPListItem.Update();
				sPFolder = sPListItem.Folder;
				sPReliabilityMonitor.Success();
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130245363)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5894680u), "Race condition creating RSI partition folder: " + folderName);
					ULS.SendTraceTag(5788310u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "CreateRecentlySharedItemsPartitionFolder: Another request created today partition folder '{0}' in list '{1}': {2}.", folderName, RecentlySharedItemsList.RootFolder.Url, ex);
					sPFolder = RecentlySharedItemsList.ParentWeb.GetFolder(RecentlySharedItemsList.RootFolderUrl + "/" + folderName);
					if (sPFolder == null || !sPFolder.Exists)
					{
						SPException ex2 = new SPException(string.Format(CultureInfo.InvariantCulture, "Failed to fetch '{0}' folder after concurrent create failure.", new object[1] { "Recently Shared Items" }));
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5894681u), ex2);
						throw ex2;
					}
				}
				else
				{
					ULS.SendTraceTag(5894682u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "CreateRecentlySharedItemsPartitionFolder: Failure creating new daily partition folder '{0}' in list '{1}'. Exception: {2}", folderName, RecentlySharedItemsList.RootFolder.Url, ex.ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794567u), ex);
				}
			}
		}
		return sPFolder;
	}

	private SPRecentlySharedItemsManager()
	{
		string text = "SPRecentlySharedItemsManager.ctor: parameterless constructor not supported - must provide site subscription id.";
		ULS.SendTraceTag(5788311u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, text);
		throw new InvalidOperationException(text);
	}

	private SPRecentlySharedItemsManager(Guid siteSubscriptionId, bool ensureSchema)
	{
		if (siteSubscriptionId == Guid.Empty && SPGlobal.IsSPO)
		{
			throw new ArgumentNullException("siteSubscriptionId");
		}
		m_SiteSubscriptionId = siteSubscriptionId;
		m_EnsureSchema = ensureSchema;
	}

	internal bool CacheRecentlySharedItem(SPListItem item, SPFieldUserValueCollection sharedWithUsersFieldValue, List<string> newlyAddedLoginNames)
	{
		bool result = false;
		SPListItem rsiItem = null;
		string name = string.Format(CultureInfo.InvariantCulture, "SPRecentlySharedItemsManager.CacheRecentlySharedItem: Caching recently shared item '{0}'", new object[1] { item.Url });
		using (new SPMonitoredScope(name, TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			SPReliabilityMonitor cacheMonitor = new SPReliabilityMonitor("CacheRecentlySharedItem", TaggingUtilities.ReserveTag(5894683u), TaggingUtilities.ReserveTag(5894684u), TaggingUtilities.ReserveTag(5894685u));
			try
			{
				if (RecentlySharedItemsList == null)
				{
					ULS.SendTraceTag(6299723u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "CacheRecentlySharedItem: RSI list does not exist.  Skipping caching item '{0}'", item.Url);
					cacheMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8778773u), "RSI list does not exist");
				}
				else
				{
					bool allowUnsafeUpdates = RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates;
					List<string> fieldsWithLongValue = new List<string>();
					try
					{
						RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = true;
						ParseSharedWithUsers(sharedWithUsersFieldValue, newlyAddedLoginNames, out var existingUsers, out var pendingUsers);
						using (new SPMonitoredScope("SPRecentlySharedItemsManager.CacheRecentlySharedItem: Writing cached item.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
						{
							RunWithConcurrencyRetries(delegate
							{
								rsiItem = FetchRecentlySharedItem(item);
								if (rsiItem == null)
								{
									rsiItem = RecentlySharedItemsList.Items.Add(GetTodayPartitionFolder().ServerRelativeUrl, SPFileSystemObjectType.File);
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
									CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl + "_Folder", item.Folder.ServerRelativeUrl, ref fieldsWithLongValue);
									rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl] = item.Folder.ServerRelativeUrl;
								}
								else if (item.File != null)
								{
									CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl + "_File", item.File.ServerRelativeUrl, ref fieldsWithLongValue);
									rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl] = item.File.ServerRelativeUrl;
								}
								CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath, (string)item.GetValue("EncodedAbsUrl"), ref fieldsWithLongValue);
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath] = (string)item.GetValue("EncodedAbsUrl");
								SPList parentList = item.ParentList;
								if (parentList != null)
								{
									string defaultViewUrl = parentList.DefaultViewUrl;
									if (!string.IsNullOrWhiteSpace(defaultViewUrl))
									{
										CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ParentListViewUrl, item.Web.Site.MakeFullUrl(defaultViewUrl), ref fieldsWithLongValue);
										rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ParentListViewUrl] = item.Web.Site.MakeFullUrl(defaultViewUrl);
									}
								}
								CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteUrl, item.Web.Site.Url, ref fieldsWithLongValue);
								CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedUrl, item.ServerRedirectedUrl, ref fieldsWithLongValue);
								CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedEmbedUrl, item.ServerRedirectedEmbedUrl, ref fieldsWithLongValue);
								CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedPreviewUrl, item.ServerRedirectedPreviewUrl, ref fieldsWithLongValue);
								CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ProgId, item.ProgId, ref fieldsWithLongValue);
								CheckLongTextValue("Title", item.Name, ref fieldsWithLongValue);
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteUrl] = item.Web.Site.Url;
								rsiItem["Web Url"] = item.Web.Url;
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedUrl] = item.ServerRedirectedUrl;
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedEmbedUrl] = item.ServerRedirectedEmbedUrl;
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedPreviewUrl] = item.ServerRedirectedPreviewUrl;
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ProgId] = item.ProgId;
								rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedWith] = existingUsers;
								rsiItem["PendingSharedWithUsersList"] = string.Join<string>(";", (IEnumerable<string>)pendingUsers);
								rsiItem["Title"] = item.Name;
								rsiItem["Modified"] = item.Web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)item["Modified"]);
								SPUserInfo value = default(SPUserInfo);
								List<string> fieldNames = new List<string> { "Editor" };
								Dictionary<string, SPUserInfo> userFieldsInfo = SPSharedWithUserCacheHelper.GetUserFieldsInfo(item, fieldNames);
								if (userFieldsInfo.TryGetValue("Editor", out value))
								{
									CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SourceItemModifiedBy, value.Email + " | " + value.Name + " | " + value.LoginName, ref fieldsWithLongValue);
									rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SourceItemModifiedBy] = value.Email + " | " + value.Name + " | " + value.LoginName;
								}
								if (rsiItem.Fields.GetFieldByDisplayName(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, bThrowException: false) != null)
								{
									CheckLongTextValue(SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, item.LinkingUrl, ref fieldsWithLongValue);
									rsiItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl] = item.LinkingUrl;
								}
								else
								{
									cacheMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8794568u), "LinkingUrl field does not exist on RSI");
								}
								ULS.SendTraceTag(5788313u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "CacheRecentlySharedItem: Successfully cached shared item '{0}'", item.Url);
								rsiItem.Update();
							});
							cacheMonitor.Success();
							result = true;
						}
					}
					catch (Exception ex)
					{
						if (fieldsWithLongValue.Count > 0)
						{
							cacheMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8778774u), ex, new Dictionary<string, object> { 
							{
								"FieldName",
								string.Join(",", fieldsWithLongValue.ToArray())
							} });
						}
						throw;
					}
					finally
					{
						RecentlySharedItemsList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5788314u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to cache recently shared item '{0}': {1}", item.Url, ex2.ToString());
				cacheMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8709014u), ex2);
			}
			finally
			{
				if (cacheMonitor != null)
				{
					((IDisposable)cacheMonitor).Dispose();
				}
			}
		}
		return result;
	}

	private void CheckLongTextValue(string fieldName, string fieldValue, ref List<string> longTextFields)
	{
		if (fieldValue != null && fieldValue.Length > 255)
		{
			longTextFields.Add(fieldName);
		}
	}

	private void ParseSharedWithUsers(SPFieldUserValueCollection sharedWithUsersFieldValue, List<string> newlyAddedLoginNames, out SPFieldUserValueCollection existingUsers, out List<string> pendingUsers)
	{
		existingUsers = new SPFieldUserValueCollection();
		pendingUsers = new List<string>();
		using (new SPMonitoredScope("SPRecentlySharedItemsManager.CacheRecentlySharedItem: Ensuring all users.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ParseSharedUsers", TaggingUtilities.ReserveTag(5894686u), TaggingUtilities.ReserveTag(5894687u), TaggingUtilities.ReserveTag(5894688u));
			try
			{
				Hashtable hashtable = new Hashtable();
				try
				{
					foreach (SPFieldUserValue item in sharedWithUsersFieldValue)
					{
						if (!string.IsNullOrEmpty(item.LoginName))
						{
							ULS.SendTraceTag(8709015u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found resolved user <name>'{0}'</name>", item.LoginName);
							hashtable[item.LoginName] = item.LoginName;
						}
						else
						{
							ULS.SendTraceTag(6689880u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found unresolved user '{0}': {1}", item.LookupId, item.LookupValue);
						}
					}
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794570u), ex);
					throw;
				}
				foreach (string newlyAddedLoginName in newlyAddedLoginNames)
				{
					ULS.SendTraceTag(6689881u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found user to resolve '{0}'", newlyAddedLoginName);
					hashtable[newlyAddedLoginName] = newlyAddedLoginName;
				}
				string[] array = new string[hashtable.Count];
				hashtable.Values.CopyTo(array, 0);
				SPUserCollection collectionCore;
				try
				{
					collectionCore = RecentlySharedItemsList.ParentWeb.AllUsers.GetCollectionCore(array.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794571u), ex2);
					throw;
				}
				string[] array2 = array;
				foreach (string text in array2)
				{
					ULS.SendTraceTag(8709016u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Checking if user can be resolved '{0}'", text);
					SPUser byLoginNoThrow = collectionCore.GetByLoginNoThrow(text);
					if (byLoginNoThrow == null)
					{
						ULS.SendTraceTag(8709017u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "User '{0}' does not yet exist.", text);
						pendingUsers.Add(text);
					}
					else
					{
						existingUsers.Add(new SPFieldUserValue(RecentlySharedItemsList.ParentWeb, byLoginNoThrow.ID, byLoginNoThrow.Name));
					}
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(8709018u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failure parsing shared with users: {0}", ex3.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8709019u), ex3);
				throw;
			}
		}
	}

	private SPListItem FetchRecentlySharedItem(SPListItem item)
	{
		SPListItem result = null;
		string name = string.Format(CultureInfo.InvariantCulture, "SPRecentlySharedItemsManager.FetchRecentlySharedItem: Fetching recently shared item from RSI list: {0}", new object[1] { item.Url });
		using (new SPMonitoredScope(name, TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			SPQuery sPQuery = new SPQuery();
			SPField sPField = RecentlySharedItemsList.Fields["SiteId"];
			SPField sPField2 = RecentlySharedItemsList.Fields["ItemUniqueId"];
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <ViewFields>\r\n                    <FieldRef Name='{0}' />\r\n                    <FieldRef Name='{2}' />\r\n                </ViewFields>\r\n                <Where>\r\n                    <And>\r\n                    <Eq>\r\n                        <FieldRef Name='{0}' />\r\n                        <Value Type='Guid'>{1}</Value>\r\n                    </Eq>\r\n                    <Eq>\r\n                        <FieldRef Name='{2}' />\r\n                        <Value Type='Guid'>{3}</Value>\r\n                    </Eq>\r\n                    </And>\r\n                </Where>\r\n            ", sPField2.InternalName, item.UniqueId.ToString("B"), sPField.InternalName, item.Web.Site.ID.ToString("B"));
			sPQuery.ViewAttributes = "Scope=\"Recursive\"";
			SPListItemCollection items = RecentlySharedItemsList.GetItems(sPQuery);
			if (items.Count > 0)
			{
				result = items[0];
			}
		}
		return result;
	}

	private void RunWithConcurrencyRetries(CodeToRunWithRetries codeToRunWithRetries)
	{
		RunWithRetries<SPConcurrencyException>(3, codeToRunWithRetries);
	}

	private void RunWithConcurrencyRetries(int maxAttempts, CodeToRunWithRetries codeToRunWithRetries)
	{
		RunWithRetries<SPConcurrencyException>(maxAttempts, codeToRunWithRetries);
	}

	private void RunWithRetries<T>(int maxAttempts, CodeToRunWithRetries codeToRunWithRetries)
	{
		//IL_001d: Expected O, but got Unknown
		if (maxAttempts < 2)
		{
			throw new ArgumentOutOfRangeException("maxAttempts");
		}
		int num = 1;
		while (true)
		{
			try
			{
				codeToRunWithRetries();
				break;
			}
			catch (RuntimeException ex)
			{
				RuntimeException ex2 = ex;
				ULS.SendTraceTag(8913229u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "RuntimeException on try [{0}].", num);
				if ((((Exception)(object)ex2).InnerException is T || SPUtility.IsSaveConflictException((Exception)(object)ex2)) && num++ < maxAttempts)
				{
					ULS.SendTraceTag(8913230u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Concurrent update exception updating item.  Will retry.");
					Thread.Sleep(5000);
					continue;
				}
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(8913231u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Non-runtime exception on try [{0}] [{1}].", num, ex3.GetType().ToString());
				if ((ex3 is T || SPUtility.IsSaveConflictException(ex3)) && num++ < maxAttempts)
				{
					ULS.SendTraceTag(8913232u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Concurrent update updating item.  Will retry.");
					Thread.Sleep(5000);
					continue;
				}
				throw;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (m_TenantStore != null)
			{
				m_TenantStore.Dispose();
				m_TenantStore = null;
			}
			if (m_mySiteHost != null)
			{
				m_mySiteHost.Dispose();
				m_mySiteHost = null;
			}
		}
	}
}
