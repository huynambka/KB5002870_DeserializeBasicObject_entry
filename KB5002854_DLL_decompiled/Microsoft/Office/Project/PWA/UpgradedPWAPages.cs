using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA;

internal class UpgradedPWAPages
{
	private const string WebPartSourceFieldName = "WebPartSource";

	private const string AddedByFeatureProperty = "AddedByPWAPagesFeature";

	internal static void AdjustPWAPagesForNewFeature(SPWeb web)
	{
		AdjustForDuplicateWebParts(web, "default.aspx", "MyWork.aspx", "Tasks.aspx", "MyJobs.aspx", "Approvals.aspx", "ConfirmPDPDeletion.aspx", "Projects.aspx", "Resources.aspx", "StatusApprovalsPreview.aspx", "Timesheet.aspx", "ReviewTSDetail.aspx", "ResourceAssignments.aspx", "TeamAssignments.aspx", "IssuesAndRisks.aspx");
		RemoveAllWebParts(web, "ProjectDrilldown.aspx");
	}

	internal static void RemoveWebParts(SPWeb web, PagePartEntry[] pagesAndParts)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (pagesAndParts == null || pagesAndParts.Length == 0)
		{
			return;
		}
		(from pagePart in pagesAndParts.OfType<PagePartEntry>()
			orderby pagePart.Page
			select pagePart).Apply(delegate(PagePartEntry pagePart)
		{
			SPFile sharePointFile = GetSharePointFile(web, pagePart.Page);
			if (sharePointFile == null || !sharePointFile.Exists)
			{
				ULS.SendTraceTag(2172621u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not locate the page {0}.", new object[1] { pagePart.Page }));
			}
			else
			{
				ISharePointListItem instance = SharePointListItem.GetInstance(sharePointFile);
				RemoveWebPartsFromFile(new PSError(), instance, pagePart);
			}
		});
	}

	internal static void RemoveWebPartsFromFile(IPSError log, ISharePointListItem spListItem, PagePartEntry pagePart)
	{
		IEnumerable<WebPart> source = spListItem.WebPartList();
		IEnumerable<WebPart> source2 = source.Where((WebPart part) => string.Compare(part.GetType().Name, pagePart.WebpartType, StringComparison.OrdinalIgnoreCase) == 0);
		if (source2.Count() > 0)
		{
			source2.ToList().ForEach(delegate(WebPart partToRemove)
			{
				log.SendTraceTag(2172622u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Removing web part {0} from page {1}", pagePart.WebpartType, pagePart.Page);
				spListItem.DeleteWebPart(partToRemove);
			});
		}
	}

	internal static void AddWebpartToPage(SPWeb web, string fileUrl, WebPart webpart, int indexInZone, string zoneId)
	{
		SPFile sharePointFile = GetSharePointFile(web, "Projects.aspx");
		if (sharePointFile == null)
		{
			return;
		}
		SPLimitedWebPartManager limitedWebPartManager = sharePointFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			limitedWebPartManager.AddWebPart((WebPart)(object)webpart, zoneId, indexInZone);
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(2172623u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Failed to add the Timeline to the Project Center Page. The webPart or zone is null.");
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(2172624u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Failed to add the Timeline to the Project Center Page. The zoneIndex is less than zero.");
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(2172625u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Failed to add the Timeline to the Project Center Page. The zone is not registered in the WebPartManagers controll collection or the webpart is already in the zone.");
		}
	}

	internal static void ConnectTimelineToProjectCenter(SPWeb web)
	{
		SPFile sharePointFile = GetSharePointFile(web, "Projects.aspx");
		if (sharePointFile == null)
		{
			ULS.SendTraceTag(2172626u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Unable to connect the Project Center and Timeline webparts because we were unable to get an SPFile for the Projects.aspx page.");
			return;
		}
		SPLimitedWebPartManager limitedWebPartManager = sharePointFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		SPTimelineWebPart val = null;
		WebPart webPart = null;
		foreach (object item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
		{
			if (webPart == null && item.GetType().Name == "ProjectCenterPart")
			{
				webPart = item as WebPart;
			}
			if (val == null)
			{
				val = (SPTimelineWebPart)((item is SPTimelineWebPart) ? item : null);
			}
		}
		if (webPart == null)
		{
			ULS.SendTraceTag(2172627u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Unable to find Project Center Webpart in order to connect to the timeline.");
			return;
		}
		if (val == null)
		{
			ULS.SendTraceTag(2172628u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Unable to find a Timeline Webpart in order to connect to the Project Center webpart.");
			return;
		}
		try
		{
			limitedWebPartManager.SPConnectWebParts(webPart, limitedWebPartManager.GetProviderConnectionPoints(webPart)[0], (WebPart)(object)val, limitedWebPartManager.GetConsumerConnectionPoints((WebPart)(object)val)[0]);
		}
		catch (WebPartPageUserException)
		{
			ULS.SendTraceTag(2172629u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Unable to connect the Project Center and Timeline webparts.  A WebPartPageUserException was thrown when calling SPConnectWebParts.");
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(2172630u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Unable to connect the Project Center and Timeline webparts.  An Invalid OperationException was thrown when calling SPConnectWebParts");
		}
	}

	protected static void AdjustForDuplicateWebParts(SPWeb web, params string[] webPages)
	{
		foreach (string text in webPages)
		{
			SPFile sharePointFile = GetSharePointFile(web, text);
			if (sharePointFile == null || !sharePointFile.Exists)
			{
				ULS.SendTraceTag(2172631u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Unable to locate the page " + text + ", it may not be upgraded properly.");
			}
			else if (FindAndRemoveDuplciateWebParts(SharePointListItem.GetInstance(sharePointFile)))
			{
				ULS.SendTraceTag(2172632u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "The web parts on page " + text + " has been upgraded successfully.");
			}
			else
			{
				ULS.SendTraceTag(2172633u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Did not detect any duplicate web parts on page " + text + ".");
			}
		}
	}

	protected static void RemoveAllWebParts(SPWeb web, string pageName)
	{
		SPFile sharePointFile = GetSharePointFile(web, pageName);
		if (sharePointFile == null || !sharePointFile.Exists)
		{
			ULS.SendTraceTag(2172634u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Unable to locate the page " + pageName + ", it may still contain upgraded web parts.");
		}
		else
		{
			RemoveAllWebPartsFromListItem(SharePointListItem.GetInstance(sharePointFile));
		}
	}

	protected static bool FindAndRemoveDuplciateWebParts(ISharePointListItem sharePointListItem)
	{
		List<WebPart> list = new List<WebPart>();
		Dictionary<Type, WebPart> dictionary = new Dictionary<Type, WebPart>();
		foreach (WebPart item in sharePointListItem.WebPartList())
		{
			Type type = item.GetType();
			if (dictionary.TryGetValue(type, out var value))
			{
				if (WasWebPartAddedByPWAPagesFeature(value))
				{
					list.Add(value);
					dictionary[type] = item;
				}
				else if (WasWebPartAddedByPWAPagesFeature(item))
				{
					list.Add(item);
				}
			}
			else
			{
				dictionary[type] = item;
			}
		}
		DeleteWebPartsFromListItem(sharePointListItem, list);
		return list.Count > 0;
	}

	protected static void RemoveAllWebPartsFromListItem(ISharePointListItem sharePointListItem)
	{
		List<WebPart> list = new List<WebPart>();
		foreach (WebPart item in sharePointListItem.WebPartList())
		{
			list.Add(item);
		}
		DeleteWebPartsFromListItem(sharePointListItem, list);
	}

	internal static SPFile GetSharePointFile(SPWeb web, string filename)
	{
		//IL_000b: Expected O, but got Unknown
		try
		{
			return web.GetFile(filename);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2172635u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Unable to get file " + filename + ", an exception occured. " + ((object)ex2).ToString());
			return null;
		}
	}

	private static bool WasWebPartAddedByPWAPagesFeature(WebPart webPart)
	{
		PropertyInfo property = webPart.GetType().GetProperty("WebPartSource");
		if (property != null && property.CanRead)
		{
			object value = property.GetValue(webPart, null);
			if (value != null)
			{
				string text = value.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					return text == "AddedByPWAPagesFeature";
				}
			}
		}
		return false;
	}

	private static void DeleteWebPartsFromListItem(ISharePointListItem sharePointListItem, List<WebPart> webPartsToRemove)
	{
		sharePointListItem.DeleteWebParts(webPartsToRemove.ToArray());
	}
}
