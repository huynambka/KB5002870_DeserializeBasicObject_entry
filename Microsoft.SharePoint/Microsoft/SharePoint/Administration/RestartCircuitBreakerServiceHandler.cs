using System;
using System.Globalization;
using System.ServiceProcess;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A5A RID: 2650
	internal sealed class RestartCircuitBreakerServiceHandler : SPUnattendFarmJoinHandler
	{
		// Token: 0x17001F44 RID: 8004
		// (get) Token: 0x06006E62 RID: 28258 RVA: 0x0033986B File Offset: 0x00337A6B
		public override string ExpectKey
		{
			get
			{
				return "RestartCircuitBreakerService";
			}
		}

		// Token: 0x17001F45 RID: 8005
		// (get) Token: 0x06006E63 RID: 28259 RVA: 0x00339872 File Offset: 0x00337A72
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06006E64 RID: 28260 RVA: 0x0033987C File Offset: 0x00337A7C
		protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
		{
			try
			{
				ServiceController serviceController = new ServiceController("CircuitBreaker");
				TimeSpan timeSpan = new TimeSpan(0, 0, 180);
				string text = string.Format(CultureInfo.InvariantCulture, "SYSTEM\\CurrentControlSet\\services\\" + serviceController.ServiceName, new object[0]);
				ULS.SendTraceTag(7919053U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CircuitBreaker keyName {0}", new object[] { text });
				using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default))
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey(text))
					{
						int num = (int)registryKey2.GetValue("Start");
						ULS.SendTraceTag(7919054U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CircuitBreaker keyStartTypeValue {0}", new object[] { num.ToString() });
						registryKey2.Close();
						if (num != 4)
						{
							if (serviceController.Status != ServiceControllerStatus.Running)
							{
								serviceController.Start();
								serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
								ULS.SendTraceTag(5001857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CircuitBreaker service started");
							}
							else
							{
								ULS.SendTraceTag(7919055U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Circuit breaker service is running. Skipping starting of the service");
							}
						}
						else
						{
							ULS.SendTraceTag(7919056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Circuit breaker service is disabled. Skipping starting of the service");
						}
					}
				}
			}
			catch (InvalidOperationException)
			{
				ULS.SendTraceTag(5001858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RestartCircuitBreakerServiceHandler:InvalidOperationException while starting ther circuitbreaker service");
				throw;
			}
		}
	}
}
