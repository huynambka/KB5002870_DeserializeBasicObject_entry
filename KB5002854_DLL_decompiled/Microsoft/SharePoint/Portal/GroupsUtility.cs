using System;
using System.Globalization;
using System.Net;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Directory.SharePointInterface.Csom;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal sealed class GroupsUtility
{
	private const string ClientRequestIdHeader = "client-request-id";

	private const string RedirectQueryString = "xgeoredirect";

	private static readonly Guid stopExcessiveXGeoRedirectsKillSwitch = new Guid("0D4F4736-088A-4E88-B21C-EAC9EF98709D");

	private static readonly Guid preserveReferrerThroughRedirectKillSwitch = new Guid("AE24ECB4-0B5A-4359-B831-40E07D663C23");

	private static readonly Guid redirectToGroupsV2KillSwitch = Guid.Parse("56628D75-B59D-4EC6-8EC2-F1E7BB5A5B76");

	private static readonly Guid useContextLayoutsKillSwitch = new Guid("8E1D4B25-C19A-42DB-ACAC-D898E3BFFE16");

	private GroupsUtility()
	{
	}

	internal static bool IsGroupsNextV2FlightEnabled()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsNextInSPOApp))
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext);
		}
		return false;
	}

	internal static string GetAbsoluteGroupStatusDocumentsUrl(string groupId)
	{
		string strUrl = UrlUtility.EnsureTrailingSlash(SPContext.Current.Web.ServerRelativeUrl) + SPUtility.ContextLayoutsFolder + "/GroupStatus.aspx";
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "Id", groupId);
		return UrlUtility.SafeAppendQueryStringParameter(strUrl, "Target", "DOCUMENTS");
	}

	internal static string GetAbsoluteLinkedSiteUrl(Guid siteId, Guid webId)
	{
		string strUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "GroupStatus.aspx");
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "SiteId", siteId.ToString());
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "WebId", webId.ToString());
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "Target", "SITEURL");
		return SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, strUrl);
	}

	internal static string GetGroupDocumentsFullUrl()
	{
		SPWeb web = SPContext.Current.Web;
		if (ShouldUseGroupsNext())
		{
			if (IsGroupsNextV2FlightEnabled())
			{
				return GetGroupAppUrlV2(web);
			}
			return GetGroupAppUrl(web, GroupConstants.GroupAppRoute.Files);
		}
		string text = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "GroupsDocuments.aspx");
		if (SPAlternateUrl.ContextUri.Query != null && !string.IsNullOrEmpty(SPAlternateUrl.ContextUri.Query))
		{
			text = SPUrlUtility.CombineUrl(text, SPAlternateUrl.ContextUri.Query);
		}
		return SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text);
	}

	internal static SPList GetGroupDocumentList(SPWeb web)
	{
		return web.DefaultDocumentLibrary();
	}

	internal static string GetUserSettingsUrl(string query)
	{
		string strUrl = string.Empty;
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile(bCreateIfNotExist: true);
		if (userProfile != null && userProfile.PersonalUrl != null && !string.IsNullOrEmpty(userProfile.PersonalUrl.AbsolutePath))
		{
			strUrl = UrlUtility.EnsureTrailingSlash(userProfile.PersonalUrl.ToString());
		}
		else
		{
			ULS.SendTraceTag(7610402u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "User profile call failed while building user settings url. Falling back to non-my-site url.");
		}
		strUrl = SPUrlUtility.CombineUrl(UrlUtility.EnsureTrailingSlash(strUrl), UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder));
		strUrl = SPUrlUtility.CombineUrl(UrlUtility.EnsureTrailingSlash(strUrl), "userDisp.aspx");
		return strUrl + query;
	}

	internal static string GetGroupAppUrl(SPWeb groupWeb, GroupConstants.GroupAppRoute route)
	{
		string strUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "Group.aspx");
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "GroupId", groupWeb.Site.GroupId.ToString());
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "AppId", route.ToString());
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "RootFolder");
		if (!string.IsNullOrEmpty(value))
		{
			strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "id", value);
		}
		return SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, strUrl);
	}

	internal static string GetGroupAppUrlV2(SPWeb groupWeb)
	{
		SPList groupDocumentList = GetGroupDocumentList(groupWeb);
		return SPUrlUtility.CombineUrl(groupWeb.Url, groupDocumentList.RootFolder.Url);
	}

	internal static XsltListViewWebPart CreateXsltListViewWebPart(SPList groupDocumentList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPView defaultView = groupDocumentList.DefaultView;
		XsltListViewWebPart val = (XsltListViewWebPart)SPWebPartManager.CreateWebPartFromList(groupDocumentList);
		val.ViewFlag = "1";
		((DataFormWebPart)val).XmlDefinition = defaultView.HtmlSchemaXml;
		((BaseXsltListWebPart)val).ViewGuid = defaultView.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		((DataFormWebPart)val).ListDisplayName = groupDocumentList.Title;
		((DataFormWebPart)val).ListUrl = SPUrlUtility.CombineUrl(groupDocumentList.ParentWeb.ServerRelativeUrl, groupDocumentList.RootFolder.Url);
		((Part)(object)val).ChromeType = PartChromeType.None;
		val.DisableColumnFiltering = false;
		val.InplaceSearchEnabled = false;
		val.DisableViewSelectorMenu = true;
		return val;
	}

	internal static bool IsGroupSite(SPContext currentContext)
	{
		if (currentContext != null && currentContext.Web != null)
		{
			if (!(currentContext.Web.WebTemplate == "GROUP"))
			{
				if (currentContext.Site != null)
				{
					return currentContext.Site.GroupId != Guid.Empty;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool IsCustomList(string url)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		if (url.EndsWith("FldNew.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("FldNewEx.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("ListEdit.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("FldEditEx.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("FormEdt.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("SimpleListSettings.aspx", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (SPContext.Current != null && SPContext.Current.List != null)
		{
			return (int)SPContext.Current.List.BaseTemplate == 100;
		}
		return false;
	}

	internal static bool IsDocumentLibrary(string url)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (SPContext.Current != null && SPContext.Current.List != null)
		{
			return (int)SPContext.Current.List.BaseTemplate == 101;
		}
		return false;
	}

	internal static bool ShouldRedirectToGroupDocuments(string url)
	{
		if (url == null || IsGroupsNextV2FlightEnabled())
		{
			return false;
		}
		if (url.EndsWith("GroupRecycleBin.aspx", StringComparison.OrdinalIgnoreCase) || (IsGroupsNextV2FlightEnabled() && url.EndsWith("RecycleBin.aspx", StringComparison.OrdinalIgnoreCase)) || url.EndsWith("GroupsDocuments.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("Group.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("upload.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("aclinv.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("EditForm.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("DispForm.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("userEdit.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("checkin.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("listform.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("CreateNewDocument.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("copy.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("copyresults.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("People.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("Versions.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("osssearchresults.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("SharedWithUs.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("pendingreq.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("SubNew.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("GroupOwnerRecycleBin.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("MySubs.aspx", StringComparison.OrdinalIgnoreCase) || url.EndsWith("ShortcutLink.aspx", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (IsCustomList(url))
		{
			return false;
		}
		if (IsGroupsNextV2FlightEnabled() && IsDocumentLibrary(url))
		{
			return false;
		}
		return true;
	}

	internal static bool ShouldRedirectListSettingsPage(string url)
	{
		return url?.EndsWith("ListEdit.aspx", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	internal static bool ShouldUseGroupsNext()
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupAppRouter) && !IsGroupsNextV2FlightEnabled())
		{
			return false;
		}
		return true;
	}

	internal static Group TryGetGroup(Guid groupId, bool createIfNecessary)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DirectorySessionOptions val = (DirectorySessionOptions)0;
			GroupRequestSchema val2 = new GroupRequestSchema();
			if (createIfNecessary && IsMultiGeo())
			{
				val = (DirectorySessionOptions)262144;
				((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.TenantInstanceId);
			}
			DirectorySession val3 = new DirectorySession(val);
			((RequestSchema)val2).Resources.Add(Group.BuiltInSchema.Resources.SiteUrl);
			((RequestSchema)val2).Resources.Add(Group.BuiltInSchema.Resources.DocumentsUrl);
			((RequestSchema)val2).Resources.Add(Group.BuiltInSchema.Resources.NotebookUrl);
			((RequestSchema)val2).Resources.Add(Group.BuiltInSchema.Resources.PictureUrl);
			((RequestSchema)val2).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).Alias);
			((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.CreationOptions);
			((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.Description);
			((RequestSchema)val2).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).DisplayName);
			((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.IsPublic);
			((RequestSchema)val2).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).Mail);
			return val3.GetGroup(groupId, val2);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(37364503u), ULSCat.msoulscat_SPS_Group, ex, "Failed to get group from federated directory");
		}
		return null;
	}

	internal static bool IsCurrentUserGroupOwner(SPWeb currentWeb, Guid groupId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (currentWeb == null || currentWeb.CurrentUser == null)
		{
			return false;
		}
		string loginName = ((SPPrincipal)currentWeb.CurrentUser).LoginName;
		GroupMembershipStatus membershipStatus = SPHelper.GetMembershipStatus(loginName, groupId);
		if ((int)membershipStatus == 2)
		{
			return true;
		}
		return false;
	}

	internal static void EnsureGroupHasCorrectFeaturesAndPermissions(SPWeb web)
	{
		if (web == null || web.Site == null)
		{
			ULS.SendTraceTag(7700613u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupsUtility.EnsureGroupHasCorrectFeaturesAndPermissions: Web or Site is null.");
			return;
		}
		SPFeatureCollection features = web.Features;
		if (features != null)
		{
			Guid guid = new Guid("87294C72-F260-42f3-A41B-981A2FFCE37A");
			if (features[guid] != null)
			{
				RemoveFeatureFromSite(web, guid);
			}
			Guid mUIWebFeatureId = MySiteConstants.MUIWebFeatureId;
			if (features[mUIWebFeatureId] == null)
			{
				AddFeatureToSite(web, mUIWebFeatureId, isSiteScoped: false);
			}
		}
		features = web.Site.Features;
		if (features != null)
		{
			Guid guid2 = new Guid("9FEC40EA-A949-407d-BE09-6CBA26470A0C");
			if (web.Site.Features[guid2] == null)
			{
				AddFeatureToSite(web, guid2, isSiteScoped: true);
			}
		}
	}

	internal static void RemoveFeatureFromSite(SPWeb web, Guid featureToRemove)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		if (web == null)
		{
			ULS.SendTraceTag(7700614u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupsUtility.RemoveFeatureFromGroup: Web is null.");
			return;
		}
		SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite site = web.Site;
			SPWeb obj = web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewToken)
				{
					try
					{
						if (elevatedWeb != null)
						{
							SPFeatureCollection features = elevatedWeb.Features;
							features.Remove(featureToRemove, true);
							ULS.SendTraceTag(7700616u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupsUtility.RemoveFeatureFromGroup: Successfully removed feature: {0} from the group site: {1}.", featureToRemove.ToString(), web.Url);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7700617u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Unexpected, "GroupsUtility.RemoveFeatureFromGroup: Exception was encountered while removing group feature" + ex.ToString());
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static void AddFeatureToSite(SPWeb web, Guid featureToAdd, bool isSiteScoped)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		if (web == null)
		{
			ULS.SendTraceTag(7700618u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupsUtility.AddFeatureToGroup: Web is null.");
			return;
		}
		SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite site = web.Site;
			SPWeb obj = web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewToken)
				{
					try
					{
						if (elevatedWeb != null && !isSiteScoped)
						{
							SPFeatureCollection features = elevatedWeb.Features;
							features.Add(featureToAdd, true);
						}
						else
						{
							if (elevatedSite == null || !isSiteScoped)
							{
								ULS.SendTraceTag(9046036u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupsUtility.AddFeatureToGroup: Failed to add feature {0} to the group site {1}.", featureToAdd.ToString(), web.Url);
								return;
							}
							SPFeatureCollection features2 = elevatedSite.Features;
							features2.Add(featureToAdd, true);
						}
						ULS.SendTraceTag(7700620u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupsUtility.AddFeatureToGroup: Successfully added feature {0} to the group site {1}.", featureToAdd.ToString(), web.Url);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7700621u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Unexpected, "GroupsUtility.AddFeatureToGroup: Exception was encountered while adding group feature" + ex.ToString());
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static void RedirectToGroupsV2(string cookieName)
	{
		if (SPContext.Current == null)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RedirectToGroupsV2", TaggingUtilities.ReserveTag(20325388u), TaggingUtilities.ReserveTag(20325389u), TaggingUtilities.ReserveTag(20325390u), (SPLogType)0);
		if (IsGroupsNextV2FlightEnabled())
		{
			HttpContext current = HttpContext.Current;
			HttpCookie httpCookie = current.Request.Cookies[cookieName];
			if (httpCookie == null || httpCookie.Value != "0")
			{
				string groupAppUrlV = GetGroupAppUrlV2(SPContext.Current.Web);
				sPReliabilityMonitor.Success();
				SPUtility.Redirect(groupAppUrlV, (SPRedirectFlags)64, HttpContext.Current);
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20325391u), "GoBackToClassic - " + cookieName);
			}
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20325392u), "Flights are off");
		}
	}

	public static bool IsMultiGeo()
	{
		return false;
	}

	internal static HttpWebRequest CreateProxyRequest(HttpRequest incomingRequest, string url)
	{
		ULS.SendTraceTag(24156067u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Creating proxy request to {0}", url);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Accept = "application/json";
		httpWebRequest.AllowAutoRedirect = true;
		httpWebRequest.ContentType = incomingRequest.ContentType;
		httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
		httpWebRequest.Method = incomingRequest.HttpMethod;
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Timeout = 180000;
		httpWebRequest.UserAgent = incomingRequest.UserAgent;
		httpWebRequest.ContentLength = 0L;
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
		return httpWebRequest;
	}

	public static void RedirectToCorrectTenantInstance(HttpContext context, string layoutsPage, string queryString, Guid? groupTenantInstanceId)
	{
	}

	public static GroupConstants.GroupSiteRelationship GetGroupSiteRelationship(SPSite site)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("IsAttachedToValidGroup", TaggingUtilities.ReserveTag(36217438u), TaggingUtilities.ReserveTag(36217439u), TaggingUtilities.ReserveTag(36217440u), (SPLogType)1);
		SPServiceContext context = SPServiceContext.GetContext(site);
		SPServiceContextScope val = new SPServiceContextScope(context);
		try
		{
			Guid groupId = site.GroupId;
			if (groupId != Guid.Empty)
			{
				DirectorySessionOptions val2 = (DirectorySessionOptions)256;
				DirectorySession val3 = new DirectorySession(ClientType.SharepointProviderGroupResourceManagement, val2, (string)null);
				GroupRequestSchema val4 = new GroupRequestSchema();
				((RequestSchema)val4).Resources.Add("SiteUrl");
				try
				{
					Group val5 = val3.GetGroup(groupId);
					if (string.Compare(val5.SiteUrl, site.Url, StringComparison.OrdinalIgnoreCase) != 0)
					{
						string text = "IsAttachedToValidGroup : site " + site.Url + " is attached to a group that is attached to another site.  That site is " + val5.SiteUrl + " and the GroupId is " + site.GroupId.ToString() + " .";
						ULS.SendTraceTag(36217441u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text);
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217442u), text);
						return GroupConstants.GroupSiteRelationship.Duplicate;
					}
					string output = "IsAttachedToValidGroup : site was not a ghost " + site.Url + " and the GroupId is " + site.GroupId.ToString() + " .";
					ULS.SendTraceTag(36217443u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
					sPReliabilityMonitor.Success();
					return GroupConstants.GroupSiteRelationship.Healthy;
				}
				catch (DirectoryObjectNotFoundException)
				{
					string text2 = "IsAttachedToValidGroup : site " + site.Url + " is attached to a group that does not exist, the GroupId is " + site.GroupId.ToString() + " .";
					ULS.SendTraceTag(36217472u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text2);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217473u), text2);
					return GroupConstants.GroupSiteRelationship.GroupDoesNotExist;
				}
			}
			string text3 = "IsAttachedToValidGroup : site " + site.Url + " is not attached to a group at all.";
			ULS.SendTraceTag(36217474u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text3);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217475u), text3);
			return GroupConstants.GroupSiteRelationship.NotGroupAttached;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static GroupSiteUsageInfo IsSiteInUse(SPSite site)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Invalid comparison between Unknown and I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		GroupSiteUsageInfo groupSiteUsageInfo = new GroupSiteUsageInfo();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("IsSiteInUse", TaggingUtilities.ReserveTag(36217476u), TaggingUtilities.ReserveTag(36217477u), TaggingUtilities.ReserveTag(36217478u), (SPLogType)1);
		SPWeb rootWeb = site.RootWeb;
		try
		{
			if (rootWeb.WebTemplateId != 64)
			{
				throw new ArgumentException("Only Group sites are supported by this method at the moment.");
			}
			bool flag = false;
			foreach (SPList item in (SPBaseCollection)rootWeb.Lists)
			{
				SPList val = item;
				if ((int)val.BaseTemplate == 175)
				{
					flag = true;
				}
				if (!groupSiteUsageInfo.hasUserCreatedLists && val.Created.Subtract(rootWeb.Created).TotalSeconds > 300.0 && (int)val.BaseTemplate != 175 && (int)val.BaseTemplate != 10102 && val.Title != SPUtility.GetLocalizedString("$Resources:osrvcore,ContentTypeSyncErrorLog", "core", checked((uint)rootWeb.UICulture.LCID)))
				{
					ULS.SendTraceTag(36762647u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "IsSiteInUse: List " + val.Title + " was created more than 5 minutes after the web.");
					groupSiteUsageInfo.hasUserCreatedLists = true;
				}
				if ((int)val.BaseTemplate == 101)
				{
					if (((SPBaseCollection)val.Items).Count > 0)
					{
						ULS.SendTraceTag(36762648u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "IsSiteInUse: List " + val.Title + " has user-created docs.");
						groupSiteUsageInfo.hasUserCreatedDocs = true;
					}
				}
				else if ((int)val.BaseTemplate == 119)
				{
					if (((SPBaseCollection)val.Items).Count > 1)
					{
						ULS.SendTraceTag(36762649u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "IsSiteInUse: There is more than 1 item in the web page library.");
						groupSiteUsageInfo.hasUserCreatedPages = true;
					}
					if (((SPBaseCollection)val.Items).Count != 0 && ((DateTime)((SPItem)val.Items[0])["Modified"]).Subtract((DateTime)((SPItem)val.Items[0])["Created"]).TotalSeconds > 10.0)
					{
						groupSiteUsageInfo.hasHomepageUserModifications = true;
					}
				}
			}
			if ((flag && ((SPBaseCollection)rootWeb.Lists).Count != 15) || ((SPBaseCollection)rootWeb.Lists).Count != 14)
			{
				ULS.SendTraceTag(36762650u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "IsSiteInUse: Number of lists is wrong.  There are " + ((SPBaseCollection)rootWeb.Lists).Count + " lists on the web.");
			}
			if (((SPBaseCollection)rootWeb.Lists["User Information List"].Items).Count > 11)
			{
				ULS.SendTraceTag(36762651u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "IsSiteInUse: Too many users on the web.");
				groupSiteUsageInfo.hasUserVisits = true;
			}
			if (groupSiteUsageInfo.hasUserCreatedLists)
			{
				string text = "IsSiteInUse found a site in use that has user created lists " + site.Url + " .";
				ULS.SendTraceTag(36217479u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217480u), text);
				return groupSiteUsageInfo;
			}
			if (groupSiteUsageInfo.hasUserCreatedDocs)
			{
				string text2 = "IsSiteInUse found a site in use that has user created docs " + site.Url + " .";
				ULS.SendTraceTag(36217481u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text2);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217482u), text2);
				return groupSiteUsageInfo;
			}
			if (groupSiteUsageInfo.hasUserCreatedPages)
			{
				string text3 = "IsSiteInUse found a site in use that has user created pages " + site.Url + " .";
				ULS.SendTraceTag(36217483u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text3);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217484u), text3);
				return groupSiteUsageInfo;
			}
			if (groupSiteUsageInfo.hasHomepageUserModifications)
			{
				string text4 = "IsSiteInUse found a site in use that has user modifications to the homepage " + site.Url + " .";
				ULS.SendTraceTag(36217485u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text4);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217486u), text4);
				return groupSiteUsageInfo;
			}
			if (groupSiteUsageInfo.hasUserVisits)
			{
				string text5 = "IsSiteInUse found a site in use that has user visits " + site.Url + " .";
				ULS.SendTraceTag(36217487u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text5);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217488u), text5);
				return groupSiteUsageInfo;
			}
		}
		finally
		{
			((IDisposable)rootWeb)?.Dispose();
		}
		string output = "IsSiteInUse : site has no actual user usage " + site.Url + " .";
		ULS.SendTraceTag(36217489u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
		sPReliabilityMonitor.Success();
		return groupSiteUsageInfo;
	}

	public static SPNavigationNode FindNavNodeByTitle(SPWeb web, string nodeTitle)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPNavigation navigation = web.Navigation;
		if (navigation != null && navigation.QuickLaunch != null)
		{
			foreach (SPNavigationNode item in (SPBaseCollection)navigation.QuickLaunch)
			{
				SPNavigationNode val = item;
				if (val != null && val.Title == nodeTitle)
				{
					return val;
				}
			}
		}
		return null;
	}
}
