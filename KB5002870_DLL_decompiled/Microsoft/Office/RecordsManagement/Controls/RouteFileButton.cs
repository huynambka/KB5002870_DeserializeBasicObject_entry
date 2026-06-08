using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RouteFileButton : SaveButton
{
	protected override void OnLoad(EventArgs e)
	{
		((SaveButton)this).Text = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZone_SubmitForRouting_ButtonText, CultureInfo.CurrentUICulture);
		((TemplateBasedControl)this).OnLoad(e);
	}

	protected override bool SaveItem()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Invalid comparison between Unknown and I4
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Expected O, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Invalid comparison between Unknown and I4
		if (((SaveButton)this).SaveItem())
		{
			bool routeSucceeded = false;
			EcmDocumentRoutingWeb routingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
			string serverRelativeUrl = EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.DropOffZone);
			bool targetNotFound = false;
			string specifiedTargetUrl = string.Empty;
			if (routingWeb.IsRoutingEnabled)
			{
				ElevatedSiteAndWebProcessor val = null;
				SPListItem routeItem = SPContext.Current.ListItem;
				if (routeItem == null)
				{
					throw new ArgumentException();
				}
				SPFile file = routeItem.File;
				if (file == null)
				{
					throw new ArgumentException();
				}
				SPList parentList = routeItem.ParentList;
				bool enableModeration = parentList.EnableModeration;
				bool flag = false;
				if ((int)file.CheckOutType != 2)
				{
					ULS.SendTraceTag(963929716u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: Attempting to check in file from UI: {0}", routeItem.Url);
					file.CheckIn(string.Empty);
					flag = true;
					ULS.SendTraceTag(963929717u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Checked in file from UI: {0}", routeItem.Url);
				}
				if (enableModeration && ((SPSecurableObject)routeItem).DoesUserHavePermissions((SPBasePermissions)16))
				{
					file.Approve(string.Empty);
					flag = true;
				}
				if (flag)
				{
					routeItem = CommonUtilities.GetListItemFromWeb(routeItem.Web, routeItem.Path);
					file = routeItem.File;
				}
				string displayName = routeItem.DisplayName;
				string finalUrl = routingWeb.ContextWeb.Site.MakeFullUrl(file.ServerRelativePath.DecodedUrl);
				string docIdFromListItem = DocumentId.GetDocIdFromListItem(routeItem);
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				string url = SiteAdminUrls.GetUrl((SiteAdminPages)28);
				url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("FileName"), SPHttpUtility.UrlKeyValueEncode(displayName));
				SPContentType docSetContentTypeFromShadow = DocumentSet.GetDocSetContentTypeFromShadow(routeItem.Web, routeItem.ContentType);
				if (docSetContentTypeFromShadow != null)
				{
					finalUrl = GenerateCorrectUrlBasedOnDocumentId(routeItem, docIdFromListItem);
					RedirectToMessagePage("Success", finalUrl, displayName, serverRelativeUrl, isDocSet: true, null);
				}
				ULS.SendTraceTag(830043701u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Attempting to route file from UI");
				string routeDestination = string.Empty;
				bool routedExternally = false;
				ExternalRoutingResultProperties externalRouteResult = default(ExternalRoutingResultProperties);
				bool flag2 = false;
				SPLongOperation val2 = new SPLongOperation(((Control)(object)this).Page);
				try
				{
					bool flag3 = true;
					if (enableModeration)
					{
						flag3 = routeItem.ModerationInformation != null && (int)routeItem.ModerationInformation.Status == 0;
					}
					if (flag3)
					{
						flag2 = true;
						val2.Begin();
						SPSite site = SPContext.Current.Site;
						SPWeb web = routeItem.Web;
						if (val == null)
						{
							val = (ElevatedSiteAndWebProcessor)delegate(SPSite val5, SPWeb val3, bool isNewUserToken)
							{
								//IL_0119: Unknown result type (might be due to invalid IL or missing references)
								//IL_0120: Expected O, but got Unknown
								EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(val3);
								SPListItem val4 = (isNewUserToken ? CommonUtilities.GetListItemFromWeb(val3, routeItem.Path) : routeItem);
								try
								{
									routeSucceeded = ecmDocumentRoutingWeb.Router.RouteFileToFinalLocationNowAsSystem(val4, val3, currentUser, string.Empty, out routeDestination, out externalRouteResult);
									routedExternally = externalRouteResult.IsExternalRouter;
								}
								catch (DirectoryNotFoundException ex2)
								{
									ULS.SendTraceTag(1681352056u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Target folder {0} was not found", ex2.Message);
									routeSucceeded = false;
									specifiedTargetUrl = ex2.Message;
									targetNotFound = !string.IsNullOrEmpty(specifiedTargetUrl);
								}
								catch (Exception ex3)
								{
									ULS.SendTraceTag(4338702u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to route the document. Exception: {0}", ex3.ToString());
									throw;
								}
								if (!routeSucceeded && val3.ValidateFormDigest())
								{
									SPRoleAssignment currentUserRole = new SPRoleAssignment((SPPrincipal)(object)currentUser);
									OfficialFileCore.ApplyEditPermissions(val4, currentUserRole, val3, routingWeb.RouterOwners);
								}
							};
						}
						CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, val);
					}
					else
					{
						finalUrl = GenerateCorrectUrlBasedOnDocumentId(routeItem, docIdFromListItem);
						RedirectToMessagePage("NotYetApproved", finalUrl, displayName, serverRelativeUrl, isDocSet: false, flag2 ? val2 : null);
					}
					if (routeSucceeded)
					{
						if (routedExternally)
						{
							if ((int)externalRouteResult.ExternalRouterResult == 1)
							{
								if (routeDestination.IndexOf("&Source=", StringComparison.OrdinalIgnoreCase) < 0)
								{
									routeDestination = routeDestination + "&Source=" + SPHttpUtility.UrlKeyValueEncode(serverRelativeUrl);
								}
								RedirectToMessagePage(routeDestination, flag2 ? val2 : null);
							}
							else
							{
								finalUrl = routeDestination;
							}
						}
						else
						{
							try
							{
								if (string.IsNullOrEmpty(routeDestination))
								{
									SPUtility.TransferToSuccessPage("OperationSuccess", serverRelativeUrl, (string)null, (string)null);
								}
								else
								{
									SPListItem listItem = routingWeb.ContextWeb.GetListItem(SPResourcePath.FromDecodedUrl(routeDestination));
									finalUrl = GenerateCorrectUrlBasedOnDocumentId(listItem, docIdFromListItem);
								}
							}
							catch (ArgumentException)
							{
								finalUrl = routeDestination;
							}
						}
						RedirectToMessagePage("Success", finalUrl, displayName, serverRelativeUrl, isDocSet: false, flag2 ? val2 : null);
					}
					else if (targetNotFound)
					{
						RedirectToMessagePage("TargetNotFound", specifiedTargetUrl, displayName, serverRelativeUrl, isDocSet: false, flag2 ? val2 : null);
					}
					else
					{
						finalUrl = GenerateCorrectUrlBasedOnDocumentId(routeItem, docIdFromListItem);
						RedirectToMessagePage("NoRulesMatched", finalUrl, displayName, serverRelativeUrl, isDocSet: false, flag2 ? val2 : null);
					}
					return routeSucceeded;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			return true;
		}
		ULS.SendTraceTag(1902537324u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: Did not route item because save failed");
		return false;
	}

	private static string GenerateCorrectUrlBasedOnDocumentId(SPListItem item, string docId)
	{
		if (string.IsNullOrEmpty(docId))
		{
			docId = DocumentId.GetDocIdFromListItem(item);
		}
		if (DocumentId.IsFeatureEnabled(item.Web.Site) && !string.IsNullOrEmpty(DocumentId.GetDocIdFromListItem(item)))
		{
			return DocumentId.GetUrlWithHint(item, docId);
		}
		SPResourcePath val = item.Web.Site.MakeFullUrl(SPUrlUtility.CombineUrl(item.Web.ServerRelativePath, item.Path));
		return val.DecodedUrl;
	}

	internal static string GetRedirectToMessagePage(SPWeb web, string messageType, string finalUrl, string linkUrl, string fileName, string sourceRedirect, string rootFolderUrl, bool skipV4Check, bool isDocSet)
	{
		string url = SiteAdminUrls.GetUrl((SiteAdminPages)28, web);
		url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("FileName"), SPHttpUtility.UrlKeyValueEncode(fileName));
		url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("MType"), SPHttpUtility.NoEncode(messageType));
		url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("Fnl"), SPHttpUtility.UrlPathEncode(finalUrl, false));
		if (isDocSet)
		{
			url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("IsDocSet"), isDocSet.ToString());
		}
		if (!string.IsNullOrEmpty(rootFolderUrl))
		{
			url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("RootFolder"), SPHttpUtility.UrlPathEncode(rootFolderUrl, false));
		}
		if (!string.IsNullOrEmpty(linkUrl))
		{
			url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("Lnk"), SPHttpUtility.UrlPathEncode(linkUrl, false));
		}
		if (!string.IsNullOrEmpty(sourceRedirect))
		{
			url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("Source"), SPHttpUtility.NoEncode(sourceRedirect));
		}
		if (!skipV4Check && SPContext.Current.Web.UIVersion == 4)
		{
			url = ConsoleUtilities.AddQueryStringParameterToUrl(url, SPHttpUtility.NoEncode("IsDlg"), SPHttpUtility.NoEncode("1"));
		}
		return url;
	}

	private static void RedirectToMessagePage(string messageType, string finalUrl, string fileName, string sourceRedirect, bool isDocSet, SPLongOperation lop)
	{
		string redirectToMessagePage = GetRedirectToMessagePage(SPContext.Current.Web, messageType, finalUrl, null, fileName, sourceRedirect, string.Empty, skipV4Check: false, isDocSet);
		RedirectToMessagePage(redirectToMessagePage, lop);
	}

	private static void RedirectToMessagePage(string routerMessageUrl, SPLongOperation lop)
	{
		if (lop == null)
		{
			SPUtility.Redirect(routerMessageUrl, (SPRedirectFlags)0, HttpContext.Current);
		}
		lop.End(routerMessageUrl, (SPRedirectFlags)0, HttpContext.Current, (string)null);
	}
}
