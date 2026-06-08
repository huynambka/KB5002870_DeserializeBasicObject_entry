using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "site", RequiredRight = ResourceRight.None, ServerTypeId = "2fA70DE1-52D0-4F38-BA65-BA5C1B3089BB", ClientLibraryTargets = ClientLibraryTargets.RESTful, EntityKeyPropertyNames = "Id", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Patch")]
internal class Site : BaseItem, IDisposable
{
	private readonly bool m_useLegacyBetaBehavior;

	private AnalyticsItem m_analyticsItem;

	[ClientCallableProperty(Name = "columns", ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None, SetProperty = false)]
	public ColumnDefinitionEntitySet Columns => new ColumnDefinitionEntitySet(UrlPath, WebWrapper);

	[ClientCallableProperty(Name = "contentTypes", ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None, SetProperty = false)]
	public SiteContentTypeEntitySet ContentTypes => new SiteContentTypeEntitySet(this);

	[ClientCallable(Name = "drive", RequiredRight = ResourceRight.None)]
	public Drive Drive
	{
		get
		{
			ISPListWrapper defaultDocumentLibrary = WebWrapper.GetDefaultDocumentLibrary();
			if (defaultDocumentLibrary == null)
			{
				throw new ItemNotFoundFileServiceException(null);
			}
			return new Drive((ISPSiteWrapper)(SiteWrapper as SPSiteWrapper), (ISPWebWrapper)(WebWrapper as SPWebWrapper), (ISPListWrapper)(defaultDocumentLibrary as SPListWrapper), isDefault: true);
		}
	}

	[ClientCallable(Name = "drives", RequiredRight = ResourceRight.None)]
	public DriveEntitySet Drives => new DriveEntitySet((from x in WebWrapper.GetAllDocumentLibraries()
		select new Drive((ISPSiteWrapper)(SiteWrapper as SPSiteWrapper), (ISPWebWrapper)(WebWrapper as SPWebWrapper), (ISPListWrapper)(x as SPListWrapper), isDefault: false)).ToList());

	[ClientCallable(Name = "items", RequiredRight = ResourceRight.None)]
	public SiteItemEntitySet Items => new SiteItemEntitySet(this);

	[ClientCallable(Name = "lists", RequiredRight = ResourceRight.None)]
	public ListEntitySet Lists => new ListEntitySet(this);

	[ClientCallableProperty(Name = "root", RequiredRight = ResourceRight.None, SetProperty = false)]
	public RootFacet Root { get; private set; }

	[ClientCallableProperty(Name = "siteCollection", RequiredRight = ResourceRight.None, SetProperty = false)]
	public SiteCollectionFacet SiteCollection { get; set; }

	[ClientCallable(Name = "sites", RequiredRight = ResourceRight.None)]
	public SiteEntitySet Sites => new SiteEntitySet(m_useLegacyBetaBehavior, SiteWrapper, WebWrapper);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "sharepointIds", RequiredRight = ResourceRight.None, SetProperty = false)]
	public SharepointIdFacet SharePointIds { get; private set; }

	[ClientCallableProperty(Name = "title", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Title { get; set; }

	public Uri UrlPath { get; set; }

	internal ISPSiteWrapper SiteWrapper { get; private set; }

	internal ISPWebWrapper WebWrapper { get; private set; }

	[ClientCallableProperty(Name = "analytics", RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None)]
	public AnalyticsItem Analytics
	{
		get
		{
			if (m_analyticsItem == null)
			{
				Dictionary<string, object> properties = new Dictionary<string, object>();
				AnalyticsHelper.InitializeProperties(properties, this);
				string text = FileServiceHelper.EncodeId(SiteWrapper.ID, WebWrapper.ID, Guid.Empty);
				AnalyticsHelper.UpdateProperties(ref properties, "EncodedId", text);
				m_analyticsItem = new AnalyticsItem(string.Empty, SharePointIds.SiteId, SharePointIds.WebId, Guid.Empty.ToString(), text, string.Empty, SharePointIds.TenantId, string.Empty, isSiteApi: true, WebWrapper.TemplateId, properties, CreatedDateTime.GetValueOrDefault(), SiteWrapper.GroupId);
			}
			return m_analyticsItem;
		}
		set
		{
			m_analyticsItem = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Site()
	{
	}

	public Site(bool useLegacyBetaBehavior, ISPSiteWrapper spSiteWrapper, ISPWebWrapper spWebWrapper)
	{
		if (spSiteWrapper == null)
		{
			throw new ArgumentNullException("spSiteWrapper");
		}
		if (spWebWrapper == null)
		{
			throw new ArgumentNullException("spWebWrapper");
		}
		SiteWrapper = spSiteWrapper;
		WebWrapper = spWebWrapper;
		m_useLegacyBetaBehavior = useLegacyBetaBehavior;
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
			ULS.SendTraceTag(23626583u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Site: SiteSubscriptionId is not available. " + ex.ToString());
		}
		Id = GenerateId(spSiteWrapper, spWebWrapper, m_useLegacyBetaBehavior);
		SharePointIds = new SharepointIdFacet
		{
			SiteId = spSiteWrapper.ID.ToString(),
			SiteUrl = spWebWrapper.Url,
			WebId = spWebWrapper.ID.ToString(),
			TenantId = tenantId
		};
		UrlPath = new Uri((m_useLegacyBetaBehavior ? "sharePoint/" : string.Empty) + "sites/" + Id, UriKind.Relative);
		WebUrl = spWebWrapper.Url;
		if (SPObjectFactory.Instance.CurrentQuery == null)
		{
			return;
		}
		if (spSiteWrapper.RootWeb.ID == spWebWrapper.ID)
		{
			SiteCollection = new SiteCollectionFacet(spSiteWrapper);
			Root = new RootFacet();
		}
		else
		{
			ISPWebWrapper parentWeb = spWebWrapper.ParentWeb;
			if (parentWeb != null)
			{
				ParentReference = new ItemReference
				{
					SiteId = GenerateId(spSiteWrapper, parentWeb, m_useLegacyBetaBehavior),
					SharepointIds = new SharepointIdFacet
					{
						SiteId = spSiteWrapper.ID.ToString(),
						SiteUrl = parentWeb.Url,
						WebId = parentWeb.ID.ToString()
					}
				};
			}
		}
		CreatedDateTime = spWebWrapper.Created;
		Description = spWebWrapper.Description;
		LastModifiedDateTime = spWebWrapper.Modified;
		Name = spWebWrapper.Name;
		Title = spWebWrapper.Title;
	}

	public void Dispose()
	{
		SiteWrapper.Dispose();
		WebWrapper.Dispose();
	}

	[ClientCallableMethod(Name = "getByRelativePath", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public Site GetByRelativePath(string relativePath)
	{
		ISPSiteWrapper iSPSiteWrapper = null;
		ISPWebWrapper iSPWebWrapper = null;
		try
		{
			string url = SPUrlUtility.CombineUrl(WebUrl, relativePath);
			iSPSiteWrapper = SPObjectFactory.Instance.GetSite(url);
			if (iSPSiteWrapper == null)
			{
				throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Requested site could not be found");
			}
			iSPWebWrapper = iSPSiteWrapper.GetWeb();
			if (iSPWebWrapper == null)
			{
				throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Requested site could not be found");
			}
			if (!iSPWebWrapper.Url.EndsWith(relativePath, StringComparison.OrdinalIgnoreCase))
			{
				throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "The provided path does not exist, or does not represent a site");
			}
			return new Site(m_useLegacyBetaBehavior, iSPSiteWrapper, iSPWebWrapper);
		}
		catch
		{
			if (iSPWebWrapper != null)
			{
				iSPWebWrapper.Dispose();
				iSPWebWrapper = null;
			}
			if (iSPSiteWrapper != null)
			{
				iSPSiteWrapper.Dispose();
				iSPSiteWrapper = null;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "search", RequiredRight = ResourceRight.None)]
	public SiteAnalyticsItemEntitySet Search()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.DisableAnalayticsSearchKillSwitch, "3/5/2018", "Disable search in v2.0"))
		{
			throw new NotSupportedFileServiceException(MonitoringDataProvider.SiteSearchGetData, exposeMessageToClient: true, isExpected: true, null, "Search is no longer supported in anaytics v2.0 api.");
		}
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			ULS.SendTraceTag(23626584u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Search::VroomFileAnalytics Flight not enabled");
			return null;
		}
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)28), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		Dictionary<string, object> properties = new Dictionary<string, object>();
		AnalyticsHelper.InitializeProperties(properties, this);
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = DateTime.UtcNow.Date.AddDays(-6.0);
			DateTime sinceDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Utc);
			string arg = string.Format(AnalyticsItem.ArbitrationMailboxIdTemplate, SharePointIds.SiteId, SharePointIds.TenantId);
			string text = (FeatureHelper.Instance.IsKilled(FileServiceConstants.ExchangePathToGroupSites, "8/1/2017", "Group site path.") ? $"/api/beta/Users('{arg}')/files" : ((!AnalyticsHelper.IsGroup(WebWrapper.TemplateId, SiteWrapper.GroupId)) ? $"/api/beta/Users('{arg}')/files" : $"/api/beta/Groups('{arg}')/files"));
			string empty = string.Empty;
			string text2 = AnalyticsHelper.TranslateSearchItemsQueryStringToExo(HttpContext.Current.Request, sinceDateTime);
			string outlookTimeZone = AnalyticsHelper.ExtractMsTimezoneHeader(HttpContext.Current.Request.Headers);
			string text3 = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsPermissionScope, "7/6/2017", "Analytics permission scope.")) ? AnalyticsHelper.SendHttpRequestToExo(text, text2, AnalyticsHelper.IsGroup(WebWrapper.TemplateId, SiteWrapper.GroupId) ? "Group.Read.Shared Files.Read.All Group.ReadWrite.All" : "Files.Read.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)28), properties) : AnalyticsHelper.SendHttpRequestToExo(text, text2, "Sites.Read.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)28), properties));
			SiteAnalyticsItemEntitySet result = AnalyticsHelper.ParseSiteSearchItemsReturnFromExo(text3);
			double totalMilliseconds = DateTime.UtcNow.Subtract(utcNow).TotalMilliseconds;
			ULS.SendTraceTag(23626588u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"Search : Search finished in {totalMilliseconds.ToString()} milliseconds, sitePath: {text}, queryString: {text2}, responseString: {text3}");
			((QosEventBase)val).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return result;
		}
		catch (InvalidRequestFileServiceException ex)
		{
			AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex.ToString());
			((QosEventBase)val).SetResult((QosErrorType)1, ex.GetType().ToString(), 0, (string)null);
			throw ex;
		}
		catch (Exception ex2)
		{
			Exception ex3 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.RetrieveActivityStatsGetData, ex2);
			if (ex3 != null)
			{
				AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex3.ToString());
				if (ex3 is NotAllowedFileServiceException)
				{
					((QosEventBase)val).SetResult((QosErrorType)1, ex3.GetType().ToString(), 0, (string)null);
				}
				else
				{
					((QosEventBase)val).SetResult((QosErrorType)2, ex2.GetType().ToString(), 0, (string)null);
				}
				throw ex3;
			}
			((QosEventBase)val).SetResult((QosErrorType)2, ex2.GetType().ToString(), 0, (string)null);
			throw;
		}
		finally
		{
			AnalyticsHelper.LogQosEvent((IQosEvent)(object)val, properties, logToUls: true);
		}
	}

	[ClientCallableMethod(Name = "getAnalyticsByInterval", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public ActivityStatEntitySet GetAnalyticsByInterval(string startDateTime, string endDateTime, string interval)
	{
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			ULS.SendTraceTag(23626590u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetAnalyticsByInterval::VroomFileAnalytics Flight not enabled");
			return null;
		}
		Dictionary<string, object> properties = new Dictionary<string, object>();
		AnalyticsHelper.InitializeProperties(properties, this);
		string text = FileServiceHelper.EncodeId(SiteWrapper.ID, WebWrapper.ID, Guid.Empty);
		AnalyticsHelper.UpdateProperties(ref properties, "EncodedId", text);
		List<ActivityStat> analyticsByInterval = AnalyticsHelper.GetAnalyticsByInterval(startDateTime, endDateTime, interval, SharePointIds.SiteId, SharePointIds.WebId, Guid.Empty.ToString(), text, string.Empty, SharePointIds.TenantId, string.Empty, isSiteApi: true, WebWrapper.TemplateId, properties, CreatedDateTime.GetValueOrDefault(), SiteWrapper.GroupId);
		return new ActivityStatEntitySet(analyticsByInterval);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Site Patch(Site updatedSite)
	{
		bool flag = false;
		if (updatedSite.Description != null)
		{
			WebWrapper.Description = updatedSite.Description;
			flag = true;
		}
		if (updatedSite.Name != null)
		{
			WebWrapper.Name = updatedSite.Name;
			flag = true;
		}
		if (updatedSite.Title != null)
		{
			WebWrapper.Title = updatedSite.Title;
			flag = true;
		}
		if (flag)
		{
			WebWrapper.Update();
			return new Site(m_useLegacyBetaBehavior, SiteWrapper, WebWrapper);
		}
		return this;
	}

	internal static string GenerateId(ISPSiteWrapper spSiteWrapper, ISPWebWrapper spWebWrapper, bool useLegacyBetaBehavior = false)
	{
		return (useLegacyBetaBehavior ? string.Empty : spSiteWrapper.HostName) + (useLegacyBetaBehavior ? string.Empty : ",") + spSiteWrapper.ID.ToString() + "," + spWebWrapper.ID.ToString();
	}
}
