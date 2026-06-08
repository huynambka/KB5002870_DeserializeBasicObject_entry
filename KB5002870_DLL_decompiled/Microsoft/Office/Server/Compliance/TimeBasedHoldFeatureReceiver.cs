using System.Reflection;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.Office.Server.Compliance;

internal class TimeBasedHoldFeatureReceiver : SPFeatureReceiver
{
	private const string AllowSubsOnTopNavigation = "AllowSubwebsOnTopNavigation";

	private const string CaseDeleteEventReceiverName = "CaseDeleteEventReceiver";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		if (properties == null || properties.Feature == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string fullName = executingAssembly.FullName;
		SPEventReceiverDefinition val2 = val.RootWeb.EventReceivers.Add();
		val2.Name = "CaseDeleteEventReceiver";
		val2.Type = (SPEventReceiverType)202;
		val2.Type = (SPEventReceiverType)201;
		val2.Assembly = fullName;
		val2.Class = "Microsoft.Office.Server.Discovery.CaseDeleteEventReceiver";
		val2.Synchronization = (SPEventReceiverSynchronization)1;
		val2.Update();
		if (!val.RootWeb.AllProperties.ContainsKey("AllowSubwebsOnTopNavigation"))
		{
			val.RootWeb.AllProperties.Add("AllowSubwebsOnTopNavigation", false.ToString());
		}
		else
		{
			val.RootWeb.AllProperties["AllowSubwebsOnTopNavigation"] = false.ToString();
		}
		SPNavigationNodeCollection quickLaunch = val.RootWeb.Navigation.QuickLaunch;
		if (quickLaunch != null)
		{
			for (int num = ((SPBaseCollection)quickLaunch).Count - 1; num >= 0; num--)
			{
				quickLaunch[num].Delete();
			}
			quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,ComplianceSourceGroupsListTitle;", EcmCommonUrls.GetUrl(val.RootWeb, EcmCommonUrls.Id.EDiscoverySourceGroupsList)));
			quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoverySourcesListTitle;", EcmCommonUrls.GetUrl(val.RootWeb, EcmCommonUrls.Id.EDiscoverySourcesList)));
		}
		val.RootWeb.Update();
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
