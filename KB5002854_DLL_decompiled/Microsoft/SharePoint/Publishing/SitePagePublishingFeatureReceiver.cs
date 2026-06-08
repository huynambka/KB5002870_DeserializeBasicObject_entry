using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SitePagePublishingFeatureReceiver : SPFeatureReceiver
{
	private const string homepageLocation = "SitePages/Home.aspx";

	internal static readonly SPContentTypeId SitePageContentTypeId = new SPContentTypeId("0x0101009D1CB255DA76424F860D91F20E6C4118");

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePagesPublishingFeatureActivated", TaggingUtilities.ReserveTag(20489813u), TaggingUtilities.ReserveTag(20489814u), TaggingUtilities.ReserveTag(20489815u), (SPLogType)0);
		bool locallyConstructed = false;
		SPSite contextSite = null;
		SPWeb contextWeb = null;
		try
		{
			CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
			CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
			CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
			object parent = receiverProperties.Feature.Parent;
			contextWeb = (SPWeb)((parent is SPWeb) ? parent : null);
			if (contextWeb == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489816u), "Feature parent was not a web");
				throw new InvalidOperationException();
			}
			if (contextWeb.Features[FeatureIds.SitePages] == null)
			{
				contextWeb.Features.Add(FeatureIds.SitePages, true);
			}
			locallyConstructed = RefreshWebIfNecessary(ref contextSite, ref contextWeb, out var sitePagesLibrary);
			if (sitePagesLibrary == null)
			{
				ULS.SendTraceTag(20489817u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Site Pages library unexpectedly unable to be created or retrieved, unable to activate the Site Pages Feature");
				throw new InvalidOperationException();
			}
			SetHomePage(contextWeb);
			EnableMinorVersioningOnSitePagesLibrary(sitePagesLibrary);
			SetSitePagesAsDefaultContentType(sitePagesLibrary);
			if (!SPKillSwitch.IsActivated(new Guid("0165DAE5-EC5C-4E01-A10A-426B4A8E79F4"), "7/5/2017", "CommSiteNoScriptOnNewSites"))
			{
				TurnNoScriptOn(contextWeb);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489818u), ex);
			ULS.SendExceptionTag(23691267u, ULSCat.msoulscat_CMS_Publishing, ex, "SitePagePublishingFeatureReceiver.FeatureActivated failed.");
			throw;
		}
		finally
		{
			DisposeOfSiteAndWebIfLocallyConstructed(contextSite, contextWeb, locallyConstructed);
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrEmpty(upgradeActionName))
			{
				throw new ArgumentNullException("upgradeActionName");
			}
			SPFeature feature = properties.Feature;
			object parent = feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				throw new InvalidOperationException();
			}
			string text;
			if ((text = upgradeActionName) != null && text == "EnsureNoScriptOn")
			{
				if (!SPKillSwitch.IsActivated(new Guid("8DD91011-1D21-44D4-9864-5149C7C39366"), "7/6/2017", "CommSiteNoScriptOnExistingSites"))
				{
					TurnNoScriptOn(val);
				}
			}
			else
			{
				ULS.SendTraceTag(23691268u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SitePagePublishingFeatureReceiver: Unexpected upgrade action name: {0}", upgradeActionName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(23691269u, ULSCat.msoulscat_CMS_Publishing, ex, "SitePagePublishingFeatureReceiver.FeatureUpgrading failed.");
			throw;
		}
	}

	private static bool RefreshWebIfNecessary(ref SPSite contextSite, ref SPWeb contextWeb, out SPList sitePagesLibrary)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		sitePagesLibrary = null;
		bool flag = false;
		for (int i = 0; i < 3; i = checked(i + 1))
		{
			try
			{
				sitePagesLibrary = contextWeb.Lists.EnsureClientRenderedSitePagesLibrary();
			}
			catch (Exception ex)
			{
				if (ex is SPException || ex is COMException)
				{
					Guid iD = contextWeb.Site.ID;
					Guid iD2 = contextWeb.ID;
					SPUrlZone zone = contextWeb.Site.Zone;
					DisposeOfSiteAndWebIfLocallyConstructed(contextWeb.Site, contextWeb, flag);
					contextSite = new SPSite(iD, zone);
					contextWeb = contextSite.OpenWeb(iD2);
					flag = true;
					ULS.SendTraceTag(20489819u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePagePublishingFeatureReceiver: SPException or COMException hit while attempting to retrieve Site Pages library. Invalidating web and retrying");
					continue;
				}
				throw;
			}
			break;
		}
		return flag;
	}

	private static void DisposeOfSiteAndWebIfLocallyConstructed(SPSite site, SPWeb web, bool locallyConstructed)
	{
		if (locallyConstructed)
		{
			if (site != null)
			{
				site.Dispose();
			}
			if (web != null)
			{
				web.Dispose();
			}
		}
	}

	private static void EnableMinorVersioningOnSitePagesLibrary(SPList sitePagesLibrary)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(20489820u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePagePublishingFeatureReceiver: Enabling minor versioning on the Site Pages library");
		bool flag = false;
		if (!sitePagesLibrary.EnableMinorVersions)
		{
			sitePagesLibrary.EnableMinorVersions = true;
			flag = true;
		}
		if ((int)sitePagesLibrary.DraftVersionVisibility != 1)
		{
			sitePagesLibrary.DraftVersionVisibility = (DraftVisibilityType)1;
			flag = true;
		}
		if (flag)
		{
			sitePagesLibrary.Update();
		}
	}

	private static void SetSitePagesAsDefaultContentType(SPList sitePagesLibrary)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(20489821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePagePublishingFeatureReceiver: Setting Site Page as default content type");
		SPFolder rootFolder = sitePagesLibrary.RootFolder;
		if (rootFolder.UniqueContentTypeOrder != null)
		{
			return;
		}
		SPContentTypeId val = sitePagesLibrary.ContentTypes.BestMatch(SitePageContentTypeId);
		IList<SPContentType> contentTypeOrder = rootFolder.ContentTypeOrder;
		for (int i = 0; i < contentTypeOrder.Count; i = checked(i + 1))
		{
			SPContentType val2 = contentTypeOrder[i];
			if (val2.Id == val && i != 0)
			{
				contentTypeOrder.RemoveAt(i);
				contentTypeOrder.Insert(0, val2);
				rootFolder.UniqueContentTypeOrder = contentTypeOrder;
				rootFolder.Update();
				break;
			}
		}
	}

	internal static void SetHomePage(SPWeb web)
	{
		ULS.SendTraceTag(20489822u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePagePublishingFeatureReceiver: Setting the home page of the web");
		SPFolder rootFolder = web.RootFolder;
		if (rootFolder.WelcomePage != "SitePages/Home.aspx")
		{
			rootFolder.WelcomePage = "SitePages/Home.aspx";
			rootFolder.Update();
		}
	}

	private void TurnNoScriptOn(SPWeb web)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			ULS.SendTraceTag(23650522u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SitePagePublishingFeatureReceiver.TurnNoScriptOn: SPWeb is null");
			throw new ArgumentNullException("web");
		}
		if (web.Site == null)
		{
			ULS.SendTraceTag(23650523u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SitePagePublishingFeatureReceiver.TurnNoScriptOn: SPSite is null");
			throw new ArgumentException("web");
		}
		SPSite site = web.Site;
		try
		{
			ULS.SendTraceTag(23650524u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePagePublishingFeatureReceiver.TurnNoScriptOn: Updating Site to have NoACP:" + site.Url);
			site.DenyPermissionsMask = (SPBasePermissions)(0x40000 | site.DenyPermissionsMask);
			ULS.SendTraceTag(23650525u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePagePublishingFeatureReceiver.TurnNoScriptOn: Updated Site to have NoACP:" + site.Url);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(23650526u, ULSCat.msoulscat_CMS_Publishing, ex, "SitePagePublishingFeatureReceiver.TurnNoScriptOn: update failed for " + site.Url);
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(20489823u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Installed Site Page Publishing feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(20489824u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Uninstalling Site Page Publishing feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(20489825u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Deactivating Site Page Publishing feature.");
	}
}
