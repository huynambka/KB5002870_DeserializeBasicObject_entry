using System;

namespace Microsoft.Office.Access.Services.Host;

internal interface IExcelServerProxyHost
{
	void EnsureClientConfigurationLoaded();

	T CreateServiceChannel<T>(Uri serverUrl, bool delegateUser);

	IDisposable CreateNonUserServiceContextScope();
}
