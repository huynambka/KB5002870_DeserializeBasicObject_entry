using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWikiWelcomeFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = (SPWeb)properties.Feature.Parent;
		SPFolder rootFolder = sPWeb.RootFolder;
		rootFolder.WelcomePage = SPUtility.GetLocalizedString("$Resources:core,WikiWebLibPages_Folder;/$Resources:core,WikiPageHomePageName;.aspx", "core", sPWeb.Language);
		rootFolder.Update();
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
