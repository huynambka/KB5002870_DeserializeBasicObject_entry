using System;
using System.Threading;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.Host;

internal interface IAccessServicesHostInstance
{
	bool ManagedServicesOnly { get; }

	IExcelServerSettingsContainer Settings { get; }

	bool IsProductEnabled { get; }

	bool UseHttpsForWebServices { get; }

	bool ApplicationExists(string sspName);

	string GetApplicationName();

	bool IsLocalInstanceOnline();

	ExcelServerRegionalSettings GetCurrentRegionalSettings();

	IServiceConfiguration GetServiceConfiguration();

	IDatabaseServer GetServerConfiguration(Guid refId);

	bool QueueUserWorkItem(WaitCallback callBack, object state);
}
