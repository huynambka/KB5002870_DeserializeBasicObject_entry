using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMDSFeatureReceiver : SPFeatureReceiver
{
	private const string MDSFeatureGuid = "87294C72-F260-42f3-A41B-981A2FFCE37A";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException"));
		}
		bool flag = true;
		int num = 0;
		do
		{
			try
			{
				sPWeb.EnableMinimalDownload = true;
				sPWeb.Update();
				flag = true;
			}
			catch (SPException)
			{
				sPWeb = new SPWeb(sPWeb.Site, sPWeb.Url);
				num++;
				flag = false;
			}
		}
		while (!flag && num < 3);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException"));
		}
		bool flag = true;
		int num = 0;
		do
		{
			try
			{
				sPWeb.EnableMinimalDownload = false;
				sPWeb.Update();
				flag = true;
			}
			catch (SPException)
			{
				sPWeb = new SPWeb(sPWeb.Site, sPWeb.Url);
				num++;
				flag = false;
			}
		}
		while (!flag && num < 3);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (!(properties.Feature.Parent is SPWeb))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException"));
		}
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
	}
}
