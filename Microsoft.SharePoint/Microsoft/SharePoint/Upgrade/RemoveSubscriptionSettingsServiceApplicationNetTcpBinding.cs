using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C3 RID: 12739
	[TargetSchemaVersion("4.0.11.0")]
	internal sealed class RemoveSubscriptionSettingsServiceApplicationNetTcpBinding : SPFarmAction
	{
		// Token: 0x17009D2F RID: 40239
		// (get) Token: 0x0601E6F8 RID: 124664 RVA: 0x00A7B9C4 File Offset: 0x00A79BC4
		public override string Description
		{
			get
			{
				return "Remove the net.tcp endpoint from each subscription settings service application.";
			}
		}

		// Token: 0x0601E6F9 RID: 124665 RVA: 0x00A7B9CC File Offset: 0x00A79BCC
		public override void Upgrade()
		{
			SPSubscriptionSettingsService value = base.Farm.Services.GetValue<SPSubscriptionSettingsService>();
			if (null != value)
			{
				using (IEnumerator<SPServiceApplication> enumerator = value.Applications.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServiceApplication spserviceApplication = enumerator.Current;
						SPIisWebServiceApplication spiisWebServiceApplication = spserviceApplication as SPIisWebServiceApplication;
						if (null != spiisWebServiceApplication && spiisWebServiceApplication is SPSubscriptionSettingsServiceApplication)
						{
							base.Log.InfoTag(2458380U, "Updating service application '{0}'", new object[] { spiisWebServiceApplication.Name });
							SPIisWebServiceEndpoint endpointByName = this.GetEndpointByName(spiisWebServiceApplication, "net.tcp");
							if (null != endpointByName)
							{
								try
								{
									SPIisWebServiceEndpoint defaultEndpoint = spiisWebServiceApplication.DefaultEndpoint;
									if (null != defaultEndpoint && string.Equals(defaultEndpoint.Name, endpointByName.Name, StringComparison.Ordinal))
									{
										SPIisWebServiceEndpoint endpointByName2 = this.GetEndpointByName(spiisWebServiceApplication, "http");
										if (!(null != endpointByName2))
										{
											base.Log.InfoTag(2458381U, "The net.tcp endpoint cannot be deleted because an alternative default endpoint cannot be found.");
											break;
										}
										spiisWebServiceApplication.DefaultEndpoint = endpointByName2;
										spiisWebServiceApplication.Update();
									}
									endpointByName.Unprovision();
									base.Log.InfoTag(2458382U, "Successfully unprovisioned the net.tcp endpoint");
									endpointByName.Delete();
									base.Log.InfoTag(2458383U, "Successfully deleted the net.tcp endpoint");
									continue;
								}
								catch (Exception ex)
								{
									base.Log.WarningTag(2458384U, "An error occurred while removing the net.tcp endpoint.  The service application should be re-created after upgrade.  Exception details: ", ex);
									continue;
								}
							}
							base.Log.DebugTag(2458385U, "Unable to find the net.tcp endpoint");
						}
					}
					return;
				}
			}
			base.Log.DebugTag(2458386U, "Unable to get the service object.");
		}

		// Token: 0x0601E6FA RID: 124666 RVA: 0x00A7BBA4 File Offset: 0x00A79DA4
		private SPIisWebServiceEndpoint GetEndpointByName(SPIisWebServiceApplication application, string endpointName)
		{
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			if (endpointName == null)
			{
				return null;
			}
			SPIisWebServiceEndpoint spiisWebServiceEndpoint = null;
			foreach (IServiceEndpoint serviceEndpoint in application.Endpoints)
			{
				SPIisWebServiceEndpoint spiisWebServiceEndpoint2 = (SPIisWebServiceEndpoint)serviceEndpoint;
				if (string.Equals(endpointName, spiisWebServiceEndpoint2.Name, StringComparison.Ordinal))
				{
					spiisWebServiceEndpoint = spiisWebServiceEndpoint2;
					break;
				}
			}
			return spiisWebServiceEndpoint;
		}

		// Token: 0x0401930F RID: 103183
		private const string NetTcpEndpointName = "net.tcp";
	}
}
