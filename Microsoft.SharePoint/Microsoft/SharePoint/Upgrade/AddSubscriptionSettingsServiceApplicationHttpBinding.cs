using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C2 RID: 12738
	[TargetSchemaVersion("4.0.10.0")]
	internal sealed class AddSubscriptionSettingsServiceApplicationHttpBinding : SPFarmAction
	{
		// Token: 0x17009D2E RID: 40238
		// (get) Token: 0x0601E6F4 RID: 124660 RVA: 0x00A7B802 File Offset: 0x00A79A02
		public override string Description
		{
			get
			{
				return "Add the http endpoint to each subscription settings service application.";
			}
		}

		// Token: 0x0601E6F5 RID: 124661 RVA: 0x00A7B80C File Offset: 0x00A79A0C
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
							base.Log.InfoTag(2458375U, "Updating service application '{0}'", new object[] { spiisWebServiceApplication.Name });
							SPIisWebServiceEndpoint endpointByName = this.GetEndpointByName(spiisWebServiceApplication, "http");
							if (null == endpointByName)
							{
								base.Log.InfoTag(2458376U, "Adding the http endpoint");
								spiisWebServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "optimized");
								base.Log.InfoTag(2458377U, "Successfully added the http endpoint");
							}
							else
							{
								base.Log.InfoTag(2458378U, "The http endpoint already exists");
							}
						}
					}
					return;
				}
			}
			base.Log.WarningTag(2458379U, "Unable to get the service object.");
		}

		// Token: 0x0601E6F6 RID: 124662 RVA: 0x00A7B940 File Offset: 0x00A79B40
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
	}
}
