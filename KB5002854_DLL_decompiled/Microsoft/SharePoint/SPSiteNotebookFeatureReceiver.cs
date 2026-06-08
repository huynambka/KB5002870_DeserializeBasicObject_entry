using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteNotebookFeatureReceiver : SPFeatureReceiver
{
	internal const string NotebookFeatureGuid = "F151BB39-7C3B-414F-BB36-6BF18872052F";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebookFeatureReceiver.FeatureActivated", TaggingUtilities.ReserveTag(6629155u), TaggingUtilities.ReserveTag(6629184u), TaggingUtilities.ReserveTag(6629185u));
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629186u), "Provisioning Notebook: Activating and no SPWeb in properties");
			throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
		}
		if (!SPWOPIHost.IsWOPIEnabled(string.Empty, "OneNote.Notebook", SPWOPIAction.View))
		{
			ULS.SendTraceTag(6629187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: WOPI not enabled, removing feature.");
			try
			{
				sPWeb.Features.Remove(new Guid("F151BB39-7C3B-414F-BB36-6BF18872052F"));
				return;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629188u), ex);
				throw;
			}
		}
		SPSiteNotebook.ProvisionNotebook(sPWeb);
		SPSiteNotebook.AddLink(sPWeb);
		sPReliabilityMonitor.Success();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebookFeatureReceiver.FeatureDeactivating", TaggingUtilities.ReserveTag(6629189u), TaggingUtilities.ReserveTag(6629190u), TaggingUtilities.ReserveTag(6629191u));
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629192u), "Provisioning Notebook: Deactivating and no SPWeb in properties");
			throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
		}
		SPSiteNotebook.RemoveLink(sPWeb);
		sPReliabilityMonitor.Success();
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebookFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(6629193u), TaggingUtilities.ReserveTag(6629194u), TaggingUtilities.ReserveTag(6629195u));
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629196u), "Provisioning Notebook: Upgrading and no SPWeb in properties");
			throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
		}
		SPSiteNotebook.RemoveLink(sPWeb);
		SPSiteNotebook.ProvisionNotebook(sPWeb);
		SPSiteNotebook.AddLink(sPWeb);
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
		sPReliabilityMonitor.Success();
	}
}
