using System;
using System.Web;

namespace Microsoft.Office.Access.Server.Host;

internal interface IExcelServerProxyHost
{
	GetConfigurationCallback ClientConfigurationProvider { set; }

	void EnsureClientConfigurationLoaded();

	T CreateServiceChannel<T>(Uri serverUrl, bool delegateUser);

	string RebaseUriToZone(HttpContext context, string uri);

	IDisposable CreateNonUserServiceContextScope();
}
