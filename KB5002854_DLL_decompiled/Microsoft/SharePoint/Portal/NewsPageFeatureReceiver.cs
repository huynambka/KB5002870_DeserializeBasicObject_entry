using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class NewsPageFeatureReceiver : SPFeatureReceiver
{
	private const string TeamNewsPropertyName = "TeamNews_261D574A-BD2D-4F8B-9590-DB229CC539F0";

	private static readonly Guid ENSURE_NEWS_CLIENT_RENDER_KS = new Guid("E1BC2700-6329-43A7-9446-52ECF7DDFED1");

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (receiverProperties == null || receiverProperties.Feature == null)
		{
			ULS.SendTraceTag(20242563u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver null properties or Feature. Activation skipped");
			string paramName = ((receiverProperties == null) ? "SPFeatureReceiverProperties" : "SPFeatureReceiverProperties.Feature");
			throw new ArgumentNullException(paramName);
		}
		object parent = receiverProperties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(20723030u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver null web object. Activation skipped");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
		}
		ULS.SendTraceTag(20242564u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.FeatureActivated: begin.");
		AddLeftNav(val);
		ULS.SendTraceTag(20242565u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.FeatureActivated: end.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(20723031u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.FeatureUpgrading start");
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrWhiteSpace(upgradeActionName))
			{
				throw new ArgumentException("upgradeActionName");
			}
			SPFeature feature = properties.Feature;
			object parent = feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
			}
			string text;
			if ((text = upgradeActionName) != null && text == "AddLeftNav")
			{
				AddLeftNav(val);
			}
			else
			{
				ULS.SendTraceTag(20723032u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.FeatureUpgrading cannot find upgrade action name.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20723033u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "NewsPageFeatureReceiver.FeatureUpgrading: failed {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(20242566u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "NewsPageFeatureReceiver: Installed NewsPage Feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(20242567u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "NewsPageFeatureReceiver: Uninstalling NewsPage Feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(20242568u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "NewsPageFeatureReceiver: Deactivating NewsPage Feature.");
	}

	private static void AddLeftNav(SPWeb web)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		ULS.SendTraceTag(20723034u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.AddLeftNav start");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddNewsLeftNav", TaggingUtilities.ReserveTag(20723035u), TaggingUtilities.ReserveTag(20723036u), TaggingUtilities.ReserveTag(20723037u), (SPLogType)0);
		try
		{
			SPNavigation navigation = web.Navigation;
			SPList val = ((!SPKillSwitch.IsActivated(ENSURE_NEWS_CLIENT_RENDER_KS, "5/30/2017", "WEX_NewsEnsureClientRenderedSPLibrary")) ? web.Lists.EnsureClientRenderedSitePagesLibrary() : web.Lists.EnsureSitePagesLibrary());
			if (val != null && navigation != null && navigation.QuickLaunch != null)
			{
				SPNavigationNodeCollection quickLaunch = navigation.QuickLaunch;
				if (quickLaunch != null)
				{
					bool flag = false;
					foreach (SPNavigationNode item in (SPBaseCollection)quickLaunch)
					{
						SPNavigationNode val2 = item;
						if (val2.Properties.Contains("TeamNews_261D574A-BD2D-4F8B-9590-DB229CC539F0"))
						{
							flag = true;
							ULS.SendTraceTag(20723038u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "News nav node is already present in the web, not adding it");
							sPReliabilityMonitor.Success();
							break;
						}
					}
					if (!flag)
					{
						ULS.SendTraceTag(20723039u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "News nav node is not yet present in the web, adding it");
						string text = UrlUtility.EnsureTrailingSlash(web.Url) + "_layouts/15/News.aspx";
						string text2 = "$Resources:core,NewsQuickLaunchLink";
						string localizedString = SPUtility.GetLocalizedString(text2, (string)null, checked((uint)web.UICulture.LCID));
						SPNavigationNode val3 = new SPNavigationNode(localizedString, text2, text);
						SPNavigationNode nodeById = navigation.GetNodeById(1031);
						if (nodeById != null)
						{
							quickLaunch.Add(val3, nodeById);
							ULS.SendTraceTag(20723040u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.AddLeftNav: add news item after home.");
						}
						else
						{
							quickLaunch.AddAsLast(val3);
							ULS.SendTraceTag(20723041u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.AddLeftNav: add news item in the last position.");
						}
						val3.Properties.Add("TeamNews_261D574A-BD2D-4F8B-9590-DB229CC539F0", true);
						val3.Update();
						ULS.SendTraceTag(20723042u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "NewsPageFeatureReceiver.AddLeftNav: Finish adding news left nav.");
						sPReliabilityMonitor.Success();
					}
				}
				else
				{
					ULS.SendTraceTag(20723043u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Missing quick launch nodes");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20723072u), "Missing quick launch nodes");
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20723073u), "Missing site library or quick launch.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20723074u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "NewsPageFeatureReceiver.AddNewsLeftNav: Unhandled exception: {0}", ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20723075u), ex);
			throw;
		}
	}
}
