using System;
using System.Globalization;
using System.ServiceProcess;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal sealed class RestartCircuitBreakerServiceHandler : SPUnattendFarmJoinHandler
{
	public override string ExpectKey => "RestartCircuitBreakerService";

	public override string ExpectValue => "true";

	protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
	{
		try
		{
			ServiceController serviceController = new ServiceController("CircuitBreaker");
			TimeSpan timeout = new TimeSpan(0, 0, 180);
			string text = string.Format(CultureInfo.InvariantCulture, "SYSTEM\\CurrentControlSet\\services\\" + serviceController.ServiceName);
			ULS.SendTraceTag(7919053u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CircuitBreaker keyName {0}", text);
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
			int num = (int)registryKey2.GetValue("Start");
			ULS.SendTraceTag(7919054u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CircuitBreaker keyStartTypeValue {0}", num.ToString());
			registryKey2.Close();
			if (num != 4)
			{
				if (serviceController.Status != ServiceControllerStatus.Running)
				{
					serviceController.Start();
					serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
					ULS.SendTraceTag(5001857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CircuitBreaker service started");
				}
				else
				{
					ULS.SendTraceTag(7919055u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Circuit breaker service is running. Skipping starting of the service");
				}
			}
			else
			{
				ULS.SendTraceTag(7919056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Circuit breaker service is disabled. Skipping starting of the service");
			}
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(5001858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RestartCircuitBreakerServiceHandler:InvalidOperationException while starting ther circuitbreaker service");
			throw;
		}
	}
}
