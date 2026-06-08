using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScheduledProjectSiteFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		if (string.Equals(upgradeActionName, "Remove Custom Files", StringComparison.Ordinal))
		{
			RemoveOldPages(val);
		}
	}

	private static void RemoveOldPages(SPWeb web)
	{
		string[] filesToDelete = new string[2] { "IssuesRisksDeliverables.aspx", "ProjectSchedule.aspx" };
		(from file in ((IEnumerable)web.Files).OfType<SPFile>()
			where filesToDelete.Contains(file.Url, StringComparer.OrdinalIgnoreCase)
			select file).ToList().ForEach(delegate(SPFile file)
		{
			file.Delete();
		});
		string pageUrl = SPUtility.ConcatUrls(web.ServerRelativeUrl, "IssuesRisksDeliverables.aspx");
		SPNavigationNode val = ((IEnumerable)web.Navigation.QuickLaunch).OfType<SPNavigationNode>().FirstOrDefault((SPNavigationNode node) => string.Equals(node.Url, pageUrl, StringComparison.OrdinalIgnoreCase));
		if (val != null)
		{
			val.Delete();
		}
	}
}
