using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

public sealed class AccessServiceHostFactory : ServiceHostFactory
{
	static AccessServiceHostFactory()
	{
		ExcelServerHost.SetHost(ApplicationHost.SessionHost);
	}

	protected override ServiceHost CreateServiceHost(Type serviceType, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = new ServiceHost(serviceType, baseAddresses);
		ApplicationHost.SessionHost.ConfigureServiceHost(serviceHost);
		return serviceHost;
	}
}
