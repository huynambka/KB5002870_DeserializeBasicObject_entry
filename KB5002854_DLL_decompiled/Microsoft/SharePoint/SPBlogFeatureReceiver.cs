using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal sealed class SPBlogFeatureReceiver : SPFeatureReceiver
{
	private const string BlogContentFeatureId = "0D1C50F7-0309-431c-ADFB-B777D5473A65";

	private const string BlogHomePageFeatureId = "E4639BB7-6E95-4E2F-B562-03B832DD4793";

	private const int BlogSiteTemplateId = 9;

	private const string BlogSummaryPropertyName = "BlogSummary";

	private const int ERROR_CHECKOUT_REQUIRED = -2147024738;

	private const int ERROR_DOCUMENTLOCKED = -2130575306;

	private const int ERROR_CHECKED_OUT = -2130245362;

	private static string BlogQuickLaunchTitleResource = "$Resources:core,BlogQuickLaunchTitle;";

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1422019u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureActivated: begin");
		Log.InfoTag(2459353u, "BlogFeatureReceiver.FeatureActivated: begin");
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		ProvisionBlogContentFeaturesIfNecessary(sPWeb);
		AddQuickLaunchBlogEntryPointIfNecessary(sPWeb);
		UpgrdeBlogPostsPageIfNecessary(sPWeb);
		AddNotificationsWebPartIfNecessary(sPWeb);
		SetWelcomPageUrlIfNecessary(sPWeb);
		ULS.SendTraceTag(1422020u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureActivated: end");
		Log.InfoTag(2459354u, "BlogFeatureReceiver.FeatureActivated: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2159308u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureDeactivating: begin");
		Log.InfoTag(2459355u, "BlogFeatureReceiver.FeatureDeactivating: begin");
		if (!(properties.Feature.Parent is SPWeb web))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		RemoveQuickLaunchBlogEntryPointIfNecessary(web);
		ULS.SendTraceTag(2159309u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureDeactivating: end");
		Log.InfoTag(2459356u, "BlogFeatureReceiver.FeatureDeactivating: end");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(2209753u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureUpgrading: begin " + upgradeActionName);
		Log.InfoTag(2459357u, "BlogFeatureReceiver.FeatureUpgrading: begin " + upgradeActionName);
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		if (string.Equals(upgradeActionName, "AddNotificationsWebPart", StringComparison.Ordinal))
		{
			AddNotificationsWebPartIfNecessary(sPWeb);
		}
		if (string.Equals(upgradeActionName, "SetWelcomePage", StringComparison.Ordinal))
		{
			SetWelcomPageUrlIfNecessary(sPWeb);
		}
		if (string.Equals(upgradeActionName, "MakeQueryStringViewsReadOnly", StringComparison.Ordinal))
		{
			MakeQueryStringViewsReadOnly(sPWeb);
		}
		ULS.SendTraceTag(2209754u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.FeatureUpgrading: end " + upgradeActionName);
		Log.InfoTag(2459358u, "BlogFeatureReceiver.FeatureUpgrading: end " + upgradeActionName);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	private static SPFile GetBlogFile(SPWeb web, string folderId, string fileName)
	{
		SPFile result = null;
		SPFolder sPFolder = null;
		sPFolder = ((!string.IsNullOrEmpty(folderId)) ? web.GetFolder(CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, folderId)) : web.RootFolder);
		if (sPFolder != null)
		{
			result = sPFolder.Files.GetFileByUrlNoThrow(fileName);
		}
		else
		{
			ULS.SendTraceTag(2209755u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.GetBlogFile: could not locate file: " + fileName);
		}
		return result;
	}

	private void UpgrdeBlogPostsPageIfNecessary(SPWeb web)
	{
		SPFile blogFile = GetBlogFile(web, "blogpost_Folder", "Post.aspx");
		if (blogFile == null)
		{
			return;
		}
		try
		{
			using SPLimitedWebPartManager sPLimitedWebPartManager = blogFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			if (sPLimitedWebPartManager == null)
			{
				return;
			}
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in sPLimitedWebPartManager.WebParts)
			{
				if (webPart is ListFormWebPart)
				{
					sPLimitedWebPartManager.DeleteWebPart(webPart);
					break;
				}
			}
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2147024738 || ex.ErrorCode == -2130575306 || ex.ErrorCode == -2130245362)
			{
				Log.WarningTag(2742032u, "SPBlogFeatureReceiver.UpgrdeBlogPostsPageIfNecessary: Skipping upgradng the page at: {0} because of exception: {1}.", blogFile.Path, ex);
				return;
			}
			throw;
		}
	}

	private void AddNotificationsWebPartIfNecessary(SPWeb web)
	{
		SPFile blogFile = GetBlogFile(web, null, "default.aspx");
		if (blogFile == null)
		{
			return;
		}
		try
		{
			BlogLinksWebPart blogLinksWebPart = null;
			using SPLimitedWebPartManager sPLimitedWebPartManager = blogFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			if (sPLimitedWebPartManager == null)
			{
				return;
			}
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in sPLimitedWebPartManager.WebParts)
			{
				blogLinksWebPart = webPart as BlogLinksWebPart;
				if (blogLinksWebPart != null)
				{
					break;
				}
			}
			if (blogLinksWebPart == null)
			{
				string text = CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder");
				SPList sPList = TryGetList(web, SPUrlUtility.CombineUrl(web.Url, text));
				BlogLinksWebPart blogLinksWebPart2 = new BlogLinksWebPart();
				if (sPList != null)
				{
					blogLinksWebPart2.ListId = sPList.ID;
				}
				blogLinksWebPart2.ListUrl = text;
				blogLinksWebPart2.ChromeType = PartChromeType.None;
				sPLimitedWebPartManager.AddWebPartInternal(blogLinksWebPart2, "Right", 3, throwIfLocked: false);
			}
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2147024738 || ex.ErrorCode == -2130575306 || ex.ErrorCode == -2130245362)
			{
				Log.WarningTag(2742033u, "SPBlogFeatureReceiver.AddNotificationsWebPartIfNecessary: Skipping upgrading the page at: {0} because of exception: {1}.", blogFile.Path, ex);
				return;
			}
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "75e6afcb-c3c8-46ca-b73a-22d40f900486" })]
	private void SetWelcomPageUrlIfNecessary(SPWeb web)
	{
		if (web != null && 9 == web.WebTemplateId)
		{
			SPFolder rootFolder = web.RootFolder;
			if (rootFolder != null && string.IsNullOrEmpty(rootFolder.WelcomePage))
			{
				rootFolder.WelcomePage = "default.aspx";
				rootFolder.Update();
			}
		}
	}

	private void MakeQueryStringViewsReadOnly(SPWeb web)
	{
		ULS.SendTraceTag(4838981u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: begin for web ({0})", web.Url);
		Log.InfoTag(4838982u, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: begin for web ({0})", web.Url);
		string additionalNodes = SPUrlUtility.CombineUrl(CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder"), CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder"));
		SPList sPList = TryGetList(web, SPUrlUtility.CombineUrl(web.Url, additionalNodes));
		if (sPList == null)
		{
			ULS.SendTraceTag(4838983u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", web.Url);
			Log.InfoTag(4838984u, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", web.Url);
		}
		else
		{
			MakeViewReadOnly(sPList, "7", web);
			MakeViewReadOnly(sPList, "8", web);
			MakeViewReadOnly(sPList, "9", web);
		}
		string additionalNodes2 = SPUrlUtility.CombineUrl(CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder"), CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogcomments_Folder"));
		SPList sPList2 = TryGetList(web, SPUrlUtility.CombineUrl(web.Url, additionalNodes2));
		if (sPList2 == null)
		{
			ULS.SendTraceTag(4838985u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", web.Url);
			Log.InfoTag(4838986u, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: Could not find posts list for blog at ({0})", web.Url);
		}
		else
		{
			MakeViewReadOnly(sPList2, "0", web);
		}
		ULS.SendTraceTag(4838987u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: complete for web ({0})", web.Url);
		Log.InfoTag(4838988u, "BlogFeatureReceiver.MakeQueryStringViewsReadOnly: complete for web ({0})", web.Url);
	}

	private void MakeViewReadOnly(SPList list, string baseViewId, SPWeb web)
	{
		ULS.SendTraceTag(4838989u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeViewReadOnly: attempting to make view with baseid {0} on the {1} list read only", baseViewId, list.Title);
		Log.InfoTag(4838990u, "BlogFeatureReceiver.MakeViewReadOnly: attempting to make view with baseid {0} on the {1} list read only", baseViewId, list.Title);
		try
		{
			SPView viewByBaseViewId = list.Views.GetViewByBaseViewId(baseViewId);
			if (viewByBaseViewId == null)
			{
				ULS.SendTraceTag(4838991u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "BlogFeatureReceiver.MakeViewReadOnly: Could not find view with baseid {0} for {1} list for blog at ({2})", baseViewId, list.Title, web.Url);
				Log.InfoTag(4838992u, "BlogFeatureReceiver.MakeViewReadOnly: Could not find view with baseid {0} for {1} list for blog at ({2})", baseViewId, list.Title, web.Url);
			}
			else if (viewByBaseViewId.ReadOnlyView)
			{
				ULS.SendTraceTag(4838993u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Monitorable, "BlogFeatureReceiver.MakeViewReadOnly: View is already readonly. baseid {0} for {1} list for blog at ({2})", baseViewId, list.Title, web.Url);
				Log.InfoTag(4838994u, "BlogFeatureReceiver.MakeViewReadOnly: View is already readonly. baseid {0} for {1} list for blog at ({2})", baseViewId, list.Title, web.Url);
			}
			else
			{
				viewByBaseViewId.SetReadOnly(value: true);
				viewByBaseViewId.Update();
				ULS.SendTraceTag(4838995u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "BlogFeatureReceiver.MakeViewReadOnly: completed making view with baseid {0} on the {1} list read only", baseViewId, list.Title);
				Log.InfoTag(4838996u, "BlogFeatureReceiver.MakeViewReadOnly: completed making view with baseid {0} on the {1} list read only", baseViewId, list.Title);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4838997u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "BlogFeatureReceiver.MakeViewReadOnly: Error making view readonly: baseid {0} for {1} list for blog at ({2}): {3}", baseViewId, list.Title, web.Url, ex.ToString());
			Log.InfoTag(4838998u, "BlogFeatureReceiver.MakeViewReadOnly: Error making view readonly: baseid {0} for {1} list for blog at ({2}): {3}", baseViewId, list.Title, web.Url, ex.ToString());
		}
	}

	private void AddQuickLaunchBlogEntryPointIfNecessary(SPWeb web)
	{
		if (9 == web.WebTemplateId)
		{
			return;
		}
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		if (quickLaunch == null)
		{
			return;
		}
		bool flag = false;
		foreach (SPNavigationNode item in quickLaunch)
		{
			if (item.Properties.Contains("BlogSummary"))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			SPFile blogFile = GetBlogFile(web, "blogpost_Folder", "Summary.aspx");
			if (blogFile != null)
			{
				SPNavigationNode sPNavigationNode2 = new SPNavigationNode(Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(BlogQuickLaunchTitleResource, "core", web.Language), BlogQuickLaunchTitleResource, SPUrlUtility.CombineUrl(web.ServerRelativeUrl, blogFile.Path.DecodedUrl));
				quickLaunch.AddAsLast(sPNavigationNode2);
				sPNavigationNode2.Properties.Add("BlogSummary", true);
				sPNavigationNode2.Update();
			}
		}
	}

	private void RemoveQuickLaunchBlogEntryPointIfNecessary(SPWeb web)
	{
		if (9 == web.WebTemplateId)
		{
			return;
		}
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		if (quickLaunch == null)
		{
			return;
		}
		foreach (SPNavigationNode item in quickLaunch)
		{
			if (item.Properties != null && item.Properties.Contains("BlogSummary"))
			{
				quickLaunch.Delete(item);
				break;
			}
		}
	}

	private static void ProvisionBlogContentFeaturesIfNecessary(SPWeb web)
	{
		SPList sPList = TryGetList(web, SPUrlUtility.CombineUrl(web.Url, CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder")));
		if (sPList == null)
		{
			ULS.SendTraceTag(1950400u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Posts list is not present. Activating the BlogContent feature.");
			web.Features.Add(new Guid("0D1C50F7-0309-431c-ADFB-B777D5473A65"), force: true);
			ULS.SendTraceTag(1950401u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Activated the BlogContent feature");
			ULS.SendTraceTag(1950402u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivating the BlogContent feature");
			web.Features.Remove(new Guid("0D1C50F7-0309-431c-ADFB-B777D5473A65"));
			ULS.SendTraceTag(1950403u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivated the BlogContent feature");
			if (9 == web.WebTemplateId)
			{
				ULS.SendTraceTag(2475092u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Activating the BlogHomePage feature");
				web.Features.Add(new Guid("E4639BB7-6E95-4E2F-B562-03B832DD4793"), force: true);
				ULS.SendTraceTag(2475093u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Activated the BlogHomePage feature");
				ULS.SendTraceTag(2475094u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivating the BlogHomePage feature");
				web.Features.Remove(new Guid("E4639BB7-6E95-4E2F-B562-03B832DD4793"));
				ULS.SendTraceTag(2475095u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: Deactivated the BlogHomePage feature");
			}
		}
		else
		{
			ULS.SendTraceTag(1950404u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPBlogFeatureReceiver.ProvisionBlogContentFeature: No need to activate the BlogContent feature");
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	private static SPList TryGetList(SPWeb web, string url)
	{
		SPList sPList = null;
		Exception ex = null;
		try
		{
			sPList = web.GetList(url);
		}
		catch (DirectoryNotFoundException ex2)
		{
			ex = ex2;
		}
		catch (FileNotFoundException ex3)
		{
			ex = ex3;
		}
		catch (ArgumentException ex4)
		{
			ex = ex4;
		}
		catch (SPException ex5)
		{
			ex = ex5;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(1950405u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPBlogFeatureReceiver.TryGetList failed: {0}", ex.ToString());
			sPList = null;
		}
		else if (sPList == null)
		{
			ULS.SendTraceTag(2209756u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPBlogFeatureReceiver.TryGetList: did not find a list at location: {0}", url);
		}
		return sPList;
	}
}
