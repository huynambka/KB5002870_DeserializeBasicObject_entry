using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteUnifiedNavigationFeatureReceiver : MySiteUpgraderBase
{
	private const string MySite_RecentQuickLaunchUpgraded = "mysite_recentquicklaunchupgraded";

	private const string IsUpgradedValue = "1";

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		base.Log.InfoTag(2455008u, "Begin Activating My Site Unified Navigation Feature");
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
		}
		DoMySite_DeactivateO14Navigation(val);
		base.Log.InfoTag(2455009u, "Reopening web to insure it has not been changed by another process.");
		SPWeb val2 = val.Site.OpenWeb();
		try
		{
			base.Log.InfoTag(2455010u, "Updating fresh web for My Site Unified Navigation Feature.");
			val2.CustomMasterUrl = UrlUtility.EnsureNoTrailingSlash(val.ServerRelativeUrl) + "/_catalogs/masterpage/mysite15.master";
			val2.MasterUrl = UrlUtility.EnsureNoTrailingSlash(val.ServerRelativeUrl) + "/_catalogs/masterpage/mysite15.master";
			base.Log.InfoTag(2455011u, "Updating Quick Launch for My Site Unified Navigation Feature.");
			DoMySite_RecentQuickLaunchUpgrade(val2, doUpdate: false);
			val2.HideSiteContentsLink = true;
			val2.Update();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		base.Log.InfoTag(2455040u, "End Activating My Site Unified Navigation Feature");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		base.Log.InfoTag(2455041u, "Begin Deactivating My Site Unified Navigation Feature");
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
		}
		base.Log.InfoTag(2455042u, "Reopening web to insure it has not been changed by another process.");
		SPWeb val2 = val.Site.OpenWeb();
		try
		{
			base.Log.InfoTag(2455043u, "Updating fresh web for My Site Unified Navigation Feature.");
			val2.CustomMasterUrl = UrlUtility.EnsureNoTrailingSlash(val.ServerRelativeUrl) + "/_catalogs/masterpage/seattle.master";
			val2.MasterUrl = UrlUtility.EnsureNoTrailingSlash(val.ServerRelativeUrl) + "/_catalogs/masterpage/seattle.master";
			val2.Update();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		base.Log.InfoTag(2455044u, "End Deactivating My Site Unified Navigation Feature");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
		}
		base.Log.InfoTag(2455045u, "Begin Do" + upgradeActionName + "() [SPWeb Url=" + val.Url + "]");
		switch (upgradeActionName)
		{
		case "MySite_RecentQuickLaunchUpgrade":
			DoMySite_RecentQuickLaunchUpgrade(val, doUpdate: true);
			break;
		case "DeactivateO14Navigation":
			DoMySite_DeactivateO14Navigation(val);
			break;
		}
		base.Log.InfoTag(2455046u, "End Do" + upgradeActionName + "() [SPWeb Url=" + val.Url + "]");
	}

	private static string GetNavigationLinkLoggingName(SPNavigationNode link)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", new object[3] { link.Id, link.Title, link.Url });
	}

	private void DoMySite_RecentQuickLaunchUpgrade(SPWeb rootWeb, bool doUpdate)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		if (rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455047u, "Begin DoMySite_RecentQuickLaunchUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			if (string.Equals(((StringDictionary)(object)rootWeb.Properties)["mysite_recentquicklaunchupgraded"], "1", StringComparison.OrdinalIgnoreCase))
			{
				base.Log.InfoTag(2455048u, "DoMySite_RecentQuickLaunchUpgraded is \"1\". This upgrade action has already been run and does not need to be run again.");
				base.Log.InfoTag(2455049u, "End DoMySite_RecentQuickLaunchUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				return;
			}
			SPNavigation navigation = rootWeb.Navigation;
			SPNavigationNodeCollection quickLaunch = navigation.QuickLaunch;
			SPNavigationNode val = MySiteUpgraderBase.TryGetQuickLaunchNodeById(navigation, 1033);
			if (val != null)
			{
				base.Log.InfoTag(2455050u, "Recent node exists");
			}
			else
			{
				base.Log.InfoTag(2455051u, "Recent node does not exist");
			}
			List<SPNavigationNode> list = new List<SPNavigationNode>();
			base.Log.InfoTag(2455052u, "Gathering links");
			foreach (SPNavigationNode item2 in (SPBaseCollection)quickLaunch)
			{
				SPNavigationNode val2 = item2;
				if (val2.Id == 1033)
				{
					continue;
				}
				foreach (SPNavigationNode item3 in (SPBaseCollection)val2.Children)
				{
					SPNavigationNode item = item3;
					list.Add(item);
				}
			}
			foreach (SPNavigationNode item4 in list.OrderByDescending((SPNavigationNode link) => link.Id))
			{
				string navigationLinkLoggingName = GetNavigationLinkLoggingName(item4);
				base.Log.InfoTag(2455053u, "Processing Link {0} with ParentId {1}", new object[2] { navigationLinkLoggingName, item4.ParentId });
				bool flag = item4.ParentId < 2000;
				bool flag2 = false;
				if (item4.Url.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
					flag2 = compareInfo.IsPrefix(item4.Url, rootWeb.Site.ServerRelativeUrl, CompareOptions.IgnoreCase);
				}
				base.Log.InfoTag(2455054u, "IsSystemGroup = {0}; IsSystemLink = {1}", new object[2] { flag, flag2 });
				if (flag2)
				{
					base.Log.InfoTag(2455055u, "Deleting system link");
					item4.Parent.Children.Delete(item4);
				}
				else if (flag)
				{
					base.Log.InfoTag(2455056u, "User link found in system group. Re-parenting to quick launch");
					item4.MoveToFirst(quickLaunch);
				}
			}
			base.Log.InfoTag(2455057u, "Post-Processing headings");
			SPNavigationNode nodeById = navigation.GetNodeById(1025);
			quickLaunch = nodeById.Children;
			List<SPNavigationNode> list2 = new List<SPNavigationNode>();
			foreach (SPNavigationNode item5 in (SPBaseCollection)quickLaunch)
			{
				SPNavigationNode val3 = item5;
				string navigationLinkLoggingName2 = GetNavigationLinkLoggingName(val3);
				base.Log.InfoTag(2455058u, "Processing heading {0}", new object[1] { navigationLinkLoggingName2 });
				if (val3.Id < 2000 && val3.Id != 1033)
				{
					if (((SPBaseCollection)val3.Children).Count == 0)
					{
						base.Log.InfoTag(2455059u, "Marking empty system heading for deletion");
						list2.Add(val3);
					}
					else
					{
						base.Log.WarningTag(2455060u, "System heading is not empty: {0}", new object[1] { navigationLinkLoggingName2 });
					}
				}
			}
			base.Log.InfoTag(2455061u, "Deleting empty system headings");
			foreach (SPNavigationNode item6 in list2)
			{
				string navigationLinkLoggingName3 = GetNavigationLinkLoggingName(item6);
				base.Log.InfoTag(2455062u, "Deleting {0}", new object[1] { navigationLinkLoggingName3 });
				item6.Delete();
			}
		}
		base.Log.InfoTag(2455063u, "Marking DoMySite_RecentQuickLaunchUpgrade as complete [SPWeb Url=" + rootWeb.Url + "]");
		((StringDictionary)(object)rootWeb.Properties)["mysite_recentquicklaunchupgraded"] = "1";
		if (doUpdate)
		{
			rootWeb.Update();
			base.Log.InfoTag(2455064u, "DoMySite_RecentQuickLaunchUpgrade : Web.Update() [SPWeb Url=" + rootWeb.Url + "]");
		}
		base.Log.InfoTag(2455065u, "End DoMySite_RecentQuickLaunchUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
	}

	private void DoMySite_DeactivateO14Navigation(SPWeb web)
	{
		if (web == null || web.Features[MySiteConstants.PeopleMySiteNavigationGuid] == null)
		{
			return;
		}
		base.Log.InfoTag(2455066u, "Begin DoMySite_DeactivateO14Navigation [SPSite Url=" + web.Site.Url + "] [WebTemplateId=" + web.WebTemplateId + "]");
		try
		{
			UpgradeUtility.DeactivateFeature(base.Log, web.Features, MySiteConstants.PeopleMySiteNavigationGuid);
			base.Log.InfoTag(2455067u, "Deactivated My Site Global Navigation Feature (id=" + MySiteConstants.PeopleMySiteNavigationGuid.ToString() + ") on [SPSite Url=" + web.Site.Url + "] [WebTemplateId=" + web.WebTemplateId + "]");
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("DoMySite_DeactivateO14Navigation: Unexpected error: ");
			stringBuilder.AppendLine("Exception Message: ");
			stringBuilder.Append(ex.Message);
			stringBuilder.AppendLine("Inner Exception: ");
			stringBuilder.Append(ex.InnerException);
			base.Log.ErrorTag(2455068u, stringBuilder.ToString());
		}
		finally
		{
			base.Log.InfoTag(2455069u, "End DoMySite_DeactivateO14Navigation [SPSite Url=" + web.Site.Url + "] [WebTemplateId=" + web.WebTemplateId + "]");
		}
	}
}
