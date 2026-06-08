using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.12.0")]
internal sealed class AddBdcServiceApplicationHttpBinding : SPFarmAction
{
	private const string HttpEndpointName = "http";

	public override string Description => "Add the http endpoint to each BDC service application.";

	public override void Upgrade()
	{
		BdcService value = base.Farm.Services.GetValue<BdcService>();
		if (null != value)
		{
			foreach (SPServiceApplication application in value.Applications)
			{
				SPIisWebServiceApplication sPIisWebServiceApplication = application as SPIisWebServiceApplication;
				if (null != sPIisWebServiceApplication && sPIisWebServiceApplication is BdcServiceApplication)
				{
					base.Log.InfoTag(2458387u, "Updating service application '{0}'", sPIisWebServiceApplication.Name);
					SPIisWebServiceEndpoint sPIisWebServiceEndpoint = null;
					foreach (SPIisWebServiceEndpoint endpoint in sPIisWebServiceApplication.Endpoints)
					{
						if (string.Equals("http", endpoint.Name, StringComparison.OrdinalIgnoreCase))
						{
							sPIisWebServiceEndpoint = endpoint;
							break;
						}
					}
					if (null == sPIisWebServiceEndpoint)
					{
						base.Log.InfoTag(2458388u, "Adding the http endpoint for BdcServiceApplication");
						try
						{
							sPIisWebServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "http");
						}
						catch (Exception exception)
						{
							base.Log.WarningTag(2458389u, "An error occurred while adding the http endpoint.  The service application should be re-created after upgrade.  Exception details: ", exception);
						}
						base.Log.InfoTag(2458390u, "Successfully added the http endpoint");
					}
					else
					{
						base.Log.InfoTag(2458391u, "The http endpoint already exists");
					}
				}
			}
			return;
		}
		base.Log.DebugTag(2458392u, "Unable to get the BDC service object.");
	}
}
