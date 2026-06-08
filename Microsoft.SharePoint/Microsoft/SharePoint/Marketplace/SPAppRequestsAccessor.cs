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

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CFC RID: 7420
	internal class SPAppRequestsAccessor : IDisposable
	{
		// Token: 0x0601259B RID: 75163 RVA: 0x0070A7EC File Offset: 0x007089EC
		internal SPAppRequestsAccessor(SPWeb clientWeb)
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(clientWeb);
			this.site = new SPSite(settings.HostSiteId);
			this.appRequestList = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(this.site.RootWeb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
			if (this.appRequestList == null)
			{
				ULS.SendTraceTag(1980512U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "App Requests List does not exists on the host site {0}.", new object[] { this.site.Url });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_MissingAppRequestsList", new object[] { this.site.Url }));
			}
		}

		// Token: 0x0601259C RID: 75164 RVA: 0x0070A891 File Offset: 0x00708A91
		public void Dispose()
		{
			if (this.site != null)
			{
				this.site.Dispose();
				this.site = null;
			}
		}

		// Token: 0x0601259D RID: 75165 RVA: 0x0070A8AD File Offset: 0x00708AAD
		internal static bool DoesListHavePermissionFlowSchema(SPList list)
		{
			return list.Fields.GetFieldById(GuidConstants.AppRequestPermissionXMLFieldID, false) != null;
		}

		// Token: 0x0601259E RID: 75166 RVA: 0x0070A938 File Offset: 0x00708B38
		internal static List<SPAppMetadata> GetRequestedApps(SPWeb cleintWeb, SPUser user, string keyword, SPAppRequestStatus status, CorporateCatalogSortOption sort, uint maxApp, out bool tooManyApps)
		{
			List<SPAppMetadata> appList = null;
			bool tooMany = false;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPAppRequestsAccessor spappRequestsAccessor = new SPAppRequestsAccessor(cleintWeb))
				{
					appList = spappRequestsAccessor.GetRequestedApps(user, keyword, status, sort, maxApp, out tooMany);
				}
			});
			tooManyApps = tooMany;
			return appList;
		}

		// Token: 0x0601259F RID: 75167 RVA: 0x0070A9A8 File Offset: 0x00708BA8
		internal static SPAppRequest GetAppRequestFromId(string requestId, SPAppRequestsAccessor accessor)
		{
			if (requestId == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(3540818U, ULSCat.msoulscat_WSS_AppMarketplace, "requestId", typeof(ArgumentNullException));
			}
			if (accessor == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(3540819U, ULSCat.msoulscat_WSS_AppMarketplace, "accessor", typeof(ArgumentNullException));
			}
			Guid guid;
			if (!Guid.TryParse(requestId, out guid))
			{
				ULS.SendTraceTag(3540820U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App Request ID {0}", new object[] { requestId });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_InvalidRequestID", new object[] { requestId }));
			}
			SPAppRequest requestById = accessor.GetRequestById(guid);
			if (requestById == null)
			{
				ULS.SendTraceTag(3540821U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with specified ID {0}", new object[] { requestId });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_RequestIdOutOfRange", new object[] { requestId }));
			}
			return requestById;
		}

		// Token: 0x060125A0 RID: 75168 RVA: 0x0070AADC File Offset: 0x00708CDC
		internal List<SPAppMetadata> GetRequestedApps(SPUser user, string keyword, SPAppRequestStatus status, CorporateCatalogSortOption sort, uint maxApp, out bool tooManyApps)
		{
			List<SPAppMetadata> list = new List<SPAppMetadata>();
			IEnumerable<SPAppMetadata> requestedApps = this.GetRequestedApps(user, status, 500U);
			if (requestedApps.Count<SPAppMetadata>() >= 500)
			{
				tooManyApps = true;
				return list;
			}
			tooManyApps = false;
			IEnumerable<SPAppMetadata> enumerable = requestedApps.Where<SPAppMetadata>((SPAppMetadata appMetadata) => appMetadata.Title != null && appMetadata.Title.IndexOf(keyword, StringComparison.CurrentCultureIgnoreCase) >= 0);
			switch (sort)
			{
			case CorporateCatalogSortOption.ByTitleAscending:
				enumerable = enumerable.OrderBy<SPAppMetadata, string>((SPAppMetadata appMetadata) => appMetadata.Title, StringComparer.Create(CultureInfo.CurrentUICulture, true));
				break;
			case CorporateCatalogSortOption.ByDateDescending:
				enumerable = enumerable.OrderByDescending<SPAppMetadata, DateTime>((SPAppMetadata appMetadata) => appMetadata.License.AppearanceDate);
				break;
			}
			int num = 0;
			foreach (SPAppMetadata spappMetadata in enumerable)
			{
				list.Add(spappMetadata);
				num++;
				if ((long)num > (long)((ulong)maxApp))
				{
					break;
				}
			}
			return list;
		}

		// Token: 0x060125A1 RID: 75169 RVA: 0x0070ABF4 File Offset: 0x00708DF4
		internal List<SPAppRequest> GetPendingPermissionRequestsForProductId(Guid productId)
		{
			List<SPListItem> listItemsbyProductIdForStatus = this.GetListItemsbyProductIdForStatus(productId, SPAppRequestStatus.PendingPermission);
			List<SPAppRequest> list = new List<SPAppRequest>();
			if (listItemsbyProductIdForStatus != null)
			{
				foreach (SPListItem splistItem in listItemsbyProductIdForStatus)
				{
					try
					{
						SPAppRequest spappRequest = new SPAppRequest(splistItem);
						list.Add(spappRequest);
					}
					catch (Exception ex)
					{
						if (MarketplaceUtilities.IsCriticalException(ex))
						{
							ULS.SendTraceTag(3540822U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to read data from app requests list item with critical exception: {0}", new object[] { ex });
							throw;
						}
						ULS.SendTraceTag(3540823U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Skip the current app requests list item because of an error. Error: {0}", new object[] { ex });
					}
				}
			}
			return list;
		}

		// Token: 0x060125A2 RID: 75170 RVA: 0x0070ACD0 File Offset: 0x00708ED0
		private List<SPListItem> GetListItemsbyProductIdForStatus(Guid productId, SPAppRequestStatus requestStatus)
		{
			string statusExpression = SPAppRequestsAccessor.GetStatusExpression(requestStatus, this.site.RootWeb.Language);
			string productIdExpression = SPAppRequestsAccessor.GetProductIdExpression(productId);
			string text = string.Format(CultureInfo.InvariantCulture, "<Where><And>{0}{1}</And></Where>", new object[] { productIdExpression, statusExpression });
			SPQuery spquery = new SPQuery();
			spquery.Query = text;
			spquery.RowLimit = this.site.WebApplication.MaxItemsPerThrottledOperation;
			spquery.ViewAttributes = "Scope=\"Recursive\"";
			SPListItemCollection splistItemCollection = null;
			List<SPListItem> list = new List<SPListItem>();
			while (splistItemCollection == null || splistItemCollection.ListItemCollectionPosition != null)
			{
				using (new SPMonitoredScope("SPAppRequestsAccessor.GetListItemsForStatus", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter()
				}))
				{
					bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
					try
					{
						SPSecurity.CatchAccessDeniedException = false;
						if (splistItemCollection != null)
						{
							spquery.ListItemCollectionPosition = splistItemCollection.ListItemCollectionPosition;
						}
						splistItemCollection = this.appRequestList.GetItems(spquery);
					}
					finally
					{
						SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
					}
				}
				if (splistItemCollection != null)
				{
					foreach (object obj in splistItemCollection)
					{
						SPListItem splistItem = (SPListItem)obj;
						list.Add(splistItem);
					}
				}
			}
			return list;
		}

		// Token: 0x060125A3 RID: 75171 RVA: 0x0070AE44 File Offset: 0x00709044
		private List<SPAppMetadata> GetRequestedApps(SPUser user, SPAppRequestStatus status, uint maxApp)
		{
			List<SPAppMetadata> list = new List<SPAppMetadata>();
			user = this.site.RootWeb.SiteUsers.GetByLoginNoThrow(user.LoginName);
			if (user == null)
			{
				return list;
			}
			string text = SPAppRequestsAccessor.BuildQueryString(user, status, this.site.RootWeb.Language);
			SPQuery spquery = new SPQuery();
			spquery.Query = text;
			spquery.RowLimit = this.site.WebApplication.MaxItemsPerThrottledOperation;
			if (spquery.RowLimit > maxApp)
			{
				spquery.RowLimit = maxApp;
			}
			spquery.ViewAttributes = "Scope=\"Recursive\"";
			SPListItemCollection splistItemCollection = null;
			while (splistItemCollection == null || splistItemCollection.ListItemCollectionPosition != null)
			{
				using (new SPMonitoredScope("SPAppRequestsAccessor.GetRequestedApps", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter()
				}))
				{
					bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
					try
					{
						SPSecurity.CatchAccessDeniedException = false;
						if (splistItemCollection != null)
						{
							spquery.ListItemCollectionPosition = splistItemCollection.ListItemCollectionPosition;
						}
						splistItemCollection = this.appRequestList.GetItems(spquery);
					}
					finally
					{
						SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
					}
				}
				if (splistItemCollection != null)
				{
					foreach (object obj in splistItemCollection)
					{
						SPListItem splistItem = (SPListItem)obj;
						try
						{
							SPAppRequest spappRequest = new SPAppRequest(splistItem);
							SPAppMetadata spappMetadata = new SPAppMetadata();
							spappMetadata.License = new OfficeLicense();
							spappMetadata.License.ContentMarket = spappRequest.ContentMarket;
							spappMetadata.License.BillingMarket = spappRequest.BillingMarket;
							spappMetadata.Title = spappRequest.Title;
							spappMetadata.ThumbnailUrl = spappRequest.ThumbnailUrl;
							spappMetadata.Catalog = ((spappRequest.Catalog == 1) ? SPAppMetadataCatalogType.Corporate : SPAppMetadataCatalogType.OfficeOnline);
							spappMetadata.AssetId = spappRequest.AssetID;
							spappMetadata.RequestStatus = spappRequest.Status;
							spappMetadata.RequestId = spappRequest.RequestID.ToString();
							spappMetadata.ProductId = spappRequest.ProductID;
							if (spappRequest.Catalog == 1 && spappRequest.Status == SPAppRequestStatus.PendingPermission)
							{
								spappMetadata.ID = spappRequest.ProductID.ToString("D");
							}
							list.Add(spappMetadata);
						}
						catch (Exception ex)
						{
							if (MarketplaceUtilities.IsCriticalException(ex))
							{
								ULS.SendTraceTag(1980514U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to read data from app requests list item with critical exception: {0}", new object[] { ex });
								throw;
							}
							ULS.SendTraceTag(1980515U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Skip the current app requests list item because of an error. Error: {0}", new object[] { ex });
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060125A4 RID: 75172 RVA: 0x0070B148 File Offset: 0x00709348
		internal void DeleteRequest(SPAppRequest appRequest)
		{
			if (appRequest == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(3540824U, ULSCat.msoulscat_WSS_AppMarketplace, "appRequest", typeof(ArgumentNullException));
			}
			try
			{
				SPListItem itemByUniqueId = this.appRequestList.GetItemByUniqueId(appRequest.RequestID);
				itemByUniqueId.Delete();
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(3540825U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with ID {0} for removal", new object[] { appRequest.RequestID });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_RequestIdOutOfRange", new object[] { appRequest.RequestID }));
			}
		}

		// Token: 0x060125A5 RID: 75173 RVA: 0x0070B1F8 File Offset: 0x007093F8
		internal Guid AddRequest(SPAppRequest appRequest)
		{
			SPListItem splistItem = this.appRequestList.AddItem();
			splistItem[GuidConstants.ContentTypeIDFieldID] = new SPContentTypeId("0x0112");
			if (appRequest.Status == SPAppRequestStatus.PendingPermission)
			{
				appRequest.Status = SPAppRequestStatus.PendingPermission;
			}
			else
			{
				appRequest.Status = SPAppRequestStatus.NewRequest;
			}
			this.CopyTo(appRequest, splistItem);
			splistItem.Update();
			return splistItem.UniqueId;
		}

		// Token: 0x060125A6 RID: 75174 RVA: 0x0070B260 File Offset: 0x00709460
		internal SPAppRequest GetRequestById(Guid appRequestId)
		{
			SPAppRequest spappRequest = null;
			try
			{
				SPListItem itemByUniqueId = this.appRequestList.GetItemByUniqueId(appRequestId);
				spappRequest = new SPAppRequest(itemByUniqueId);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1980544U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with Id {0}.", new object[] { appRequestId });
			}
			return spappRequest;
		}

		// Token: 0x060125A7 RID: 75175 RVA: 0x0070B2C0 File Offset: 0x007094C0
		internal void UpdateAppRequest(SPAppRequest appRequest)
		{
			if (appRequest == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1980545U, ULSCat.msoulscat_WSS_AppMarketplace, "appRequest", typeof(ArgumentNullException));
			}
			try
			{
				SPListItem itemByUniqueId = this.appRequestList.GetItemByUniqueId(appRequest.RequestID);
				this.CopyTo(appRequest, itemByUniqueId);
				itemByUniqueId.Update();
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1980546U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find the app request with ID {0}", new object[] { appRequest.RequestID });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_RequestIdOutOfRange", new object[] { appRequest.RequestID }));
			}
		}

		// Token: 0x1700592E RID: 22830
		// (get) Token: 0x060125A8 RID: 75176 RVA: 0x0070B378 File Offset: 0x00709578
		internal string AppRequestListDefaultViewUrl
		{
			get
			{
				return this.appRequestList.ParentWeb.Site.MakeFullUrl(this.appRequestList.DefaultViewUrl);
			}
		}

		// Token: 0x060125A9 RID: 75177 RVA: 0x0070B39A File Offset: 0x0070959A
		internal string GetAppRequestApproveRejectPageUrlForRequest(Guid requestId)
		{
			return SPUtility.GetWebLayoutsFolder(this.appRequestList.ParentWeb) + "appapprovereject.aspx?" + SPHttpUtility.UrlKeyValueEncode("requestid", requestId.ToString("B"));
		}

		// Token: 0x060125AA RID: 75178 RVA: 0x0070B3CC File Offset: 0x007095CC
		internal string GetAppRequestStorePurchaseUrl(Guid requestId)
		{
			SPListItem itemByUniqueId = this.appRequestList.GetItemByUniqueId(requestId);
			return this.appRequestList.ParentWeb.Url + "/AppRequests/EditForm.aspx?ID=" + itemByUniqueId.ID;
		}

		// Token: 0x060125AB RID: 75179 RVA: 0x0070B40C File Offset: 0x0070960C
		private static string BuildQueryString(SPUser user, SPAppRequestStatus status, uint locale)
		{
			string requesterExpression = SPAppRequestsAccessor.GetRequesterExpression(user);
			string contentTypeExpression = SPAppRequestsAccessor.GetContentTypeExpression("0x0112");
			string statusExpression = SPAppRequestsAccessor.GetStatusExpression(status, locale);
			return string.Format(CultureInfo.InvariantCulture, "<Where><And><And>{0}{1}</And>{2}</And></Where>", new object[] { requesterExpression, statusExpression, contentTypeExpression });
		}

		// Token: 0x060125AC RID: 75180 RVA: 0x0070B460 File Offset: 0x00709660
		private static string GetStatusExpression(SPAppRequestStatus status, uint locale)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (SPAppRequestStatus spappRequestStatus in SPAppRequestsAccessor.AllStatus)
			{
				if ((status & spappRequestStatus) != (SPAppRequestStatus)0)
				{
					if (num == 0)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<In><FieldRef ID='{0}'/><Values><Value Type='Text'>{1}</Value>", new object[]
						{
							GuidConstants.AppRequestStatusFieldID,
							SPAppRequest.GetStatusAsLocalizedText(locale, spappRequestStatus)
						});
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type='Text'>{0}</Value>", new object[] { SPAppRequest.GetStatusAsLocalizedText(locale, spappRequestStatus) });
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

		// Token: 0x060125AD RID: 75181 RVA: 0x0070B510 File Offset: 0x00709710
		private static string GetRequesterExpression(SPUser user)
		{
			return string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef ID='{0}' LookupId='TRUE' /><Value Type='Lookup'>{1}</Value></Eq>", new object[]
			{
				GuidConstants.AppRequesterFieldID,
				user.ID
			});
		}

		// Token: 0x060125AE RID: 75182 RVA: 0x0070B550 File Offset: 0x00709750
		private static string GetProductIdExpression(Guid productId)
		{
			return string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef ID='{0}' /><Value Type='Guid'>{1}</Value></Eq>", new object[]
			{
				GuidConstants.ProductIDFieldID,
				productId.ToString("B")
			});
		}

		// Token: 0x060125AF RID: 75183 RVA: 0x0070B590 File Offset: 0x00709790
		private static string GetContentTypeExpression(string contentTypeId)
		{
			if (string.IsNullOrWhiteSpace(contentTypeId))
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "<BeginsWith><FieldRef ID='{0}'/><Value Type='Text'>{1}</Value></BeginsWith>", new object[] { "{03e45e84-1992-4d42-9116-26f756012634}", contentTypeId });
		}

		// Token: 0x060125B0 RID: 75184 RVA: 0x0070B5CA File Offset: 0x007097CA
		private void CopyTo(SPAppRequest appRequest, SPListItem listItem)
		{
			if (appRequest.RequestedBy != null)
			{
				appRequest.RequestedBy = this.appRequestList.ParentWeb.EnsureUser(appRequest.RequestedBy.LoginName);
			}
			SPAppRequest.CopyTo(appRequest, listItem);
		}

		// Token: 0x0400C196 RID: 49558
		private static SPAppRequestStatus[] AllStatus = new SPAppRequestStatus[]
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

		// Token: 0x0400C197 RID: 49559
		private SPSite site;

		// Token: 0x0400C198 RID: 49560
		private SPList appRequestList;
	}
}
