using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingPageRouter : IPublishingPageRouter
{
	bool IPublishingPageRouter.RoutePublishingPage(PublishingPage originalPage, string checkInComments, out string finalDestination)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		SPListItem itemToRoute = ((ScheduledItem)originalPage).ListItem;
		SPWeb web = itemToRoute.Web;
		bool routeSucceeded = false;
		finalDestination = string.Empty;
		EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(web);
		if (ecmDocumentRoutingWeb.IsRoutingEnabled)
		{
			string finalFolderUrl = string.Empty;
			SPResourcePath finalFolderPath = SPResourcePath.FromDecodedUrl(string.Empty);
			SPFolder val = itemToRoute.File.ParentFolder;
			SPResourcePath currentFolderUrl = val.ServerRelativePath;
			CommonUtilities.RunWithElevatedSiteAndWebEx(web.Site, web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
			{
				EcmDocumentRoutingWeb ecmDocumentRoutingWeb2 = new EcmDocumentRoutingWeb(webElev);
				EcmDocumentRouter router = ecmDocumentRoutingWeb2.Router;
				string finalRoutingDestinationFolderUrl = router.GetFinalRoutingDestinationFolderUrl(itemToRoute);
				if (!string.IsNullOrEmpty(finalRoutingDestinationFolderUrl))
				{
					Uri uri = new Uri(finalRoutingDestinationFolderUrl);
					finalFolderUrl = ((uri != null) ? uri.AbsolutePath : string.Empty);
					finalFolderPath = ((uri != null) ? SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(uri.AbsolutePath, false)) : SPResourcePath.FromDecodedUrl(string.Empty));
					routeSucceeded = !string.IsNullOrEmpty(finalFolderUrl);
				}
				if (!routeSucceeded)
				{
					SPFolder targetFolder = webElev.GetFolder(currentFolderUrl);
					DocumentRouterAutoFolderSettings autoFolderSettings = ecmDocumentRoutingWeb2.AutoFolderSettings;
					AutoFolderHelper.GetOrCreateVolumeBasedAutoFolder(autoFolderSettings, ref targetFolder);
					finalFolderUrl = targetFolder.ServerRelativeUrl;
					finalFolderPath = targetFolder.ServerRelativePath;
				}
				routeSucceeded = !string.IsNullOrEmpty(finalFolderUrl);
			});
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(val.Path);
			if (routeSucceeded && finalFolderUrl != SPResourcePath.GetDecodedUrlOrDefault(val.ServerRelativePath))
			{
				val = web.GetFolder(finalFolderPath);
			}
			if (decodedUrlOrDefault.Equals(SPResourcePath.GetDecodedUrlOrDefault(val.Path), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return SavePageToFinalLocation(ecmDocumentRoutingWeb, val, itemToRoute, checkInComments, out finalDestination);
		}
		return false;
	}

	private static bool SavePageToFinalLocation(EcmDocumentRoutingWeb edrWeb, SPFolder targetLocation, SPListItem itemToRoute, string checkInComments, out string routedDestination)
	{
		//IL_0102: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Invalid comparison between Unknown and I4
		routedDestination = string.Empty;
		if (edrWeb == null || itemToRoute == null || targetLocation == null)
		{
			return false;
		}
		SPWeb contextWeb = edrWeb.ContextWeb;
		SPFile file = itemToRoute.File;
		if (itemToRoute.ParentList.EnableModeration && itemToRoute.HasPublishedVersion)
		{
			ULS.SendTraceTag(1731226673u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Page Routing: Page {0} was not routed because it was already published", itemToRoute.Url);
			return false;
		}
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(itemToRoute.Path);
		string fileName = Path.GetFileName(SPResourcePath.GetDecodedUrlOrDefault(itemToRoute.Path));
		string text = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(targetLocation.ServerRelativePath), fileName);
		bool flag = false;
		try
		{
			try
			{
				file.MoveTo(text, (SPMoveOperations)64, false);
				ULS.SendTraceTag(1731226674u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine Page Router: Successfully routed item {0} to {1}", decodedUrlOrDefault, text);
				flag = true;
			}
			catch (DirectoryNotFoundException)
			{
				ULS.SendTraceTag(1731226675u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine Page Router: Routing failed because the target library could not be found.  Intended final destination: {0}", targetLocation.ServerRelativePath);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				string text2 = OfficialFileCore.MakeUniqueName(fileName, targetLocation, contextWeb, bIsDocSet: false, 1);
				text = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(targetLocation.ServerRelativePath), text2);
				file.MoveTo(text, (SPMoveOperations)64, false);
				ULS.SendTraceTag(1731226676u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine Page Router: Successfully routed item {0} to {1} after a name conflict: {2}", decodedUrlOrDefault, text2, ((Exception)(object)ex3).Message);
				flag = true;
			}
			if (flag)
			{
				if ((int)file.CheckOutType != 2)
				{
					file.CheckIn(checkInComments);
				}
				routedDestination = contextWeb.Site.MakeFullUrl(SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath));
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1731226677u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine Page Router: Routing publishing page {0} failed: {1}", decodedUrlOrDefault, ex4.Message);
		}
		return flag;
	}
}
