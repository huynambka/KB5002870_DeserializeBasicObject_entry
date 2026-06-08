using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C4 RID: 12740
	[TargetSchemaVersion("4.0.12.0")]
	internal sealed class AddBdcServiceApplicationHttpBinding : SPFarmAction
	{
		// Token: 0x17009D30 RID: 40240
		// (get) Token: 0x0601E6FC RID: 124668 RVA: 0x00A7BC28 File Offset: 0x00A79E28
		public override string Description
		{
			get
			{
				return "Add the http endpoint to each BDC service application.";
			}
		}

		// Token: 0x0601E6FD RID: 124669 RVA: 0x00A7BC30 File Offset: 0x00A79E30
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
							base.Log.InfoTag(2458387U, "Updating service application '{0}'", new object[] { spiisWebServiceApplication.Name });
							SPIisWebServiceEndpoint spiisWebServiceEndpoint = null;
							foreach (IServiceEndpoint serviceEndpoint in spiisWebServiceApplication.Endpoints)
							{
								SPIisWebServiceEndpoint spiisWebServiceEndpoint2 = (SPIisWebServiceEndpoint)serviceEndpoint;
								if (string.Equals("http", spiisWebServiceEndpoint2.Name, StringComparison.OrdinalIgnoreCase))
								{
									spiisWebServiceEndpoint = spiisWebServiceEndpoint2;
									break;
								}
							}
							if (null == spiisWebServiceEndpoint)
							{
								base.Log.InfoTag(2458388U, "Adding the http endpoint for BdcServiceApplication");
								try
								{
									spiisWebServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "http");
								}
								catch (Exception ex)
								{
									base.Log.WarningTag(2458389U, "An error occurred while adding the http endpoint.  The service application should be re-created after upgrade.  Exception details: ", ex);
								}
								base.Log.InfoTag(2458390U, "Successfully added the http endpoint");
							}
							else
							{
								base.Log.InfoTag(2458391U, "The http endpoint already exists");
							}
						}
					}
					return;
				}
			}
			base.Log.DebugTag(2458392U, "Unable to get the BDC service object.");
		}

		// Token: 0x04019310 RID: 103184
		private const string HttpEndpointName = "http";
	}
}
