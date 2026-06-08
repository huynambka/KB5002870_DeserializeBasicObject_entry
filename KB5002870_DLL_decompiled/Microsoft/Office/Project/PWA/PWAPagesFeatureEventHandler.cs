using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PWAPagesFeatureEventHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2172613u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Entering FeatureActivated");
		SPWeb val = LookupSPWeb(properties);
		if (val != null)
		{
			P14WebPartUpgrader.EnableAndUpgradePWAPagesFeature(val);
		}
		Version version = new Version(15, 0, 0, 0);
		if (properties.Feature.Definition.Version >= version)
		{
			ULS.SendTraceTag(2172614u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Inside FeatureActivated, Entering ConnectTimelineToProjectCenter");
			UpgradedPWAPages.ConnectTimelineToProjectCenter(val);
			ULS.SendTraceTag(2172615u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Inside FeatureActivated, Leaving ConnectTimelineToProjectCenter");
		}
		ULS.SendTraceTag(2172616u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Leaving FeatureActivated");
	}

	private SPWeb LookupSPWeb(SPFeatureReceiverProperties properties)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)properties.Definition.Scope != 3)
		{
			ULS.SendTraceTag(2172617u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Feature definition scope was unexpected: {0}", ((object)properties.Definition.Scope).ToString());
			return null;
		}
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(2172618u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Cannot obtain web object.");
			return null;
		}
		return val;
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2172619u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Entering FeatureUpgrading for action {0}", upgradeActionName);
		SPWeb val = LookupSPWeb(properties);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(PJContext.Current.LanguageCulture, "FeatureIsNotWebScope", new object[0]));
		}
		switch (upgradeActionName)
		{
		case "AddProjectCenterTimeline":
			P15WebPartUpgrader.AddProjectCenterTimelineToProjectsPage(val);
			break;
		case "Clear Chrome Type for Issues and Risks":
			P15WebPartUpgrader.RemoveChromeTypeFromIssuesAndRisks(val);
			break;
		case "ClearChromeForReminders":
			P15WebPartUpgrader.RemoveChromeTypeFromReminders(val);
			break;
		case "RemoveHomeNavLink":
			P15WebPartUpgrader.RemoveHomeNavLink(val);
			break;
		case "UpdateProjectBICenterLogo":
			P15WebPartUpgrader.UpdateProjectBICenterLogo(val);
			break;
		case "UpdatePWALogo":
			UpdatePWALogo(val);
			break;
		case "HideContentsLink":
			ULS.SendTraceTag(2623448u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Setting HideSiteContentsLink = true for {0}", val.Url);
			val.HideSiteContentsLink = true;
			val.Update();
			break;
		case "ReapplyCssTheming":
			ULS.SendTraceTag(4060177u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Reapply css theming for [Web={0}]", val.Url);
			ReapplyCssTheming(val);
			ULS.SendTraceTag(4060178u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Reapplication of css theming for [Web={0}] is complete.", val.Url);
			break;
		}
		ULS.SendTraceTag(2172620u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Leaving FeatureUpgrading");
	}

	private void ReapplyCssTheming(SPWeb web)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPTheme.EnforceThemedStylesForWeb(web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4469596u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "ReapplyCssTheming: An exception was hit while attempting to reapply themes. The themes may have to be re-applied manually to enable features depending on new CSS. [SiteId={0}][Exception={1}]", web.ID, ex);
			throw new SPFeatureUpgradeInformativeWarningException($"ReapplyCssTheming: An exception was hit while attempting to reapply themes [SiteId={web.ID}][Exception={ex}]", ex);
		}
	}

	private void UpdatePWALogo(SPWeb web)
	{
		ULS.SendTraceTag(2482825u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Setting the PWA Web logo....");
		web.SiteLogoUrl = SPUtility.ConcatUrls("/", SPUtility.ConcatUrls(SPUtility.GetLayoutsFolder(web), "/inc/pwa/images/SiteIcon.png"));
		web.Update();
		ULS.SendTraceTag(2482826u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Successfully set the PWA Web logo....");
	}
}
