using System;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.RemoteApp;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class SPAppOnUpgradedCalloutTask : SPAppLifecycleEventCalloutTask
{
	public override SPRemoteEventType EventType => SPRemoteEventType.AppUpgraded;

	public override bool ShouldCalloutOnDeploy => true;

	public override bool ShouldCalloutOnRollback => false;

	public override Uri GetTokenizedUrl()
	{
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		return sPAppPackage.AppManifest.UpgradedEventEndpoint;
	}
}
