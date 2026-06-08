using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SiteManagerUtils
{
	internal const string CachedReportsKey = "CachedReports";

	internal const SPBasePermissions MovePermissions = (SPBasePermissions)1174863872uL;

	internal static LongRunningOperationStatus[] GetAllDeadMoveItemsJobs()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		Guid siteID = SPContext.Current.Site.ID;
		string userId = ((SPMember)SPContext.Current.Web.CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
		string jobType = Enum.GetName(typeof(LongRunningOperationJob.OperationType), LongRunningOperationJob.OperationType.Move);
		string jobStatus = Enum.GetName(typeof(LongRunningOperationJob.OperationStatus), LongRunningOperationJob.OperationStatus.Running);
		ArrayList allItems = new ArrayList();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				LongRunningOperationStatus[] allJobsForCurrentUser = LongRunningOperationStatus.GetAllJobsForCurrentUser(val, jobType, jobStatus, userId);
				LongRunningOperationStatus[] array = allJobsForCurrentUser;
				foreach (LongRunningOperationStatus longRunningOperationStatus in array)
				{
					if (longRunningOperationStatus.HasTimedOut)
					{
						allItems.Add(longRunningOperationStatus);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return (LongRunningOperationStatus[])allItems.ToArray(typeof(LongRunningOperationStatus));
	}

	internal static LongRunningOperationStatus[] GetAllJobsForUser()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		Guid siteID = SPContext.Current.Site.ID;
		if (SPContext.Current.Site.OpenWeb().CurrentUser.IsSiteAdmin)
		{
			return LongRunningOperationStatus.GetAllJobs(SPContext.Current.Site);
		}
		string userId = ((SPMember)SPContext.Current.Site.OpenWeb().CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
		string jobType = string.Empty;
		string jobStatus = string.Empty;
		LongRunningOperationStatus[] allJobs = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				allJobs = LongRunningOperationStatus.GetAllJobsForCurrentUser(val, jobType, jobStatus, userId);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return allJobs;
	}

	internal static bool IsDocumentSetContentTypeId(SPContentTypeId contentTypeId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(contentTypeId, "contentTypeId");
		return ((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeIds.DocumentSet);
	}

	internal static bool IsDocumentSetProgId(string folderProgId)
	{
		CommonUtilities.ConfirmNotNull(folderProgId, "folderProgId");
		return folderProgId.Equals("Sharepoint.DocumentSet", StringComparison.OrdinalIgnoreCase);
	}

	internal static ICachedListItem GetCachedItemFromItem(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
		List<FieldMetaData> fieldInfo = null;
		return CachedListItemFactory.CreateCachedListItem(item, null, parentIsWeb: false, objectFactory, ref fieldInfo);
	}

	internal static string ReportsListItemTitleIdOrTitle(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		ICachedListItem cachedItemFromItem = GetCachedItemFromItem(item);
		return ReportsListItemTitleIdOrTitle(cachedItemFromItem);
	}

	internal static string ReportsListItemTitleIdOrTitle(ICachedListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		string text = item[RootProvisioner.ReportsListTitleIdInternalName] as string;
		string value = string.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			value = Resources.GetString(text);
		}
		if (!string.IsNullOrEmpty(value))
		{
			return text;
		}
		return item[SPBuiltInFieldId.Title] as string;
	}

	internal static string ReportsListItemDescriptionIdOrDescription(ICachedListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		string text = item[RootProvisioner.ReportsListDescIdInternalName] as string;
		string value = string.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			value = Resources.GetString(text);
		}
		if (!string.IsNullOrEmpty(value))
		{
			return text;
		}
		return item[FieldId.Description] as string;
	}

	internal static string GetStringFromResourceFileIfExists(string stringId)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(stringId, "stringId");
		string text = Resources.GetString(stringId);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return stringId;
	}

	internal static Dictionary<string, ListItem> GetSmtReports()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
		ICachedList childListByUrl = objectFactory.RootArea.GetChildListByUrl("Reports List");
		Dictionary<string, ListItem> dictionary = new Dictionary<string, ListItem>();
		if (childListByUrl == null)
		{
			return dictionary;
		}
		SPQuery val = new SPQuery();
		val.Query = ContentIterator.ItemEnumerationOrderByID;
		List<ICachedObjectWrapper> itemsFetched = new List<ICachedObjectWrapper>();
		List<ICachedListItem> childForListByQuery = objectFactory.RootArea.GetChildForListByQuery(childListByUrl.TitleResource.GetValueForUICulture(null), val, SPContext.Current.Web, onlyPopulateCache: false, ref itemsFetched);
		if (childForListByQuery == null)
		{
			ULS.SendTraceTag(947288173u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "GetSmtReports: There are no site management reports for the current user");
		}
		else
		{
			foreach (ICachedListItem item in childForListByQuery)
			{
				if (item.UserHasRights(SPContext.Current.Web, (SPBasePermissions)1) && AudienceManager.IsCurrentUserInAudienceOf(AudienceLoader.GetAudienceLoader(), item[FieldId.AudienceTargeting] as string, showUntargetedAudience: true))
				{
					string key = item.ListItemId.ToString(CultureInfo.InvariantCulture);
					string text = ReportsListItemTitleIdOrTitle(item);
					string value = ReportsListItemDescriptionIdOrDescription(item);
					ListItem value2 = new ListItem(text, value);
					dictionary.Add(key, value2);
				}
			}
		}
		return dictionary;
	}

	internal static string GetFieldRefXml(string internalName)
	{
		return string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { internalName });
	}
}
