using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal class SPCustomTilesFeatureReceiver : SPFeatureReceiver
{
	private const string customTilesListName = "Custom Tiles";

	private const string customTilesPropertyName = "CustomTilesListHostUrl";

	private const string tileOrderID = "b9a5c9c6-e6a4-424a-afa5-37cc8b7960fe";

	private const string iconUrlID = "9bd7dd6c-fc0c-4e3f-a6cb-2d98594ef0c4";

	private const string urlID = "07f93bbb-f1ba-4776-8184-6f1feaf6132b";

	private const string audiencesID = "e2de7733-505b-485f-a710-0e4777826918";

	private const string tileSwitchID = "d8f8b585-f644-4135-9847-c5b3482e87a2";

	private string customTilesListDescription = SPUtility.GetLocalizedString("$Resources:spscore,CustomTilesList_Feature_Description", "spscore", checked((uint)CultureInfo.CurrentUICulture.LCID));

	private Guid tileOrderGUID = new Guid("b9a5c9c6-e6a4-424a-afa5-37cc8b7960fe");

	private Guid iconUrlGUID = new Guid("9bd7dd6c-fc0c-4e3f-a6cb-2d98594ef0c4");

	private Guid urlGUID = new Guid("07f93bbb-f1ba-4776-8184-6f1feaf6132b");

	private Guid audiencesGUID = new Guid("e2de7733-505b-485f-a710-0e4777826918");

	private Guid tileSwitchGUID = new Guid("d8f8b585-f644-4135-9847-c5b3482e87a2");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CustomTilesList))
		{
			return;
		}
		if (properties == null || properties.Feature == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CommandLineErrorInvalidParameter", new object[0]));
		}
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		SPSite val2 = null;
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebAppException", new object[0]));
		}
		try
		{
			val2 = GetRootSiteFromWebApplication(val);
			if (val2 == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoRootSiteException", new object[0]));
			}
			SPWeb rootWeb = val2.RootWeb;
			if (rootWeb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			SPListCollection lists = rootWeb.Lists;
			SPList val3 = lists.TryGetList("Custom Tiles");
			if (val3 == null)
			{
				Guid guid = lists.Add("Custom Tiles", customTilesListDescription, (SPListTemplateType)100);
				val3 = lists[guid];
				val3.Hidden = true;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Field");
				stringBuilder.Append(" ID=\"{b9a5c9c6-e6a4-424a-afa5-37cc8b7960fe}\"");
				stringBuilder.Append(" DisplayName=\"$Resources:spscore,CustomTilesList_Feature_Tile_Order\"");
				stringBuilder.Append(" Type=\"Integer\"");
				stringBuilder.Append(" Name=\"Tile_x0020_Order\"");
				stringBuilder.Append(" Indexed=\"TRUE\"");
				stringBuilder.Append(" Required=\"TRUE\"");
				stringBuilder.Append(" Hidden=\"FALSE\"");
				stringBuilder.Append(" ReadOnlyField=\"FALSE\"");
				stringBuilder.Append(" ShowInEditForm=\"TRUE\"");
				stringBuilder.Append(" ShowInDisplayForm=\"TRUE\"");
				stringBuilder.Append(" />");
				val3.Fields.AddFieldAsXml(stringBuilder.ToString());
				SPView defaultView = val3.DefaultView;
				defaultView.ViewFields.Add(val3.Fields[tileOrderGUID]);
				defaultView.Update();
				stringBuilder.Clear();
				stringBuilder.Append("<Field");
				stringBuilder.Append(" ID=\"{07f93bbb-f1ba-4776-8184-6f1feaf6132b}\"");
				stringBuilder.Append(" DisplayName=\"$Resources:spscore,CustomTilesList_Feature_Url\"");
				stringBuilder.Append(" Type=\"URL\"");
				stringBuilder.Append(" Name=\"Url\"");
				stringBuilder.Append(" Indexed=\"FALSE\"");
				stringBuilder.Append(" Required=\"TRUE\"");
				stringBuilder.Append(" Hidden=\"FALSE\"");
				stringBuilder.Append(" ReadOnlyField=\"FALSE\"");
				stringBuilder.Append(" ShowInEditForm=\"TRUE\"");
				stringBuilder.Append(" ShowInDisplayForm=\"TRUE\"");
				stringBuilder.Append(" />");
				val3.Fields.AddFieldAsXml(stringBuilder.ToString());
				defaultView.ViewFields.Add(val3.Fields[urlGUID]);
				defaultView.Update();
				stringBuilder.Clear();
				stringBuilder.Append("<Field");
				stringBuilder.Append(" ID=\"{9bd7dd6c-fc0c-4e3f-a6cb-2d98594ef0c4}\"");
				stringBuilder.Append(" DisplayName=\"$Resources:spscore,CustomTilesList_Feature_Icon_Url\"");
				stringBuilder.Append(" Type=\"URL\"");
				stringBuilder.Append(" Name=\"IconUrl\"");
				stringBuilder.Append(" Indexed=\"FALSE\"");
				stringBuilder.Append(" Required=\"TRUE\"");
				stringBuilder.Append(" Hidden=\"FALSE\"");
				stringBuilder.Append(" ReadOnlyField=\"FALSE\"");
				stringBuilder.Append(" ShowInEditForm=\"TRUE\"");
				stringBuilder.Append(" ShowInDisplayForm=\"TRUE\"");
				stringBuilder.Append(" />");
				val3.Fields.AddFieldAsXml(stringBuilder.ToString());
				defaultView.ViewFields.Add(val3.Fields[iconUrlGUID]);
				defaultView.Update();
				stringBuilder.Clear();
				stringBuilder.Append("<Field");
				stringBuilder.Append(" ID=\"{e2de7733-505b-485f-a710-0e4777826918}\"");
				stringBuilder.Append(" DisplayName=\"$Resources:spscore,CustomTilesList_Feature_Audiences\"");
				stringBuilder.Append(" Type=\"TargetTo\"");
				stringBuilder.Append(" Name=\"Audiences\"");
				stringBuilder.Append(" Indexed=\"FALSE\"");
				stringBuilder.Append(" Required=\"FALSE\"");
				stringBuilder.Append(" Hidden=\"FALSE\"");
				stringBuilder.Append(" ReadOnlyField=\"FALSE\"");
				stringBuilder.Append(" ShowInEditForm=\"TRUE\"");
				stringBuilder.Append(" ShowInDisplayForm=\"TRUE\"");
				stringBuilder.Append(" />");
				val3.Fields.AddFieldAsXml(stringBuilder.ToString());
				defaultView.ViewFields.Add(val3.Fields[audiencesGUID]);
				defaultView.Update();
				val3.Fields.AddFieldAsXml(CreateShowTileFieldXml());
				defaultView.ViewFields.Add(val3.Fields[tileSwitchGUID]);
				defaultView.Update();
				val3.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18952544u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "Failed to create custom tiles list.", ex);
			throw;
		}
		try
		{
			string empty = string.Empty;
			if (val2.SiteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(val2.SiteSubscription);
				if (!settings.TryGetProperty("CustomTilesListHostUrl", ref empty))
				{
					SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
					if (local != null)
					{
						SPSiteSubscriptionPropertyCollection properties2 = local.GetProperties(val2.SiteSubscription);
						properties2.Add("CustomTilesListHostUrl", val.GetResponseUri((SPUrlZone)0).AbsoluteUri);
						((SPSiteSubscriptionSettingsObject)properties2).Update();
					}
				}
			}
			else if (!((SPPersistedObject)val).Properties.ContainsKey("CustomTilesListHostUrl"))
			{
				((SPPersistedObject)val).Properties.Add("CustomTilesListHostUrl", val.GetResponseUri((SPUrlZone)0).AbsoluteUri);
				((SPPersistedObject)val).Update();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18952545u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "Failed to add custom tiles property.", ex2);
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (ServerApplication.IsSPO)
		{
			return;
		}
		if (properties == null || properties.Feature == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CommandLineErrorInvalidParameter", new object[0]));
		}
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebAppException", new object[0]));
		}
		SPSite rootSiteFromWebApplication = GetRootSiteFromWebApplication(val);
		if (rootSiteFromWebApplication == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoRootSiteException", new object[0]));
		}
		SPWeb rootWeb = rootSiteFromWebApplication.RootWeb;
		if (rootWeb == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
		}
		string empty = string.Empty;
		if (rootSiteFromWebApplication.SiteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(rootSiteFromWebApplication.SiteSubscription);
			if (settings.TryGetProperty("CustomTilesListHostUrl", ref empty))
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local != null)
				{
					SPSiteSubscriptionPropertyCollection properties2 = local.GetProperties(rootSiteFromWebApplication.SiteSubscription);
					properties2.Remove("CustomTilesListHostUrl");
					((SPSiteSubscriptionSettingsObject)properties2).Update();
				}
			}
		}
		else if (((SPPersistedObject)val).Properties.ContainsKey("CustomTilesListHostUrl"))
		{
			((SPPersistedObject)val).Properties.Remove("CustomTilesListHostUrl");
			((SPPersistedObject)val).Update();
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (!(upgradeActionName == "AddSwitchField"))
		{
			return;
		}
		if (properties == null || properties.Feature == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CommandLineErrorInvalidParameter", new object[0]));
		}
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		SPSite val2 = null;
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebAppException", new object[0]));
		}
		try
		{
			val2 = GetRootSiteFromWebApplication(val);
			if (val2 == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoRootSiteException", new object[0]));
			}
			SPWeb rootWeb = val2.RootWeb;
			if (rootWeb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			SPListCollection lists = rootWeb.Lists;
			SPList val3 = lists.TryGetList("Custom Tiles");
			if (val3 == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotFindList", new object[0]));
			}
			val3.Fields.AddFieldAsXml(CreateShowTileFieldXml());
			SPView defaultView = val3.DefaultView;
			defaultView.ViewFields.Add(val3.Fields[tileSwitchGUID]);
			defaultView.Update();
			val3.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24152265u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "Failed to Add a new tileSwitch field.", ex);
			throw;
		}
	}

	private SPSite GetRootSiteFromWebApplication(SPWebApplication webApplication)
	{
		SPSiteCollection sites = webApplication.Sites;
		if (sites == null || ((SPBaseCollection)sites).Count <= 0)
		{
			return null;
		}
		return sites["/"];
	}

	private string CreateShowTileFieldXml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Field");
		stringBuilder.Append(" ID=\"{d8f8b585-f644-4135-9847-c5b3482e87a2}\"");
		stringBuilder.Append(" DisplayName=\"$Resources:spscore,CustomTilesList_Feature_TileSwitch\"");
		stringBuilder.Append(" Type=\"Boolean\"");
		stringBuilder.Append(" Name=\"ShowTile\"");
		stringBuilder.Append(" Indexed=\"FALSE\"");
		stringBuilder.Append(" Required=\"FALSE\"");
		stringBuilder.Append(" Hidden=\"FALSE\"");
		stringBuilder.Append(" ReadOnlyField=\"FALSE\"");
		stringBuilder.Append(" ShowInEditForm=\"TRUE\"");
		stringBuilder.Append(" ShowInDisplayForm=\"TRUE\"");
		stringBuilder.Append(" />");
		return stringBuilder.ToString();
	}
}
