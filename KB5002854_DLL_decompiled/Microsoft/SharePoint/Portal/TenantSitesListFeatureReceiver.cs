using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class TenantSitesListFeatureReceiver : SPFeatureReceiver
{
	private const int RetryCount = 3;

	private readonly Guid TenantSitesListFeatureKillSwitch = new Guid("A2D1BDF8-E3F1-40F0-B1FF-E9ADCF4459C1");

	private readonly Guid NewTenantSitesListFeatureKillSwitch = new Guid("2ED12A1B-1810-42C9-BC85-D35425462892");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	private void OldFeatureActivated(SPFeatureReceiverProperties properties)
	{
	}
}
