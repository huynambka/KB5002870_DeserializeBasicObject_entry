using System;

namespace Microsoft.Office.Access.Services.Host;

internal interface IAccessServicesHost : IExcelServerHost
{
	int HostId { get; }

	IAccessServicesHostSettings Settings { get; }

	bool SettingsAvailable { get; }

	bool HasConfigurationFile { get; }

	bool IsCorrectlyProvisioned { get; }

	bool IsCNHosted { get; }

	IListCsdlWriter ListCsdlWriter { get; }

	IListDataLinkFactory ListDataLinkFactory { get; }

	IAccessServicesResourceConsumptionProvider AccessServicesResourceConsumptionProviderInstance { get; }

	IResponseTimeUsageProvider ResponseTimeUsageProviderInstance { get; }

	string AppPrincipalIdentifier { get; }

	ITrustedLocation GetTrustedLocation(Uri uri);
}
