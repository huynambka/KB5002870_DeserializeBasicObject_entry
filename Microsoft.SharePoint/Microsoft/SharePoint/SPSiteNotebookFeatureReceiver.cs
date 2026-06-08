using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F4 RID: 4596
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSiteNotebookFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600B734 RID: 46900 RVA: 0x00498ECC File Offset: 0x004970CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebookFeatureReceiver.FeatureActivated", TaggingUtilities.ReserveTag(6629155U), TaggingUtilities.ReserveTag(6629184U), TaggingUtilities.ReserveTag(6629185U), SPLogType.Engagement, null))
			{
				SPWeb spweb = properties.Feature.Parent as SPWeb;
				if (spweb == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629186U), "Provisioning Notebook: Activating and no SPWeb in properties", null);
					throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
				}
				if (!SPWOPIHost.IsWOPIEnabled(string.Empty, "OneNote.Notebook", SPWOPIAction.View, false))
				{
					ULS.SendTraceTag(6629187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning Notebook: WOPI not enabled, removing feature.");
					try
					{
						spweb.Features.Remove(new Guid("F151BB39-7C3B-414F-BB36-6BF18872052F"));
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629188U), ex, null);
						throw;
					}
				}
				else
				{
					SPSiteNotebook.ProvisionNotebook(spweb);
					SPSiteNotebook.AddLink(spweb);
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x0600B735 RID: 46901 RVA: 0x00498FDC File Offset: 0x004971DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebookFeatureReceiver.FeatureDeactivating", TaggingUtilities.ReserveTag(6629189U), TaggingUtilities.ReserveTag(6629190U), TaggingUtilities.ReserveTag(6629191U), SPLogType.Engagement, null))
			{
				SPWeb spweb = properties.Feature.Parent as SPWeb;
				if (spweb == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629192U), "Provisioning Notebook: Deactivating and no SPWeb in properties", null);
					throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
				}
				SPSiteNotebook.RemoveLink(spweb);
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600B736 RID: 46902 RVA: 0x00499084 File Offset: 0x00497284
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteNotebookFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(6629193U), TaggingUtilities.ReserveTag(6629194U), TaggingUtilities.ReserveTag(6629195U), SPLogType.Engagement, null))
			{
				SPWeb spweb = properties.Feature.Parent as SPWeb;
				if (spweb == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6629196U), "Provisioning Notebook: Upgrading and no SPWeb in properties", null);
					throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
				}
				SPSiteNotebook.RemoveLink(spweb);
				SPSiteNotebook.ProvisionNotebook(spweb);
				SPSiteNotebook.AddLink(spweb);
				base.FeatureUpgrading(properties, upgradeActionName, parameters);
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x04006BE0 RID: 27616
		internal const string NotebookFeatureGuid = "F151BB39-7C3B-414F-BB36-6BF18872052F";
	}
}
