using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F7 RID: 4599
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WorkflowHistoryFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17003724 RID: 14116
		// (get) Token: 0x0600B740 RID: 46912 RVA: 0x0049960C File Offset: 0x0049780C
		private SPLog Log
		{
			get
			{
				if (this.log == null)
				{
					this.log = SPLog.GetInstance(base.GetType());
				}
				return this.log;
			}
		}

		// Token: 0x0600B741 RID: 46913 RVA: 0x00499630 File Offset: 0x00497830
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WorkflowHistoryFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(7341578U), TaggingUtilities.ReserveTag(7341579U), TaggingUtilities.ReserveTag(7341580U), SPLogType.Engagement, null))
			{
				SPWeb spweb = properties.Feature.Parent as SPWeb;
				if (spweb == null)
				{
					throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
				}
				try
				{
					if (upgradeActionName.Equals("SetExcludeFromTemplateFlag"))
					{
						foreach (object obj in spweb.Lists)
						{
							SPList splist = (SPList)obj;
							if (object.Equals(splist.TemplateFeatureId, properties.Feature.DefinitionId))
							{
								splist.ExcludeFromTemplate = true;
								splist.Update();
								this.Log.InfoTag(7341581U, "Set ExcludeFromTemplate flag for Workflow History list at SPWeb Url=" + spweb.Url + " with list Title=" + splist.Title);
							}
						}
					}
				}
				catch (Exception ex)
				{
					this.Log.InfoTag(7341582U, "WorkflowHistoryFeatureReceiver.FeatureUpgrading:Exception:" + ex.ToString());
					throw;
				}
				base.FeatureUpgrading(properties, upgradeActionName, parameters);
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x04006BE2 RID: 27618
		private SPLog log;
	}
}
