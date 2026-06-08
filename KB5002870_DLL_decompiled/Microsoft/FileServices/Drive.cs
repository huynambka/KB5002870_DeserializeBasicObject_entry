using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.FileServices.CommandsApi;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.FileHandlerApi;
using Microsoft.FileServices.SitesApi;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom;
using Microsoft.Vroom.Helpers;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "drive", RequiredRight = ResourceRight.None, ServerTypeId = "7FE81411-A3BF-48C2-AC2A-CBE7AFA5FE04", EntityKeyPropertyNames = "Id", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Drive : BaseItem, IDisposable
{
	private static readonly Guid GroupSWMKillswitch = Guid.Parse("{2F0EAEB7-7F3E-4E62-9B9F-B7F6C5715344}");

	private static readonly Guid AllowExternalKillswitch = Guid.Parse("7EFC8D21-EF62-40F8-A800-735EBAC2CCCF");

	private static readonly Guid SWMUserNameMatchKillSwitch = Guid.Parse("6C5A758D-C2BC-46F0-B046-8D8DB5399FC8");

	private static readonly Guid SiteTemplateIdKillSwitch = Guid.Parse("E90C2B9C-A524-424A-B2D2-41836E79AA6E");

	private static readonly Guid SWMItemDateTimeUTCKillSwitch = Guid.Parse("BC0415C6-D9E9-484E-9BB1-0683AFC6844D");

	private readonly Lazy<Dictionary<string, string>> m_specialFolderMap;

	private ItemEntitySet m_cachedItems;

	private bool m_disposed;

	private SpecialFoldersEntitySet m_specialFolders;

	private TrackedItemEntitySet m_trackedItems;

	private static readonly Guid FilterByQueryIdKillSwitch = Guid.Parse("683fedce-0667-474b-8b8c-67fb93336fac");

	private static readonly Guid DoNotIncludeEmptyParensKillSwitch = Guid.Parse("494e0fa7-8bd6-4f6c-8360-a7201d15dfa2");

	private static readonly Guid UseListWrapperForSpecialFolderLookupKillSwitch = Guid.Parse("a880a410-a290-4c27-aee6-c4b60669e83d");

	[ClientCallable(Name = "driveType", RequiredRight = ResourceRight.None)]
	public string DriveType => FileServiceHelper.GetDriveType(WebWrapper.WebTemplateId);

	[ClientCallableProperty(Name = "sharePointIds", ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None, SetProperty = false)]
	public SharepointIdFacet SharePointIds { get; private set; }

	[ClientCallable(Name = "apps", RequiredRight = ResourceRight.None)]
	public DriveAppEntitySet Apps
	{
		get
		{
			throw new NotSupportedFileServiceException(MonitoringDataProvider.AppsMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Apps are not supported in this environment.");
		}
	}

	[ClientCallable(Name = "special", RequiredRight = ResourceRight.None)]
	public SpecialFoldersEntitySet Special
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("Drive.Special"))
			{
				if (m_specialFolders == null)
				{
					m_specialFolders = GetSpecialFolders();
				}
				return m_specialFolders;
			}
		}
	}

	[ClientCallable(Name = "appdata", RequiredRight = ResourceRight.None)]
	public FileSystemItem AppData
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("Drive.AppData"))
			{
				SPList appFilesCatalog = null;
				SPListItem appDataItem = FileServiceHelper.GetAppDataItem(this, out appFilesCatalog);
				Drive drive = new Drive(appFilesCatalog.ParentWeb.Site, appFilesCatalog.ParentWeb, (SPDocumentLibrary)(object)((appFilesCatalog is SPDocumentLibrary) ? appFilesCatalog : null), isDefault: false);
				ItemEntitySet parentEntitySet = new ItemEntitySet(drive, appFilesCatalog, appFilesCatalog.RootFolder.ServerRelativeUrl, string.Empty, FileSystemItemIdType.CompositeId, FileSystemItem.GetFolderItemReference(drive, appFilesCatalog.RootFolder, appFilesCatalog.ParentWeb.Site.ID, appFilesCatalog.ParentWeb.ID), appFilesCatalog.RootFolder);
				return FileServiceHelper.FileSystemItemFromListItem(drive, appFilesCatalog, appDataItem, ((SPItem)appDataItem).ID.ToString(), isRoot: false, parentEntitySet);
			}
		}
	}

	[ClientCallable(Name = "system", RequiredRight = ResourceRight.None)]
	public SystemFacet System { get; set; }

	[ClientCallable(Name = "trackedItems", RequiredRight = ResourceRight.None)]
	public TrackedItemEntitySet TrackedItems
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("Drive.TrackedItem"))
			{
				if (m_trackedItems == null)
				{
					try
					{
						m_trackedItems = new TrackedItemEntitySet(this);
					}
					catch (Exception ex)
					{
						SPTracer.Instance.SendTraceTag(20190178u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, ex.ToString());
						throw;
					}
				}
				return m_trackedItems;
			}
		}
	}

	[ClientCallable(Name = "items", RequiredRight = ResourceRight.None)]
	public ItemEntitySet Items
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("Drive.Items"))
			{
				if (m_cachedItems == null)
				{
					m_cachedItems = GetItems();
				}
				return m_cachedItems;
			}
		}
	}

	[ClientCallable(Name = "list", RequiredRight = ResourceRight.None)]
	public List SitesApiList => new List(new Site(useLegacyBetaBehavior: false, new SPSiteWrapper(Site), new SPWebWrapper(Web)), new SPListWrapper(List));

	[ClientCallable(Name = "owner", RequiredRight = ResourceRight.None)]
	public IdentitySet Owner
	{
		get
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Expected O, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected O, but got Unknown
			CodeToRunElevated val = null;
			IdentitySet owner = null;
			try
			{
				owner = FileServiceHelper.GetOwnerIdentitySet(Site);
			}
			catch (UnauthorizedAccessException ex)
			{
				if (SPAppRequestContext.PeekCurrent() == null)
				{
					SPTracer.Instance.SendTraceTag(7647644u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Drive.Owner access from user denied: {0}", ex.ToString());
				}
				else if (FileServiceHelper.IsVroomScopeAppOnlyRequest() && ((SPSecurableObject)List).DoesUserHavePermissions((SPBasePermissions)1))
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							//IL_0016: Expected O, but got Unknown
							SPSite val3 = new SPSite(Site.ID);
							try
							{
								owner = FileServiceHelper.GetOwnerIdentitySet(val3);
							}
							catch (UnauthorizedAccessException ex3)
							{
								SPTracer.Instance.SendTraceTag(21762202u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Drive.Owner access from apponly call denied: {0}", ex3.ToString());
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				else if (FeatureHelper.Instance.IsKilled(FileServiceConstants.AuthZChecksKillSwitch, "05/29/2018", "AuthZChecksKillSwitch") || ((SPSecurableObject)List).DoesUserHavePermissions((SPBasePermissions)1))
				{
					using (SPSecurity.CreateAppPrincipalSuppressionScope())
					{
						SPSite val2 = new SPSite(Site.ID);
						try
						{
							owner = FileServiceHelper.GetOwnerIdentitySet(val2);
						}
						catch (UnauthorizedAccessException ex2)
						{
							SPTracer.Instance.SendTraceTag(7647645u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Drive.Owner access from app denied: {0}", ex2.ToString());
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
				else
				{
					SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Drive.Owner access from app denied: {0}", ex.ToString());
				}
			}
			return owner;
		}
	}

	[ClientCallable(Name = "quota", RequiredRight = ResourceRight.None)]
	public DriveQuota Quota => new DriveQuota(Site, List);

	[ClientCallableProperty(Name = "commands", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public Commands Commands
	{
		get
		{
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2CommandsApi))
			{
				SPTracer.Instance.SendTraceTag(19929240u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "File service V2 commands api is not enabled, returning null.");
				return null;
			}
			return new Commands(this);
		}
	}

	internal SPList List => ((SPListWrapper)ListWrapper).WrappedList;

	internal ISPListWrapper ListWrapper { get; private set; }

	internal SPSite Site => ((SPSiteWrapper)SiteWrapper).WrappedSite;

	internal ISPSiteWrapper SiteWrapper { get; private set; }

	internal Uri UrlPath { get; private set; }

	internal SPWeb Web => ((SPWebWrapper)WebWrapper).WrappedWeb;

	internal ISPWebWrapper WebWrapper { get; private set; }

	internal Dictionary<string, string> SpecialFoldersMap => m_specialFolderMap.Value;

	[ClientCallableProperty(Name = "activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public ActivityEntitySet Activities
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomDriveActivities))
			{
				return null;
			}
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DriveActivitiesMonitoringData.APIName, TaggingUtilities.ReserveTag(23356495u), TaggingUtilities.ReserveTag(23356496u), TaggingUtilities.ReserveTag(23356497u), (Enum)(object)(SPComponentId)51, (Enum)(object)(SPFeatureId)148, (Enum)(object)(SPOperationId)1225, (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				ActivityEntitySet activityEntitySet = null;
				try
				{
					activityEntitySet = new ActivityEntitySet(List);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
				catch (Exception ex)
				{
					SPTracer.Instance.SendTraceTag(23356498u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Drive.Activities: Exception while getting Drive Activities. Exception: [{0}]", ex);
					Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveActivitiesMonitoringData, ex, val);
					if (ex2 != null)
					{
						throw ex2;
					}
					throw;
				}
				return activityEntitySet;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal Drive(SPSite site, SPWeb web, SPDocumentLibrary documentLibrary, bool isDefault)
		: this((ISPSiteWrapper)new SPSiteWrapper(site), (ISPWebWrapper)new SPWebWrapper(web), (ISPListWrapper)new SPListWrapper((SPList)(object)documentLibrary), isDefault)
	{
	}

	internal Drive(ISPSiteWrapper siteWrapper, ISPWebWrapper webWrapper, ISPListWrapper listWrapper, bool isDefault)
	{
		if (siteWrapper == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'siteWrapper' was not provided.");
		}
		if (webWrapper == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'webWrapper' was not provided.");
		}
		if (listWrapper == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'listWrapper' was not provided.");
		}
		ListWrapper = listWrapper;
		SiteWrapper = siteWrapper;
		WebWrapper = webWrapper;
		WebWrapper.IncludeStorageMetrics = true;
		AssertCrossSiteAccess();
		Id = DriveIdHelper.Encode(SiteWrapper.ID, WebWrapper.ID, ListWrapper.Id);
		if (!FileServiceHelper.IsPersonalSite(WebWrapper))
		{
			Name = ListWrapper.PeekTitle;
		}
		else
		{
			Name = "OneDrive";
			if (!string.IsNullOrEmpty(SiteWrapper.SiteSubscriptionName))
			{
				Name = "OneDrive - " + SiteWrapper.SiteSubscriptionName;
			}
		}
		ISPUserWrapper creator = ListWrapper.Creator;
		if (creator != null)
		{
			CreatedBy = new IdentitySet(creator);
		}
		CreatedDateTime = ListWrapper.Created;
		if (ListWrapper.Modifier != null)
		{
			LastModifiedBy = new IdentitySet(ListWrapper.Modifier);
		}
		Description = ListWrapper.Description;
		LastModifiedDateTime = ListWrapper.Modified;
		WebUrl = ListWrapper.Url;
		string text = null;
		text = ((!isDefault) ? ("drives/" + Id) : "drive");
		string tenantId = string.Empty;
		try
		{
			SPTenantStore val = SPTenantStore.TryLoadFromSiteSubscriptionId(SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId), true);
			if (val != null)
			{
				tenantId = val.CompanyId.ToString();
				val.Dispose();
			}
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24479808u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Drive: SiteSubscriptionId is not available. " + ex.ToString());
		}
		SharePointIds = new SharepointIdFacet(SiteWrapper.ID.ToString(), WebWrapper.ID.ToString(), ListWrapper.Id.ToString(), null, null, WebWrapper.Url);
		SharePointIds.TenantId = tenantId;
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AlignSystemDefinitionWithVroomKillSwitch, "20180406", "AlignSystemDefinitionWithVroomKillSwitch"))
		{
			if (ListWrapper.IsSystemList)
			{
				System = new SystemFacet();
			}
		}
		else if (ListWrapper.WebRelativePath != (SPResourcePath)null && VroomSPConstants.SystemDocumentLibraryWebRelativePaths.Contains(ListWrapper.WebRelativePath.DecodedUrl))
		{
			System = new SystemFacet();
		}
		UrlPath = new Uri(text, UriKind.Relative);
		m_specialFolderMap = new Lazy<Dictionary<string, string>>(CreateSpecialFoldersMap);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "getPreAuthorizedUrls", RequiredRight = ResourceRight.None)]
	public List<string> GetPreAuthorizedUrls(List<string> items)
	{
		throw new NotSupportedFileServiceException(MonitoringDataProvider.GetPreAuthorizedUrlsMonitoringData, exposeMessageToClient: true, isExpected: true, null, "GetPreAuthorizedUrls is not supported in this environment");
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "search", RequiredRight = ResourceRight.None)]
	public SearchResultEntitySet Search(string q)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DriveSearchMonitoringData.APIName, TaggingUtilities.ReserveTag(19171459u), TaggingUtilities.ReserveTag(19171460u), TaggingUtilities.ReserveTag(19171461u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (q == null)
			{
				return SearchByIds(val);
			}
			return SearchByQuery(q, val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "popularItems", RequiredRight = ResourceRight.None)]
	public AnalyticsItemEntitySet PopularItems()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			SPTracer.Instance.SendTraceTag(22620129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "PopularItems::VroomFileAnalytics Flight not enabled");
			return null;
		}
		Dictionary<string, object> properties = new Dictionary<string, object>();
		AnalyticsHelper.InitializeProperties(ref properties, this);
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)26), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		try
		{
			string text = null;
			if (FileServiceHelper.IsAppOnlyRequest())
			{
				SPUser driveOwner = FileServiceHelper.GetDriveOwner(Site);
				if (driveOwner == null)
				{
					SPTracer.Instance.SendTraceTag(22620161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "PopularItems:: Site owner is null. view.PopularItems is not supported on this drive for app only calls.");
					throw new NotSupportedFileServiceException(MonitoringDataProvider.PopularItemsGetData, exposeMessageToClient: true, isExpected: true, null, "view.PopularItems is not supported on this drive for app only calls");
				}
				text = ((SPPrincipal)driveOwner).Name;
			}
			else
			{
				text = FileServiceHelper.GetLoggedInUserName();
				if (Owner != null && Owner.User != null && Owner.User.Name != text)
				{
					SPTracer.Instance.SendTraceTag(22620162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "PopularItems:: The current logged in user isn't the site owner");
					throw new AccessDeniedFileServiceException(MonitoringDataProvider.PopularItemsGetData, exposeMessageToClient: true, isExpected: true, null, "You can only call view.PopularItems on a drive you own.");
				}
			}
			DateTime dateTime = DateTime.UtcNow.Date.AddDays(-6.0);
			DateTime sinceDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Utc);
			string driveOwnerEmailWithElevatedFallback = AnalyticsHelper.GetDriveOwnerEmailWithElevatedFallback(this);
			string queryString = AnalyticsHelper.TranslatePopularItemsQueryStringToExo(HttpContext.Current.Request, sinceDateTime);
			string outlookTimeZone = AnalyticsHelper.ExtractMsTimezoneHeader(HttpContext.Current.Request.Headers);
			string path = $"/api/beta/Users('{driveOwnerEmailWithElevatedFallback}')/files";
			string response = AnalyticsHelper.SendHttpRequestToExo(path, queryString, "Files.Read.All", outlookTimeZone, driveOwnerEmailWithElevatedFallback, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)26), properties);
			AnalyticsItemEntitySet result = AnalyticsHelper.ParsePopularItemsReturnFromExo(response);
			((QosEventBase)val).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return result;
		}
		catch (Exception ex)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PopularItemsGetData, ex);
			if (ex2 != null)
			{
				AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex2.ToString());
				if (ex2 is NotAllowedFileServiceException)
				{
					((QosEventBase)val).SetResult((QosErrorType)1, ex2.GetType().ToString(), 0, (string)null);
				}
				else
				{
					((QosEventBase)val).SetResult((QosErrorType)2, ex.GetType().ToString(), 0, (string)null);
				}
				throw ex2;
			}
			AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex.ToString());
			((QosEventBase)val).SetResult((QosErrorType)2, ex.GetType().ToString(), 0, (string)null);
			throw;
		}
		finally
		{
			AnalyticsHelper.LogQosEvent((IQosEvent)(object)val, properties, logToUls: true);
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "recent", RequiredRight = ResourceRight.None)]
	public RemoteItemEntitySet Recent()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Expected O, but got Unknown
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.RecentMonitoringData.APIName, TaggingUtilities.ReserveTag(17609217u), TaggingUtilities.ReserveTag(17609218u), TaggingUtilities.ReserveTag(17609219u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			CodeToRunElevated val2 = null;
			string text = null;
			string text2 = null;
			if (!FeatureHelper.Instance.IsKilled(GroupSWMKillswitch, "09/07/2016", "GroupSWMKillSwitch") && WebWrapper.WebTemplateId == 64)
			{
				throw new NotSupportedFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Recent api is not supported for group webs");
			}
			bool flag = FileServiceHelper.IsAppOnlyRequest();
			if (flag)
			{
				SPUser driveOwner = FileServiceHelper.GetDriveOwner(Site);
				if (driveOwner == null)
				{
					SPTracer.Instance.SendTraceTag(19527262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Recent:: Site owner is null. view.Recent is not supported on this drive for app only calls.");
					throw new NotSupportedFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "view.Recent is not supported on this drive for app only calls");
				}
				text2 = ((SPPrincipal)driveOwner).LoginName;
				text = ((SPPrincipal)driveOwner).Name;
			}
			else
			{
				SPUser loggedInUser = FileServiceHelper.GetLoggedInUser();
				text2 = ((SPPrincipal)loggedInUser).LoginName;
				text = ((SPPrincipal)loggedInUser).Name;
				if (Owner != null && Owner.User != null && Owner.User.Name != text)
				{
					SPTracer.Instance.SendTraceTag(18374684u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Recent:: The current logged in user isn't the site owner");
					throw new AccessDeniedFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You can only call view.recent on a drive you own.");
				}
			}
			List<FileSystemItem> list = new List<FileSystemItem>();
			List<Tuple<string, SortDirection>> orderBy = null;
			SearchHelper.TryParseSearchRequestParameters(out var top, out var skipToken, out orderBy);
			KeywordQuery val3 = new KeywordQuery();
			((Query)val3).BypassResultTypes = true;
			((Query)val3).SourceId = SearchHelper.LocalSharePointResultsSourceId;
			KeywordQuery keywordQuery = val3;
			bool hasValue = top.HasValue;
			top = top ?? 200;
			skipToken = skipToken ?? 0;
			((Query)keywordQuery).RowLimit = top.GetValueOrDefault();
			((Query)keywordQuery).StartRow = skipToken.GetValueOrDefault();
			keywordQuery.EnableSorting = true;
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2SupportOrderByForSearch) || orderBy == null)
			{
				keywordQuery.SortList.Add("LastModifiedTime", (SortDirection)1);
			}
			else
			{
				foreach (Tuple<string, SortDirection> item2 in orderBy)
				{
					keywordQuery.SortList.Add(item2.Item1, item2.Item2);
				}
			}
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.SearchClientTypeKillSwitch, "04/16/2018", "SearchClientTypeKillSwitch"))
			{
				SearchHelper.AddClientTypeAndFunctionToKeywordQuery(keywordQuery, "Vroom Recent Api", WebWrapper);
			}
			if (FileServiceHelper.WasIncludeCrossGeoResultsSpecified(((Query)keywordQuery).StartRow, ((Query)keywordQuery).RowLimit))
			{
				((Query)keywordQuery).Properties["EnableMultiGeoSearch"] = true;
				((Query)keywordQuery).EnableQueryRules = false;
				((Query)keywordQuery).ProcessPersonalFavorites = false;
				((Query)keywordQuery).ProcessBestBets = false;
			}
			((Query)keywordQuery).QueryText = "*";
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.LimitResultsToCurrentSiteKillSwitch, "06/12/2018", "LimitResultsToCurrentSiteKillSwitch") && !FileServiceHelper.DoesRequestHaveScopeSubstrings("allsites", "allfiles"))
			{
				SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The application doesnt have scopes to read beyond the current site. Limiting result set to items that exist in the current site");
				((Query)keywordQuery).QueryTemplate = string.Format("siteid:{{{0}}}\r\n                            AND (AuthorOwsUser:{1} OR EditorOwsUser:{1})\r\n                            AND IsDocument: 1\r\n                            AND -Title:OneNote_DeletedPages\r\n                            AND -Title:OneNote_RecycleBin\r\n                            NOT IsExternalContent:true\r\n                            NOT (FileExtension:mht OR FileExtension: aspx OR FileExtension: html OR FileExtension: htm)", SiteWrapper.ID, BitConverter.ToString(Encoding.UTF8.GetBytes(text2)).Replace("-", ""));
			}
			else
			{
				((Query)keywordQuery).QueryTemplate = string.Format("(AuthorOwsUser: {0} OR EditorOwsUser:{0})\r\n                            AND IsDocument: 1\r\n                            AND -Title:OneNote_DeletedPages\r\n                            AND -Title:OneNote_RecycleBin\r\n                            NOT IsExternalContent:true\r\n                            NOT (FileExtension:mht OR FileExtension: aspx OR FileExtension: html OR FileExtension: htm)", BitConverter.ToString(Encoding.UTF8.GetBytes(text2)).Replace("-", ""));
			}
			SearchExecutor searchExecutor = new SearchExecutor();
			SearchHelper.SetQuerySelectProperties(keywordQuery);
			ResultTableCollection results = null;
			if ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseViewListItemsPermsKillSwitch, "05/21/2018", "UseViewListItemsPermsKillSwitch")) ? ((SPSecurableObject)List).DoesUserHavePermissions((SPBasePermissions)1) : ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)65536))
			{
				if (flag)
				{
					if (val2 == null)
					{
						val2 = (CodeToRunElevated)delegate
						{
							results = searchExecutor.ExecuteQueryWithTracing(keywordQuery);
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val2);
				}
				else
				{
					using (SPSecurity.CreateAppPrincipalSuppressionScope())
					{
						results = searchExecutor.ExecuteQueryWithTracing(keywordQuery);
					}
				}
			}
			else
			{
				results = searchExecutor.ExecuteQueryWithTracing(keywordQuery);
			}
			DataTable dataTable = null;
			if (!FeatureHelper.Instance.IsKilled(FilterByQueryIdKillSwitch, "20171127", "FilterByQueryIdKillSwitch"))
			{
				ResultTable val4 = results.Filter(results.QueryId, "TableType", (object)KnownTableTypes.RelevantResults).FirstOrDefault();
				if (val4 == null)
				{
					throw new AssertionFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: false, isExpected: false, null, "No suitable result table was found");
				}
				dataTable = val4.Table;
			}
			else
			{
				IEnumerable<ResultTable> source = results.Filter("TableType", KnownTableTypes.RelevantResults);
				ResultTable val5 = source.FirstOrDefault();
				dataTable = val5.Table;
			}
			SPTracer.Instance.SendTraceTag(17609223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Recent:: Count of rows returned : {0}", dataTable.Rows.Count);
			foreach (DataRow row in dataTable.Rows)
			{
				try
				{
					string remoteItemInternalId = row["UniqueId"].ToString();
					string remoteItemListItemId = row["ListItemId"].ToString();
					string remoteFileName = row["FileName"].ToString();
					long size = long.Parse(row["size"].ToString());
					bool value = bool.Parse(row["IsContainer"].ToString());
					string url = row["Path"].ToString();
					string serverRedirectedUrl = null;
					try
					{
						serverRedirectedUrl = row["ServerRedirectedURL"].ToString();
					}
					catch (Exception ex)
					{
						SPTracer.Instance.SendTraceTag(19678556u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception : {0}", ex.ToString());
					}
					string webUrl = null;
					try
					{
						webUrl = row["SPWebUrl"].ToString();
					}
					catch (Exception ex2)
					{
						SPTracer.Instance.SendTraceTag(22639432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception : {0}", ex2.ToString());
					}
					string parentId = null;
					string parentLink = null;
					try
					{
						parentId = row["ParentId"].ToString();
						parentLink = row["ParentLink"].ToString();
					}
					catch (Exception ex3)
					{
						SPTracer.Instance.SendTraceTag(22824415u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception : {0}", ex3.ToString());
					}
					string text3 = row["Created"].ToString();
					string text4 = row["LastModifiedTime"].ToString();
					DateTime createdDateTime = DateTime.MinValue;
					DateTime lastModifiedDateTime = DateTime.MinValue;
					try
					{
						createdDateTime = DateTime.Parse(text3, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
						lastModifiedDateTime = DateTime.Parse(text4, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
					}
					catch (Exception ex4)
					{
						SPTracer.Instance.SendTraceTag(18658273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception while parsing timestamps to UTC. timeLastModified: {0}, timeCreated: {1}, exception: {2}", text4, text3, ex4);
					}
					string progId = row["ProgId"].ToString();
					Identity identityFromOWSUser = FileServiceHelper.GetIdentityFromOWSUser(row["AuthorOWSUser"].ToString());
					Identity identityFromOWSUser2 = FileServiceHelper.GetIdentityFromOWSUser(row["EditorOWSUser"].ToString());
					string remoteItemListId = row["ListID"].ToString();
					string remoteItemWebId = row["WebId"].ToString();
					string remoteItemSiteId = row["SiteID"].ToString();
					bool isItemShared = !string.IsNullOrEmpty(row["SharedWithDetails"] as string);
					int? webTemplateId = null;
					int result;
					if (!FeatureHelper.Instance.IsKilled(SiteTemplateIdKillSwitch, "12/11/2017", "SiteTemplateIdKillSwitch"))
					{
						if (int.TryParse(row["SiteTemplateId"].ToString(), out result))
						{
							webTemplateId = result;
						}
					}
					else if (int.TryParse(row["SiteTemplateId"] as string, out result))
					{
						webTemplateId = result;
					}
					FileSystemItem item = new FileSystemItem(this, remoteFileName, remoteItemListId, remoteItemWebId, remoteItemSiteId, remoteItemInternalId, remoteItemListItemId, size, lastModifiedDateTime, createdDateTime, progId, identityFromOWSUser, identityFromOWSUser2, null, null, value, url, serverRedirectedUrl, null, null, null, null, isItemShared, isTrackedItem: false, null, webUrl, parentId, parentLink, null, webTemplateId);
					list.Add(item);
				}
				catch (Exception ex5)
				{
					SPTracer.Instance.SendTraceTag(17609224u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception : {0}", ex5.ToString());
				}
			}
			string link = null;
			if (dataTable.Rows.Count != 0 && dataTable.Rows.Count >= top)
			{
				link = UrlHelper.GenerateRemoteItemSetUrl(WebWrapper.Url, this, skipToken.GetValueOrDefault(), dataTable.Rows.Count, hasValue, "view.recent");
			}
			RemoteItemEntitySet result2 = new RemoteItemEntitySet(list, link);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return result2;
		}
		catch (Exception e)
		{
			Exception ex6 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.RecentMonitoringData, e, val);
			if (ex6 != null)
			{
				throw ex6;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "sharedWithMe", RequiredRight = ResourceRight.None)]
	public RemoteItemEntitySet SharedWithMe()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Invalid comparison between Unknown and I4
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.SharedWithMeMonitoringData.APIName, TaggingUtilities.ReserveTag(17609226u), TaggingUtilities.ReserveTag(17609227u), TaggingUtilities.ReserveTag(17609228u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			CodeToRunElevated val2 = null;
			bool isGroupWeb = !FeatureHelper.Instance.IsKilled(GroupSWMKillswitch, "09/07/2016", "GroupSWMKillSwitch") && WebWrapper.WebTemplateId == 64;
			bool flag = FileServiceHelper.IsAppOnlyRequest();
			SPUser owner = null;
			if (flag)
			{
				owner = FileServiceHelper.GetDriveOwner(Site);
				if (owner == null)
				{
					SPTracer.Instance.SendTraceTag(19527263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SharedWithMe :: Site owner is null. view.SharedWithMe is not supported on this drive for app only calls.");
					throw new NotSupportedFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "view.SharedWithMe is not supported on this drive for app only calls");
				}
			}
			else
			{
				SPUser currentUser = Web.CurrentUser;
				if (!FeatureHelper.Instance.IsKilled(SWMUserNameMatchKillSwitch, "10/11/2017", "SWMUserNameMatchKillSwitch"))
				{
					SPUser owner2 = Site.Owner;
					if (!isGroupWeb && (owner2 == null || string.IsNullOrEmpty(((SPPrincipal)owner2).LoginName) || currentUser == null || string.IsNullOrEmpty(((SPPrincipal)currentUser).LoginName) || !((SPPrincipal)owner2).LoginName.Equals(((SPPrincipal)currentUser).LoginName, StringComparison.InvariantCultureIgnoreCase)))
					{
						SPTracer.Instance.SendTraceTag(25031444u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SharedWithMe:: User is not the owner. Owner:{0}. User:{1}", (owner2 != null) ? ((SPPrincipal)owner2).LoginName : "null", (currentUser != null) ? ((SPPrincipal)currentUser).LoginName : "null");
						throw new AccessDeniedFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You can only call view.sharedWithMe on a drive you own.");
					}
				}
				else
				{
					string loggedInUserName = FileServiceHelper.GetLoggedInUserName();
					if (!isGroupWeb && Owner != null && Owner.User != null && Owner.User.Name != loggedInUserName)
					{
						SPTracer.Instance.SendTraceTag(19527264u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SharedWithMe:: The current logged in user isn't the site owner");
						throw new AccessDeniedFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You can only call view.sharedWithMe on a drive you own.");
					}
				}
			}
			Tuple<string, SortDirection> orderBy = null;
			SearchHelper.TryParseSharedWithMeRequestParameters(out var rowLimit, out var startRow, out orderBy);
			bool allowExternal = GetAllowExternal();
			string sortFieldName = (isGroupWeb ? "Modified" : "LastModifiedTime");
			bool isAscendingSort = false;
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2SupportOrderByForSearch) && orderBy != null)
			{
				sortFieldName = orderBy.Item1;
				isAscendingSort = (int)orderBy.Item2 == 0;
			}
			bool hasValue = rowLimit.HasValue;
			if (isGroupWeb)
			{
				rowLimit = ((!rowLimit.HasValue || rowLimit > 50) ? new int?(50) : rowLimit);
			}
			else
			{
				ref int? reference = ref rowLimit;
				reference = rowLimit ?? 200;
			}
			ref int? reference2 = ref startRow;
			reference2 = startRow ?? 0;
			List<FileSystemItem> list = new List<FileSystemItem>();
			IEnumerable<SharedWithMeDocument> sharedWithMeDocs = null;
			bool flag2 = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseViewListItemsPermsKillSwitch, "05/21/2018", "UseViewListItemsPermsKillSwitch")) ? ((SPSecurableObject)List).DoesUserHavePermissions((SPBasePermissions)1) : ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)65536));
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.LimitResultsToCurrentSiteKillSwitch, "06/12/2018", "LimitResultsToCurrentSiteKillSwitch") && !FileServiceHelper.DoesRequestHaveScopeSubstrings("allsites", "allfiles"))
			{
				SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The application doesnt have scopes to read beyond the current site. Not elevating.");
				flag2 = false;
			}
			int valueOrDefault;
			if (flag2)
			{
				if (flag)
				{
					if (val2 == null)
					{
						val2 = (CodeToRunElevated)delegate
						{
							if (isGroupWeb)
							{
								Guid groupId3 = Site.GroupId;
								int valueOrDefault5 = startRow.GetValueOrDefault();
								int valueOrDefault6 = rowLimit.GetValueOrDefault();
								sharedWithMeDocs = SharedWithGroupViewWorker.GetSharedWithGroupDocs(groupId3, sortFieldName, isAscendingSort, valueOrDefault5, valueOrDefault6);
							}
							else
							{
								sharedWithMeDocs = SharedWithMeViewWorker.GetSharedWithMeDocs((SPRequestUserContext)null, owner, startRow.GetValueOrDefault(), rowLimit.GetValueOrDefault(), sortFieldName, isAscendingSort, allowExternal, false);
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val2);
				}
				else
				{
					using (SPSecurity.CreateAppPrincipalSuppressionScope())
					{
						if (isGroupWeb)
						{
							Guid groupId = Site.GroupId;
							valueOrDefault = startRow.GetValueOrDefault();
							int valueOrDefault2 = rowLimit.GetValueOrDefault();
							sharedWithMeDocs = SharedWithGroupViewWorker.GetSharedWithGroupDocs(groupId, sortFieldName, isAscendingSort, valueOrDefault, valueOrDefault2);
						}
						else
						{
							sharedWithMeDocs = SharedWithMeViewWorker.GetSharedWithMeDocs((SPRequestUserContext)null, startRow.GetValueOrDefault(), rowLimit.GetValueOrDefault(), sortFieldName, isAscendingSort, allowExternal, false);
						}
					}
				}
			}
			else if (isGroupWeb)
			{
				Guid groupId2 = Site.GroupId;
				int valueOrDefault3 = startRow.GetValueOrDefault();
				int valueOrDefault4 = rowLimit.GetValueOrDefault();
				sharedWithMeDocs = SharedWithGroupViewWorker.GetSharedWithGroupDocs(groupId2, sortFieldName, isAscendingSort, valueOrDefault3, valueOrDefault4);
			}
			else
			{
				sharedWithMeDocs = SharedWithMeViewWorker.GetSharedWithMeDocs((SPRequestUserContext)null, startRow.GetValueOrDefault(), rowLimit.GetValueOrDefault(), sortFieldName, isAscendingSort, allowExternal, false);
			}
			int num = sharedWithMeDocs.Count();
			SPTracer.Instance.SendTraceTag(17609232u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SharedWithMe:: Count of sharedWithMeDocs : {0}", num);
			RemoteItemEntitySet remoteItemEntitySet = new RemoteItemEntitySet();
			foreach (SharedWithMeDocument item2 in sharedWithMeDocs)
			{
				try
				{
					string uniqueId = item2.UniqueId;
					string listItemId = item2.ListItemId;
					string listId = item2.ListId;
					string webId = item2.WebId;
					string siteId = item2.SiteId;
					string tenantId = item2.TenantId;
					string progId = item2.ProgId;
					string fileLeafRef = item2.FileLeafRef;
					bool isContainer = item2.IsContainer;
					string text = item2.UrlPath;
					string serverRedirectedUrl = item2.ServerRedirectedUrl;
					DateTime dateTime = item2.ModifiedDateTimeUTC;
					DateTime dateTime2 = item2.CreatedDateTimeUTC;
					DateTime value = item2.SharedDateTimeUTC;
					if (FeatureHelper.Instance.IsKilled(SWMItemDateTimeUTCKillSwitch, "02/06/2018", "SWMItemDateTimeUTCKillSwitch"))
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(item2.Modified);
						dateTime2 = DateTime.SpecifyKind(item2.CreatedDateTime, DateTimeKind.Utc);
						value = item2.SharedDateTime;
					}
					IEnumerable<SharedWithMeDocumentUser> editors = item2.Editors;
					IEnumerable<SharedWithMeDocumentUser> authors = item2.Authors;
					Identity identity = null;
					if (editors != null)
					{
						SharedWithMeDocumentUser val3 = editors.FirstOrDefault();
						if (val3 != null)
						{
							Identity identity2 = new Identity();
							identity2.Name = val3.Title;
							identity2.Email = val3.SipAddress;
							identity = identity2;
						}
					}
					Identity identity3 = null;
					if (authors != null)
					{
						SharedWithMeDocumentUser val4 = authors.FirstOrDefault();
						if (val4 != null)
						{
							Identity identity4 = new Identity();
							identity4.Name = val4.Title;
							identity4.Email = val4.SipAddress;
							identity3 = identity4;
						}
					}
					SharedWithMeDocumentUser val5 = ((item2.SharedBy != null) ? item2.SharedBy.FirstOrDefault() : null);
					object obj;
					if (val5 == null)
					{
						obj = null;
					}
					else
					{
						Identity identity5 = new Identity();
						identity5.Name = val5.Title;
						identity5.Email = val5.SipAddress;
						obj = identity5;
					}
					Identity sharedBy = (Identity)obj;
					if (identity3 != null && string.IsNullOrEmpty(identity3.Name))
					{
						text = SPHttpUtility.UrlPathDecode(text, false);
					}
					long size = Convert.ToInt64(item2.ItemSize);
					DateTime lastModifiedDateTime = dateTime;
					DateTime createdDateTime = dateTime2;
					Identity createdBy = identity3;
					Identity modifiedBy = identity;
					DateTime? sharedDateTime = value;
					bool? isFolder = isContainer;
					string url = text;
					string siteUrl = item2.SiteUrl;
					int childCount = item2.ChildCount;
					string parentLink = item2.ParentLink;
					string parentId = item2.ParentId;
					string tenantName = item2.TenantName;
					string tenantId2 = tenantId;
					FileSystemItem item = new FileSystemItem(this, fileLeafRef, listId, webId, siteId, uniqueId, listItemId, size, lastModifiedDateTime, createdDateTime, progId, createdBy, modifiedBy, sharedBy, sharedDateTime, isFolder, url, serverRedirectedUrl, siteUrl, null, null, null, isItemShared: true, isTrackedItem: false, remoteItemEntitySet.EntitySetTemplateGenerator, null, parentId, parentLink, remoteItemEntitySet.RequestQueryInfo, item2.WebTemplateId, tenantName, tenantId2, childCount);
					list.Add(item);
				}
				catch (Exception ex)
				{
					SPTracer.Instance.SendTraceTag(17609233u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception : {0}", ex.ToString());
				}
			}
			valueOrDefault = num;
			int? num2 = rowLimit;
			if (valueOrDefault >= num2.GetValueOrDefault() && num2.HasValue && num != 0)
			{
				string uriString = UrlHelper.GenerateRemoteItemSetUrl(WebWrapper.Url, this, startRow.GetValueOrDefault(), num, hasValue, "view.sharedWithMe");
				remoteItemEntitySet.Link = new Uri(uriString);
			}
			remoteItemEntitySet.RemoteItems = list;
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return remoteItemEntitySet;
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.SharedWithMeMonitoringData, e, val);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool GetAllowExternal()
	{
		bool result = false;
		if (!FeatureHelper.Instance.IsKilled(AllowExternalKillswitch, "9/5/2017", "AllowExternalKillswitch"))
		{
			string text = HttpContext.Current.Request.QueryString["allowExternal"];
			if (!string.IsNullOrEmpty(text) && !bool.TryParse(text, out result))
			{
				SPTracer.Instance.SendTraceTag(24641676u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "GetAllowExternal:: invalid query parameter value, {0}, for allowExternal.", text);
			}
		}
		SPTracer.Instance.SendTraceTag(24641677u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetAllowExternal:: the result value of allowExternal is {0}.", result.ToString());
		return result;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, Name = "ExtendedActivitiesForItems", RequiredRight = ResourceRight.None)]
	public ActivityEntitySet ExtendedActivitiesForItems(List<string> driveItems, bool badgeOnly = false)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DriveFileExtendedActivitiesMonitoringData.APIName, TaggingUtilities.ReserveTag(36305051u), TaggingUtilities.ReserveTag(36305052u), TaggingUtilities.ReserveTag(36305053u), (Enum)(object)(SPComponentId)36, (Enum)(object)(SPFeatureId)97, (Enum)(object)(SPOperationId)1034, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.GetListFileExtendedActivities))
			{
				SPTracer.Instance.SendTraceTag(36305054u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ExtendedActivitiesForItems feature is not enabled, returning null.");
				return null;
			}
			List<Guid> list = new List<Guid>();
			CompositeDriveId compositeDriveId = DriveIdHelper.Decode(Id);
			foreach (string driveItem in driveItems)
			{
				Guid item = FileServiceHelper.DecodeId(driveItem, compositeDriveId.SiteId, compositeDriveId.WebId);
				list.Add(item);
			}
			ActivityEntitySet result = new ActivityEntitySet(list, List, badgeOnly);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return result;
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(36305055u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Drive.ExtendedActivitiesForItems: Exception while getting Drive Activities. Exception: [{0}]", ex);
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveFileExtendedActivitiesMonitoringData, ex, val);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (Web != null)
			{
				WebWrapper.Dispose();
			}
			if (Site != null)
			{
				SiteWrapper.Dispose();
			}
			m_disposed = true;
		}
	}

	private SearchResultEntitySet SearchByIds(SPReliabilityMonitor monitor)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.DisableAnalayticsSearchKillSwitch, "3/5/2018", "Disable search in v2.0"))
		{
			throw new NotSupportedFileServiceException(MonitoringDataProvider.DriveSearchMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Search is no longer supported in anaytics v2.0 api.");
		}
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			SPTracer.Instance.SendTraceTag(23909893u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Search::VroomFileAnalytics Flight not enabled");
			return null;
		}
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)27), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		Dictionary<string, object> properties = new Dictionary<string, object>();
		AnalyticsHelper.InitializeProperties(ref properties, this);
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = DateTime.UtcNow.Date.AddDays(-6.0);
			DateTime sinceDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Utc);
			string empty = string.Empty;
			string text = AnalyticsHelper.TranslateSearchItemsQueryStringToExo(HttpContext.Current.Request, sinceDateTime);
			string outlookTimeZone = AnalyticsHelper.ExtractMsTimezoneHeader(HttpContext.Current.Request.Headers);
			string text2;
			if (WebWrapper.WebTemplateId == 54 || WebWrapper.WebTemplateId == 21)
			{
				empty = AnalyticsHelper.GetDriveOwnerEmailWithElevatedFallback(this);
				string path = $"/api/beta/Users('{empty}')/files";
				text2 = AnalyticsHelper.SendHttpRequestToExo(path, text, "Files.Read.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)27), properties);
			}
			else
			{
				string arg = string.Format(AnalyticsItem.ArbitrationMailboxIdTemplate, SharePointIds.SiteId, SharePointIds.TenantId);
				string path2 = ((!AnalyticsHelper.IsGroup(WebWrapper.WebTemplateId, Site.GroupId)) ? $"/api/beta/Users('{arg}')/files" : $"/api/beta/Groups('{arg}')/files");
				text2 = AnalyticsHelper.SendHttpRequestToExo(path2, text, "Files.Read.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)27), properties);
			}
			SearchResultEntitySet result = AnalyticsHelper.ParseDriveSearchItemsReturnFromExo(text2);
			double totalMilliseconds = DateTime.UtcNow.Subtract(utcNow).TotalMilliseconds;
			SPTracer.Instance.SendTraceTag(23909894u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"Search : Search finished in {totalMilliseconds.ToString()} milliseconds, queryString: {text}, responseString: {text2}");
			((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
			((QosEventBase)val).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return result;
		}
		catch (InvalidRequestFileServiceException ex)
		{
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(24160138u), "DriveSearch::Getting search result failed.", (Dictionary<string, object>)null);
			throw ex;
		}
		catch (Exception ex2)
		{
			Exception ex3 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.SearchMonitoringData, ex2, monitor);
			if (ex3 != null)
			{
				AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex3.ToString());
				if (ex3 is NotAllowedFileServiceException)
				{
					((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(24160139u), "DriveSearch::Getting search result failed.", (Dictionary<string, object>)null);
					((QosEventBase)val).SetResult((QosErrorType)1, ex3.GetType().ToString(), 0, (string)null);
				}
				else
				{
					((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(24160140u), "DriveSearch::Getting search result failed unexpectedly.", (Dictionary<string, object>)null);
					((QosEventBase)val).SetResult((QosErrorType)2, ex2.GetType().ToString(), 0, (string)null);
				}
				throw ex3;
			}
			AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex2.ToString());
			((QosEventBase)val).SetResult((QosErrorType)2, ex2.GetType().ToString(), 0, (string)null);
			throw;
		}
		finally
		{
			AnalyticsHelper.LogQosEvent((IQosEvent)(object)val, properties, logToUls: true);
		}
	}

	private SearchResultEntitySet SearchByQuery(string q, SPReliabilityMonitor monitor)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		try
		{
			q = SearchHelper.CreatePrefixQueryText(q);
			bool flag = FileServiceHelper.IsAppOnlyRequest();
			List<string> list = new List<string>();
			string text = null;
			string text2 = null;
			string text3 = null;
			bool flag2 = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseViewListItemsPermsKillSwitch, "05/21/2018", "UseViewListItemsPermsKillSwitch")) ? ((SPSecurableObject)List).DoesUserHavePermissions((SPBasePermissions)1) : ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)65536));
			if (WebWrapper.WebTemplateId != 21)
			{
				text2 = $"({q})";
				text3 = string.Format("{{{0}}} siteId:{{{1}}} (webId:{{{2}}} OR webId:{2}) (path:\"{3}\") (ContentTypeId:0x010100* OR ContentTypeId:0x012000*) -ContentClass=STS_List_* -ContentClass=STS_Site -ContentClass=STS_Web -ContentClass=STS_ListItem_544 -ContentClass=STS_ListItem_550", "searchTerms", SiteWrapper.ID, WebWrapper.ID, List.ParentWeb.Site.MakeFullUrl(List.RootFolder.ServerRelativeUrl));
			}
			else if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.LimitResultsToCurrentSiteKillSwitch, "06/12/2018", "LimitResultsToCurrentSiteKillSwitch") && !FileServiceHelper.DoesRequestHaveScopeSubstrings("allsites", "allfiles"))
			{
				SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The application doesnt have scopes to read beyond the current site. Limiting result set to items that exist in the current site");
				text2 = q;
				if (FeatureHelper.Instance.IsKilled(DoNotIncludeEmptyParensKillSwitch, "20180110", "DoNotIncludeEmptyParensKillSwitch") || !string.IsNullOrEmpty(q))
				{
					text2 = "(" + q + ")";
				}
				text3 = string.Format("{0} (path:\"{1}\"", "{searchTerms}", Site.Url) + ") (ContentTypeId:0x010100* OR ContentTypeId:0x012000*) -ContentClass=STS_List_* -ContentClass=STS_Site -ContentClass=STS_Web -ContentClass=STS_ListItem_544 -ContentClass=STS_ListItem_550";
			}
			else
			{
				try
				{
					CodeToRunElevated val = null;
					if (flag)
					{
						SPUser driveOwner = FileServiceHelper.GetDriveOwner(Site);
						if (driveOwner != null)
						{
							text = ((SPPrincipal)driveOwner).Name;
						}
					}
					else
					{
						text = FileServiceHelper.GetLoggedInUserName();
					}
					KeywordQuery val2 = new KeywordQuery();
					((Query)val2).BypassResultTypes = true;
					val2.EnableSorting = true;
					((Query)val2).QueryTemplate = $"SharedWithUsersOWSUser:\"{text}\"";
					((Query)val2).QueryText = "*";
					((Query)val2).SourceId = SearchHelper.LocalSharePointResultsSourceId;
					((Query)val2).TrimDuplicates = false;
					KeywordQuery query = val2;
					if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.SearchClientTypeKillSwitch, "04/16/2018", "SearchClientTypeKillSwitch"))
					{
						SearchHelper.AddClientTypeAndFunctionToKeywordQuery(query, "Vroom Search For Shared Folders Api", WebWrapper);
					}
					if (FileServiceHelper.WasIncludeCrossGeoResultsSpecified(((Query)query).StartRow, ((Query)query).RowLimit))
					{
						((Query)query).Properties["EnableMultiGeoSearch"] = true;
						((Query)query).EnableQueryRules = false;
						((Query)query).ProcessPersonalFavorites = false;
						((Query)query).ProcessBestBets = false;
					}
					query.SortList.Add("LastModifiedTime", (SortDirection)1);
					SearchExecutor executor = new SearchExecutor();
					SearchHelper.SetQuerySelectProperties(query);
					ResultTableCollection result = null;
					if (flag2)
					{
						if (flag)
						{
							if (val == null)
							{
								val = (CodeToRunElevated)delegate
								{
									result = executor.ExecuteQueryWithTracing(query);
								};
							}
							SPSecurity.RunWithElevatedPrivileges(val);
						}
						else
						{
							using (SPSecurity.CreateAppPrincipalSuppressionScope())
							{
								result = executor.ExecuteQueryWithTracing(query);
							}
						}
					}
					else
					{
						result = executor.ExecuteQueryWithTracing(query);
					}
					DataTable dataTable = null;
					if (!FeatureHelper.Instance.IsKilled(FilterByQueryIdKillSwitch, "20171127", "FilterByQueryIdKillSwitch"))
					{
						ResultTable val3 = result.Filter(result.QueryId, "TableType", (object)KnownTableTypes.RelevantResults).FirstOrDefault();
						if (val3 == null)
						{
							throw new AssertionFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: false, isExpected: false, null, "No suitable result table was found");
						}
						dataTable = val3.Table;
					}
					else
					{
						ResultTable val4 = result.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
						dataTable = val4.Table;
					}
					foreach (DataRow row in dataTable.Rows)
					{
						if (bool.Parse(row["IsContainer"].ToString()))
						{
							list.Add(row["Path"].ToString());
						}
					}
				}
				catch (Exception ex)
				{
					SPTracer.Instance.SendTraceTag(19171462u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception getting shared with me items. Exception : {0}", ex.ToString());
				}
				text2 = q;
				if (FeatureHelper.Instance.IsKilled(DoNotIncludeEmptyParensKillSwitch, "20180110", "DoNotIncludeEmptyParensKillSwitch") || !string.IsNullOrEmpty(q))
				{
					text2 = "(" + q + ")";
				}
				text3 = string.Format("{0} (path:\"{1}\" OR SharedWithUsersOWSUser:\"{2}\"", "{searchTerms}", Site.Url, text);
				foreach (string item in list)
				{
					text3 = text3 + " OR path:\"" + item + "\"";
				}
				text3 += ") (ContentTypeId:0x010100* OR ContentTypeId:0x012000*) -ContentClass=STS_List_* -ContentClass=STS_Site -ContentClass=STS_Web -ContentClass=STS_ListItem_544 -ContentClass=STS_ListItem_550";
			}
			SearchResultEntitySet result2 = SearchHelper.ExecuteKeywordQuerySearchForDriveItems(text2, text3, flag2, WebWrapper);
			((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
			return result2;
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveSearchMonitoringData, e, monitor);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	private void AssertCrossSiteAccess()
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			SPSite site = current.Site;
			SPWeb web = current.Web;
			if (site != null && web != null && FileServiceHelper.IsPersonalSite(web) && FileServiceHelper.IsPersonalSite(WebWrapper) && (site.ID != Site.ID || web.ID != WebWrapper.ID))
			{
				string message = "Cannot reference a user's drive from another user's personal site";
				throw new AccessDeniedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
			}
		}
	}

	private Dictionary<string, string> CreateSpecialFoldersMap()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!FeatureHelper.Instance.IsKilled(SpecialFoldersEntitySet.UseVroomSpecialFoldersKillSwitch, "11/29/2017", "MoveSpecialFoldersToVroom"))
		{
			foreach (SpecialFolderHelper.SpecialFolderDescriptor allDescriptor in SpecialFolderHelper.GetAllDescriptors())
			{
				if (!FeatureHelper.Instance.IsKilled(UseListWrapperForSpecialFolderLookupKillSwitch, "20171121", "UseListWrapperForSpecialFolderLookupKillSwitch"))
				{
					object obj = ListWrapper.Properties[allDescriptor.FolderGuidPropertyName];
					if (obj != null)
					{
						dictionary.Add(obj.ToString(), allDescriptor.OneDriveSpecialFolderType.ToString());
					}
				}
				else if (List.RootFolder.Properties.ContainsKey(allDescriptor.FolderGuidPropertyName) && List.RootFolder.Properties[allDescriptor.FolderGuidPropertyName] != null)
				{
					dictionary.Add(List.RootFolder.Properties[allDescriptor.FolderGuidPropertyName].ToString(), allDescriptor.OneDriveSpecialFolderType.ToString());
				}
			}
		}
		else
		{
			foreach (SpecialFolderDescriptor allDescriptor2 in SpecialFolderDescriptor.GetAllDescriptors())
			{
				if (!FeatureHelper.Instance.IsKilled(UseListWrapperForSpecialFolderLookupKillSwitch, "20171121", "UseListWrapperForSpecialFolderLookupKillSwitch"))
				{
					object obj2 = ListWrapper.Properties[allDescriptor2.FolderGuidPropertyName];
					if (obj2 != null)
					{
						dictionary.Add(obj2.ToString(), allDescriptor2.OneDriveSpecialFolderType.ToString());
					}
				}
				else if (List.RootFolder.Properties.ContainsKey(allDescriptor2.FolderGuidPropertyName) && List.RootFolder.Properties[allDescriptor2.FolderGuidPropertyName] != null)
				{
					dictionary.Add(List.RootFolder.Properties[allDescriptor2.FolderGuidPropertyName].ToString(), allDescriptor2.OneDriveSpecialFolderType.ToString());
				}
			}
		}
		return dictionary;
	}

	private SpecialFoldersEntitySet GetSpecialFolders()
	{
		try
		{
			return new SpecialFoldersEntitySet(this, List);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(17069581u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, ex.ToString());
			throw;
		}
	}

	private ItemEntitySet GetItems()
	{
		try
		{
			return new ItemEntitySet(this, List, List.RootFolder.ServerRelativeUrl, string.Empty, FileSystemItemIdType.CompositeId, FileSystemItem.GetFolderItemReference(this, List.RootFolder, SiteWrapper.ID, WebWrapper.ID), List.RootFolder);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(9233863u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, ex.ToString());
			throw;
		}
	}
}
