using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C5 RID: 12741
	[TargetSchemaVersion("4.0.13.0")]
	internal sealed class RemoveBdcServiceApplicationNetTcpBinding : SPFarmAction
	{
		// Token: 0x17009D31 RID: 40241
		// (get) Token: 0x0601E6FF RID: 124671 RVA: 0x00A7BE08 File Offset: 0x00A7A008
		public override string Description
		{
			get
			{
				return "Remove the net.tcp endpoint from each BDC service application.";
			}
		}

		// Token: 0x0601E700 RID: 124672 RVA: 0x00A7BE10 File Offset: 0x00A7A010
		public override void Upgrade()
		{
			BdcService value = base.Farm.Services.GetValue<BdcService>();
			if (null != value)
			{
				using (IEnumerator<SPServiceApplication> enumerator = value.Applications.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServiceApplication spserviceApplication = enumerator.Current;
						SPIisWebServiceApplication spiisWebServiceApplication = spserviceApplication as SPIisWebServiceApplication;
						if (null != spiisWebServiceApplication && spiisWebServiceApplication is BdcServiceApplication)
						{
							base.Log.InfoTag(2458393U, "Updating service application '{0}'", new object[] { spiisWebServiceApplication.Name });
							SPIisWebServiceEndpoint endpointByName = this.GetEndpointByName(spiisWebServiceApplication, "net.tcp");
							if (null != endpointByName)
							{
								try
								{
									SPIisWebServiceEndpoint defaultEndpoint = spiisWebServiceApplication.DefaultEndpoint;
									if (null != defaultEndpoint && string.Equals(defaultEndpoint.Name, endpointByName.Name, StringComparison.Ordinal))
									{
										base.Log.InfoTag(2458394U, "Updating the default endpoint to '{0}'", new object[] { "http" });
										SPIisWebServiceEndpoint endpointByName2 = this.GetEndpointByName(spiisWebServiceApplication, "http");
										if (!(null != endpointByName2))
										{
											base.Log.WarningTag(2458395U, "The net.tcp endpoint cannot be deleted because an alternative default endpoint cannot be found for BDC service application.");
											break;
										}
										spiisWebServiceApplication.DefaultEndpoint = endpointByName2;
										spiisWebServiceApplication.Update();
									}
									endpointByName.Unprovision();
									base.Log.InfoTag(2458396U, "Successfully unprovisioned the net.tcp endpoint");
									endpointByName.Delete();
									base.Log.InfoTag(2458397U, "Successfully deleted the net.tcp endpoint");
									continue;
								}
								catch (Exception ex)
								{
									base.Log.WarningTag(2458398U, "An error occurred while removing the net.tcp endpoint.  The service application should be re-created after upgrade.  Exception details: ", ex);
									continue;
								}
							}
							base.Log.DebugTag(2458399U, "Unable to find the net.tcp endpoint for service application '{0}'", new object[] { spiisWebServiceApplication.Name });
						}
					}
					return;
				}
			}
			base.Log.DebugTag(2458400U, "Unable to get the BDC service object.");
		}

		// Token: 0x0601E701 RID: 124673 RVA: 0x00A7C024 File Offset: 0x00A7A224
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

		// Token: 0x04019311 RID: 103185
		private const string HttpEndpointName = "http";

		// Token: 0x04019312 RID: 103186
		private const string NetTcpEndpointName = "net.tcp";
	}
}
