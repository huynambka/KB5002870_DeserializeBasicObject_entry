using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory.SharePoint.Provider;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class GroupHomepageFeatureReceiver : SPFeatureReceiver
{
	private const string homepageLocation = "SitePages/Home.aspx";

	internal const string HomepageProvisionedPropName = "HomepageProvisioned";

	internal const string HomepageProvisionedPropValue = "1";

	private static readonly Guid KillSwitchCheckComplianceInfo = new Guid("81381630-C90E-4E55-BD3A-07EEB103D520");

	private static readonly Guid KillSwitchPublishHomepageUpgrader = new Guid("777EC0B4-3D7B-4E4D-9A2C-C2FDC7BB3821");

	private static readonly Guid KillSwitchLegacyContentTypes = new Guid("EAECE82F-A768-4E20-9D23-AA1588718315");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(18461410u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupHomepageFeatureReceiver.FeatureActivated: begin.");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		SetHomePage(val);
		UnifiedGroupResourceManager.SetHomePageItemProperties(val, "SitePages/Home.aspx");
		ReghostHomepage(val);
		if (!SPKillSwitch.IsActivated(KillSwitchLegacyContentTypes, "4/02/2018", "Add legacy content types"))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupHomepageFeatureReceiver.EnsureSitePagesLibrary", TaggingUtilities.ReserveTag(36767258u), TaggingUtilities.ReserveTag(36767259u), TaggingUtilities.ReserveTag(36767260u), (SPLogType)0);
			try
			{
				val.Lists.EnsureSitePagesLibrary();
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36767261u), ex);
			}
		}
		ULS.SendTraceTag(18461442u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupHomepageFeatureReceiver.FeatureActivated: end.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupHomepageFeatureUpgrading", TaggingUtilities.ReserveTag(19178066u), TaggingUtilities.ReserveTag(19178067u), TaggingUtilities.ReserveTag(19178068u), (SPLogType)0);
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (string.IsNullOrEmpty(upgradeActionName))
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
		switch (upgradeActionName)
		{
		case "SwitchHomepage":
			SetHomePage(val);
			break;
		case "ReghostHomepage":
			ReghostHomepage(val);
			break;
		case "PublishHomepage":
			PublishHomepage(val);
			break;
		default:
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19178069u), (Exception)null, (Dictionary<string, object>)null);
			break;
		}
		sPReliabilityMonitor.Success();
	}

	internal static void SetHomePage(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupHomepageFeatureReceiver", TaggingUtilities.ReserveTag(18461411u), TaggingUtilities.ReserveTag(18461440u), TaggingUtilities.ReserveTag(18461441u), (SPLogType)0);
		SPFolder rootFolder = web.RootFolder;
		if (web.AllProperties["HomepageProvisioned"] as string != "1")
		{
			if (rootFolder.WelcomePage != "SitePages/Home.aspx")
			{
				rootFolder.WelcomePage = "SitePages/Home.aspx";
				rootFolder.Update();
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19268997u), "Homepage already provisioned.");
			}
			web.AllProperties["HomepageProvisioned"] = "1";
			web.Update();
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19268998u), "Homepage already provisioned.");
		}
	}

	internal static void ReghostHomepage(SPWeb web)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ReghostHomepage", TaggingUtilities.ReserveTag(20742557u), TaggingUtilities.ReserveTag(20742558u), TaggingUtilities.ReserveTag(20742559u), (SPLogType)0);
		try
		{
			SPFile file = web.GetFile("SitePages/Home.aspx");
			if (file.Exists)
			{
				if ((int)file.CustomizedPageStatus == 2)
				{
					SPListItem item = file.Item;
					SPContentTypeId val = (SPContentTypeId)item[SPBuiltInFieldId.ContentTypeId];
					if (((SPContentTypeId)(ref val)).IsChildOf(MiscConsts.SitePageContentType))
					{
						if (item.ComplianceInfo == null || !item.ComplianceInfo.TagPolicyHold)
						{
							SPDocumentLibrary documentLibrary = file.DocumentLibrary;
							if (documentLibrary != null)
							{
								bool parserDisabled = ((SPList)documentLibrary).ParserDisabled;
								try
								{
									if (!parserDisabled)
									{
										((SPList)documentLibrary).ParserDisabled = true;
										((SPList)documentLibrary).Update();
									}
									file.RevertContentStream();
									sPReliabilityMonitor.Success();
									return;
								}
								finally
								{
									if (((SPList)documentLibrary).ParserDisabled != parserDisabled)
									{
										using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("ReghostHomepageParserEnable", TaggingUtilities.ReserveTag(20742560u), TaggingUtilities.ReserveTag(20742561u), TaggingUtilities.ReserveTag(20742562u), (SPLogType)0);
										try
										{
											((SPList)documentLibrary).ParserDisabled = parserDisabled;
											((SPList)documentLibrary).Update();
											sPReliabilityMonitor2.Success();
										}
										catch (Exception ex)
										{
											sPReliabilityMonitor2.UnexpectedFailure(ex);
											throw;
										}
									}
								}
							}
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20742563u), "Missing list.");
						}
						else
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21067168u), "Homepage is on compliance hold.");
						}
					}
					else
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20742592u), "Content type mismatch.");
					}
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20742593u), "Already ghosted.");
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20742594u), "Missing homepage.");
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20742595u), ex2);
		}
	}

	internal static void PublishHomepage(SPWeb web)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I4
		if (SPKillSwitch.IsActivated(KillSwitchPublishHomepageUpgrader, "1/22/2018", "Publish home page"))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishHomepage", TaggingUtilities.ReserveTag(34996868u), TaggingUtilities.ReserveTag(34996869u), TaggingUtilities.ReserveTag(34996870u), (SPLogType)0);
		try
		{
			SPFile file = web.GetFile("SitePages/Home.aspx");
			if (file.Exists)
			{
				SPListItem item = file.Item;
				SPListItemVersionCollection versions = item.Versions;
				if (versions != null && ((SPBaseCollection)versions).Count == 2)
				{
					SPListItemVersion val = versions[0];
					if ((int)val.Level == 2 && val.VersionLabel == "1.1" && ((SPMember)val.CreatedBy.User).ID == ((SPMember)web.Site.SystemAccount).ID && (int)file.CheckOutType == 2)
					{
						file.Publish(string.Empty);
					}
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34996871u), ex);
		}
	}
}
