using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SPAppRequestsAccessor : IDisposable
{
	private static SPAppRequestStatus[] AllStatus = new SPAppRequestStatus[8]
	{
		SPAppRequestStatus.NewRequest,
		SPAppRequestStatus.Pending,
		SPAppRequestStatus.PendingPermission,
		SPAppRequestStatus.Approved,
		SPAppRequestStatus.Declined,
		SPAppRequestStatus.Canceled,
		SPAppRequestStatus.ApproveClosed,
		SPAppRequestStatus.DeclineClosed
	};

	private SPSite site;

	private SPList appRequestList;

	internal string AppRequestListDefaultViewUrl => appRequestList.ParentWeb.Site.MakeFullUrl(appRequestList.DefaultViewUrl);

	internal SPAppRequestsAccessor(SPWeb clientWeb)
	{
		SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(clientWeb);
		site = new SPSite(settings.HostSiteId);
		appRequestList = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(site.RootWeb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
		if (appRequestList == null)
		{
			ULS.SendTraceTag(1980512u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "App Requests List does not exists on the host site {0}.", site.Url);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_MissingAppRequestsList", site.Url));
		}
	}

	public void Dispose()
	{
		if (site != null)
		{
			site.Dispose();
			site = null;
		}
	}

	internal static bool DoesListHavePermissionFlowSchema(SPList list)
	{
		return list.Fields.GetFieldById(GuidConstants.AppRequestPermissionXMLFieldID, bThrowException: false) != null;
	}

	internal static List<SPAppMetadata> GetRequestedApps(SPWeb cleintWeb, SPUser user, string keyword, SPAppRequestStatus status, CorporateCatalogSortOption sort, uint maxApp, out bool tooManyApps)
	{
		List<SPAppMetadata> appList = null;
		bool tooMany = false;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPAppRequestsAccessor sPAppRequestsAccessor = new SPAppRequestsAccessor(cleintWeb);
			appList = sPAppRequestsAccessor.GetRequestedApps(user, keyword, status, sort, maxApp, out tooMany);
		});
		tooManyApps = tooMany;
		return appList;
	}

	internal static SPAppRequest GetAppRequestFromId(string requestId, SPAppRequestsAccessor accessor)
	{
		if (requestId == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(3540818u, ULSCat.msoulscat_WSS_AppMarketplace, "requestId", typeof(ArgumentNullException));
		}
		if (accessor == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(3540819u, ULSCat.msoulscat_WSS_AppMarketplace, "accessor", typeof(ArgumentNullException));
		}
		if (!Guid.TryParse(requestId, out var result))
		{
			ULS.SendTraceTag(3540820u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App Request ID {0}", requestId);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_InvalidRequestID", requestId));
		}
		SPAppRequest requestById = accessor.GetRequestById(result);
		if (requestById == null)
		{
			ULS.SendTraceTag(3540821u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with specified ID {0}", requestId);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_RequestIdOutOfRange", requestId));
		}
		return requestById;
	}

	internal List<SPAppMetadata> GetRequestedApps(SPUser user, string keyword, SPAppRequestStatus status, CorporateCatalogSortOption sort, uint maxApp, out bool tooManyApps)
	{
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		IEnumerable<SPAppMetadata> requestedApps = GetRequestedApps(user, status, 500u);
		if (requestedApps.Count() >= 500)
		{
			tooManyApps = true;
			return list;
		}
		tooManyApps = false;
		IEnumerable<SPAppMetadata> enumerable = requestedApps.Where((SPAppMetadata appMetadata) => appMetadata.Title != null && appMetadata.Title.IndexOf(keyword, StringComparison.CurrentCultureIgnoreCase) >= 0);
		switch (sort)
		{
		case CorporateCatalogSortOption.ByTitleAscending:
			enumerable = enumerable.OrderBy((SPAppMetadata appMetadata) => appMetadata.Title, StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true));
			break;
		case CorporateCatalogSortOption.ByDateDescending:
			enumerable = enumerable.OrderByDescending((SPAppMetadata appMetadata) => appMetadata.License.AppearanceDate);
			break;
		}
		int num = 0;
		foreach (SPAppMetadata item in enumerable)
		{
			list.Add(item);
			num++;
			if (num > maxApp)
			{
				break;
			}
		}
		return list;
	}

	internal List<SPAppRequest> GetPendingPermissionRequestsForProductId(Guid productId)
	{
		List<SPListItem> listItemsbyProductIdForStatus = GetListItemsbyProductIdForStatus(productId, SPAppRequestStatus.PendingPermission);
		List<SPAppRequest> list = new List<SPAppRequest>();
		if (listItemsbyProductIdForStatus != null)
		{
			foreach (SPListItem item2 in listItemsbyProductIdForStatus)
			{
				try
				{
					SPAppRequest item = new SPAppRequest(item2);
					list.Add(item);
				}
				catch (Exception ex)
				{
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						ULS.SendTraceTag(3540822u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to read data from app requests list item with critical exception: {0}", ex);
						throw;
					}
					ULS.SendTraceTag(3540823u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Skip the current app requests list item because of an error. Error: {0}", ex);
				}
			}
		}
		return list;
	}

	private List<SPListItem> GetListItemsbyProductIdForStatus(Guid productId, SPAppRequestStatus requestStatus)
	{
		string statusExpression = GetStatusExpression(requestStatus, site.RootWeb.Language);
		string productIdExpression = GetProductIdExpression(productId);
		string query = string.Format(CultureInfo.InvariantCulture, "<Where><And>{0}{1}</And></Where>", new object[2] { productIdExpression, statusExpression });
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = query;
		sPQuery.RowLimit = site.WebApplication.MaxItemsPerThrottledOperation;
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		SPListItemCollection sPListItemCollection = null;
		List<SPListItem> list = new List<SPListItem>();
		while (sPListItemCollection == null || sPListItemCollection.ListItemCollectionPosition != null)
		{
			using (new SPMonitoredScope("SPAppRequestsAccessor.GetListItemsForStatus", TraceSeverity.Medium, new SPRequestUsageCounter()))
			{
				bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
				try
				{
					SPSecurity.CatchAccessDeniedException = false;
					if (sPListItemCollection != null)
					{
						sPQuery.ListItemCollectionPosition = sPListItemCollection.ListItemCollectionPosition;
					}
					sPListItemCollection = appRequestList.GetItems(sPQuery);
				}
				finally
				{
					SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
				}
			}
			if (sPListItemCollection == null)
			{
				continue;
			}
			foreach (SPListItem item in sPListItemCollection)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<SPAppMetadata> GetRequestedApps(SPUser user, SPAppRequestStatus status, uint maxApp)
	{
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		user = site.RootWeb.SiteUsers.GetByLoginNoThrow(user.LoginName);
		if (user == null)
		{
			return list;
		}
		string query = BuildQueryString(user, status, site.RootWeb.Language);
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = query;
		sPQuery.RowLimit = site.WebApplication.MaxItemsPerThrottledOperation;
		if (sPQuery.RowLimit > maxApp)
		{
			sPQuery.RowLimit = maxApp;
		}
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		SPListItemCollection sPListItemCollection = null;
		while (sPListItemCollection == null || sPListItemCollection.ListItemCollectionPosition != null)
		{
			using (new SPMonitoredScope("SPAppRequestsAccessor.GetRequestedApps", TraceSeverity.Medium, new SPRequestUsageCounter()))
			{
				bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
				try
				{
					SPSecurity.CatchAccessDeniedException = false;
					if (sPListItemCollection != null)
					{
						sPQuery.ListItemCollectionPosition = sPListItemCollection.ListItemCollectionPosition;
					}
					sPListItemCollection = appRequestList.GetItems(sPQuery);
				}
				finally
				{
					SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
				}
			}
			if (sPListItemCollection == null)
			{
				continue;
			}
			foreach (SPListItem item in sPListItemCollection)
			{
				try
				{
					SPAppRequest sPAppRequest = new SPAppRequest(item);
					SPAppMetadata sPAppMetadata = new SPAppMetadata();
					sPAppMetadata.License = new OfficeLicense();
					sPAppMetadata.License.ContentMarket = sPAppRequest.ContentMarket;
					sPAppMetadata.License.BillingMarket = sPAppRequest.BillingMarket;
					sPAppMetadata.Title = sPAppRequest.Title;
					sPAppMetadata.ThumbnailUrl = sPAppRequest.ThumbnailUrl;
					sPAppMetadata.Catalog = ((sPAppRequest.Catalog == 1) ? SPAppMetadataCatalogType.Corporate : SPAppMetadataCatalogType.OfficeOnline);
					sPAppMetadata.AssetId = sPAppRequest.AssetID;
					sPAppMetadata.RequestStatus = sPAppRequest.Status;
					sPAppMetadata.RequestId = sPAppRequest.RequestID.ToString();
					sPAppMetadata.ProductId = sPAppRequest.ProductID;
					if (sPAppRequest.Catalog == 1 && sPAppRequest.Status == SPAppRequestStatus.PendingPermission)
					{
						sPAppMetadata.ID = sPAppRequest.ProductID.ToString("D");
					}
					list.Add(sPAppMetadata);
				}
				catch (Exception ex)
				{
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						ULS.SendTraceTag(1980514u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to read data from app requests list item with critical exception: {0}", ex);
						throw;
					}
					ULS.SendTraceTag(1980515u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Skip the current app requests list item because of an error. Error: {0}", ex);
				}
			}
		}
		return list;
	}

	internal void DeleteRequest(SPAppRequest appRequest)
	{
		if (appRequest == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(3540824u, ULSCat.msoulscat_WSS_AppMarketplace, "appRequest", typeof(ArgumentNullException));
		}
		try
		{
			SPListItem itemByUniqueId = appRequestList.GetItemByUniqueId(appRequest.RequestID);
			itemByUniqueId.Delete();
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(3540825u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with ID {0} for removal", appRequest.RequestID);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_RequestIdOutOfRange", appRequest.RequestID));
		}
	}

	internal Guid AddRequest(SPAppRequest appRequest)
	{
		SPListItem sPListItem = appRequestList.AddItem();
		sPListItem[GuidConstants.ContentTypeIDFieldID] = new SPContentTypeId("0x0112");
		if (appRequest.Status == SPAppRequestStatus.PendingPermission)
		{
			appRequest.Status = SPAppRequestStatus.PendingPermission;
		}
		else
		{
			appRequest.Status = SPAppRequestStatus.NewRequest;
		}
		CopyTo(appRequest, sPListItem);
		sPListItem.Update();
		return sPListItem.UniqueId;
	}

	internal SPAppRequest GetRequestById(Guid appRequestId)
	{
		SPAppRequest result = null;
		try
		{
			SPListItem itemByUniqueId = appRequestList.GetItemByUniqueId(appRequestId);
			result = new SPAppRequest(itemByUniqueId);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1980544u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with Id {0}.", appRequestId);
		}
		return result;
	}

	internal void UpdateAppRequest(SPAppRequest appRequest)
	{
		if (appRequest == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1980545u, ULSCat.msoulscat_WSS_AppMarketplace, "appRequest", typeof(ArgumentNullException));
		}
		try
		{
			SPListItem itemByUniqueId = appRequestList.GetItemByUniqueId(appRequest.RequestID);
			CopyTo(appRequest, itemByUniqueId);
			itemByUniqueId.Update();
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1980546u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with ID {0}", appRequest.RequestID);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_RequestIdOutOfRange", appRequest.RequestID));
		}
	}

	internal string GetAppRequestApproveRejectPageUrlForRequest(Guid requestId)
	{
		return SPUtility.GetWebLayoutsFolder(appRequestList.ParentWeb) + "appapprovereject.aspx?" + SPHttpUtility.UrlKeyValueEncode("requestid", requestId.ToString("B"));
	}

	internal string GetAppRequestStorePurchaseUrl(Guid requestId)
	{
		SPListItem itemByUniqueId = appRequestList.GetItemByUniqueId(requestId);
		return appRequestList.ParentWeb.Url + "/AppRequests/EditForm.aspx?ID=" + itemByUniqueId.ID;
	}

	private static string BuildQueryString(SPUser user, SPAppRequestStatus status, uint locale)
	{
		string requesterExpression = GetRequesterExpression(user);
		string contentTypeExpression = GetContentTypeExpression("0x0112");
		string statusExpression = GetStatusExpression(status, locale);
		return string.Format(CultureInfo.InvariantCulture, "<Where><And><And>{0}{1}</And>{2}</And></Where>", new object[3] { requesterExpression, statusExpression, contentTypeExpression });
	}

	private static string GetStatusExpression(SPAppRequestStatus status, uint locale)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		SPAppRequestStatus[] allStatus = AllStatus;
		foreach (SPAppRequestStatus sPAppRequestStatus in allStatus)
		{
			if ((status & sPAppRequestStatus) != 0)
			{
				if (num == 0)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<In><FieldRef ID='{0}'/><Values><Value Type='Text'>{1}</Value>", new object[2]
					{
						GuidConstants.AppRequestStatusFieldID,
						SPAppRequest.GetStatusAsLocalizedText(locale, sPAppRequestStatus)
					});
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type='Text'>{0}</Value>", new object[1] { SPAppRequest.GetStatusAsLocalizedText(locale, sPAppRequestStatus) });
				}
				num++;
			}
		}
		if (num > 0)
		{
			stringBuilder.Append("</Values></In>");
		}
		return stringBuilder.ToString();
	}

	private static string GetRequesterExpression(SPUser user)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef ID='{0}' LookupId='TRUE' /><Value Type='Lookup'>{1}</Value></Eq>", new object[2]
		{
			GuidConstants.AppRequesterFieldID,
			user.ID
		});
	}

	private static string GetProductIdExpression(Guid productId)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef ID='{0}' /><Value Type='Guid'>{1}</Value></Eq>", new object[2]
		{
			GuidConstants.ProductIDFieldID,
			productId.ToString("B")
		});
	}

	private static string GetContentTypeExpression(string contentTypeId)
	{
		if (string.IsNullOrWhiteSpace(contentTypeId))
		{
			return null;
		}
		return string.Format(CultureInfo.InvariantCulture, "<BeginsWith><FieldRef ID='{0}'/><Value Type='Text'>{1}</Value></BeginsWith>", new object[2] { "{03e45e84-1992-4d42-9116-26f756012634}", contentTypeId });
	}

	private void CopyTo(SPAppRequest appRequest, SPListItem listItem)
	{
		if (appRequest.RequestedBy != null)
		{
			appRequest.RequestedBy = appRequestList.ParentWeb.EnsureUser(appRequest.RequestedBy.LoginName);
		}
		SPAppRequest.CopyTo(appRequest, listItem);
	}
}
