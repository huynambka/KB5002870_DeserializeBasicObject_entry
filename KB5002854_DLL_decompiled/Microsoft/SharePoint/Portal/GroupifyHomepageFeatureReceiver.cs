using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory.SharePoint.Provider;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.GlobalEnums;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class GroupifyHomepageFeatureReceiver : SPFeatureReceiver
{
	internal const string DefaultWikiPageLibFolder = "SitePages";

	internal const string DesiredPageName = "Home.aspx";

	internal const string HomepageProvisionedPropName = "HomepageProvisioned";

	internal const string HomepageProvisionedPropValue = "1";

	private static readonly Guid KillSwitchCheckComplianceInfo = new Guid("81381630-C90E-4E55-BD3A-07EEB103D520");

	private static readonly Guid KeepOldHomepageKillSwitch = new Guid("EB5F026B-22D5-47EA-82F7-3F8509349F41");

	private static readonly Guid AddOldHomepageToNavKillSwitch = new Guid("2A5BFF77-0306-45E8-BB6C-DA8AD45ACDB2");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(23876054u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupifyHomepageFeatureReceiver.FeatureActivated: begin.");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		string text = SetHomePage(val);
		UnifiedGroupResourceManager.SetHomePageItemProperties(val, text);
		ULS.SendTraceTag(23876055u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupifyHomepageFeatureReceiver.FeatureActivated: end.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}

	internal static string SetHomePage(SPWeb web)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		string text = "";
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupifyHomepageFeatureReceiver", TaggingUtilities.ReserveTag(23876056u), TaggingUtilities.ReserveTag(23876057u), TaggingUtilities.ReserveTag(23876058u), SPComponentId.Groups, SPFeatureId.Groups_Groupify, SPOperationId.Groups_Groupify_ProvisionGroupifyHomepage, (SPLogType)0))
		{
			try
			{
				SPFolder rootFolder = web.RootFolder;
				if (rootFolder != null)
				{
					text = rootFolder.WelcomePage;
					SPList val = web.Lists.EnsureClientRenderedSitePagesLibrary();
					if (val != null)
					{
						SPListItem val2 = null;
						SPQuery val3 = new SPQuery();
						val3.Query = "<Where><Eq>" + "<FieldRef Name='FileLeafRef'/>" + "<Value Type='STRING'>13222545450144a38df6a2514c84dfbd.aspx</Value>" + "</Eq></Where>";
						SPListItemCollection items = val.GetItems(val3);
						foreach (SPListItem item in (SPBaseCollection)items)
						{
							SPListItem val4 = item;
							if (val4.Name == "13222545450144a38df6a2514c84dfbd.aspx")
							{
								val2 = val4;
								break;
							}
						}
						if (val2 != null)
						{
							try
							{
								string decodedUrl = val.RootFolder.GetUniqueFilename(SPResourcePath.FromDecodedUrl("Home.aspx"), SPResourcePath.FromDecodedUrl("("), SPResourcePath.FromDecodedUrl(")")).DecodedUrl;
								StringBuilder stringBuilder = new StringBuilder();
								stringBuilder.Append("SitePages");
								stringBuilder.Append("/");
								stringBuilder.Append(decodedUrl);
								text = stringBuilder.ToString();
								stringBuilder.Insert(0, "/");
								stringBuilder.Insert(0, web.Url);
								val2.CopyTo(stringBuilder.ToString());
								if (!SPKillSwitch.IsActivated(KeepOldHomepageKillSwitch, "10/17/2017", "Keep old homepage (if the user wants)"))
								{
									if (web.AllProperties["SharePointKeepOldHomepage"] == null && rootFolder.WelcomePage != text)
									{
										if (!SPKillSwitch.IsActivated(AddOldHomepageToNavKillSwitch, "2/27/2018", "Add the old homepage to the nav on groupification"))
										{
											string welcomePage = rootFolder.WelcomePage;
											string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GroupifyOldHomepage_NavName", "core", checked((uint)CultureInfo.CurrentUICulture.LCID));
											SPNavigationNode val5 = new SPNavigationNode(localizedString, welcomePage, true);
											bool flag = false;
											foreach (SPNavigationNode item2 in (SPBaseCollection)web.Navigation.QuickLaunch)
											{
												SPNavigationNode val6 = item2;
												if (string.Compare(val6.Url, web.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) == 0)
												{
													val6.Children.AddAsLast(val5);
													flag = true;
													break;
												}
											}
											if (!flag)
											{
												web.Navigation.QuickLaunch.AddAsFirst(val5);
											}
										}
										rootFolder.WelcomePage = text;
										rootFolder.Update();
									}
									web.AllProperties["HomepageProvisioned"] = "1";
									web.Update();
									ULS.SendTraceTag(23876059u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupifyHomepageFeatureReceiver.FeatureActivated: created page.");
									val.Items.DeleteItemById(((SPItem)val2).ID);
									sPReliabilityMonitor.Success();
								}
								else
								{
									if (rootFolder.WelcomePage != text)
									{
										rootFolder.WelcomePage = text;
										rootFolder.Update();
										web.AllProperties["HomepageProvisioned"] = "1";
										web.Update();
										ULS.SendTraceTag(23876059u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupifyHomepageFeatureReceiver.FeatureActivated: created page.");
									}
									val.Items.DeleteItemById(((SPItem)val2).ID);
									sPReliabilityMonitor.Success();
								}
							}
							catch (Exception ex)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23876060u), ex);
								val.Items.DeleteItemById(((SPItem)val2).ID);
							}
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23876061u), "Could not find new page.");
						}
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23876062u), "Could not find Pages Library.");
					}
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23876063u), "Could not find Pages Library.");
				}
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23876064u), ex2);
			}
		}
		return text;
	}
}
