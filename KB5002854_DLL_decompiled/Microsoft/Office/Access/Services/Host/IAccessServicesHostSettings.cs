namespace Microsoft.Office.Access.Services.Host;

internal interface IAccessServicesHostSettings : IExcelServerSettingsContainer
{
	int MaxSessionsPerUser { get; }

	int MaxPrivateBytes { get; }

	int QueryTimeout { get; }

	int RecoveryPointObjective { get; }
}
