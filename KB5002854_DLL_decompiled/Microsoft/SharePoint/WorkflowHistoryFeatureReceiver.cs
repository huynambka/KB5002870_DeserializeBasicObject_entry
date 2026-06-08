using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowHistoryFeatureReceiver : SPFeatureReceiver
{
	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(GetType());
			}
			return log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WorkflowHistoryFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(7341578u), TaggingUtilities.ReserveTag(7341579u), TaggingUtilities.ReserveTag(7341580u));
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
		}
		try
		{
			if (upgradeActionName.Equals("SetExcludeFromTemplateFlag"))
			{
				foreach (SPList list in sPWeb.Lists)
				{
					if (object.Equals(list.TemplateFeatureId, properties.Feature.DefinitionId))
					{
						list.ExcludeFromTemplate = true;
						list.Update();
						Log.InfoTag(7341581u, "Set ExcludeFromTemplate flag for Workflow History list at SPWeb Url=" + sPWeb.Url + " with list Title=" + list.Title);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.InfoTag(7341582u, "WorkflowHistoryFeatureReceiver.FeatureUpgrading:Exception:" + ex.ToString());
			throw;
		}
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
		sPReliabilityMonitor.Success();
	}
}
