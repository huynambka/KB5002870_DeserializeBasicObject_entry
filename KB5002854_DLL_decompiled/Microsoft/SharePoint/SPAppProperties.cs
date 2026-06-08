using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "45493869-65A1-4B1E-A159-C7B32EB57794", IsBeta = true, Name = "AppProperties", ValueObject = true)]
[SubsetCallableType]
internal class SPAppProperties
{
	[ClientCallableProperty(SetProperty = false)]
	internal bool RemoveEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool ManagePermissionsEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsDisabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool AppSettingsEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string SupportUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string Publisher { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string Description { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string EulaUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsAnonymous { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool ViewInMarketPlaceEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool MonitoringEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool ManageSeatsEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool ManagedDeploymentEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool SideLoadEnabled { get; set; }
}
