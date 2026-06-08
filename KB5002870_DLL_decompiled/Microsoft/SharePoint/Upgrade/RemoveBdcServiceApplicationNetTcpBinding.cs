using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.13.0")]
internal sealed class RemoveBdcServiceApplicationNetTcpBinding : SPFarmAction
{
	private const string HttpEndpointName = "http";

	private const string NetTcpEndpointName = "net.tcp";

	public override string Description => "Remove the net.tcp endpoint from each BDC service application.";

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
					base.Log.InfoTag(2458393u, "Updating service application '{0}'", sPIisWebServiceApplication.Name);
					SPIisWebServiceEndpoint endpointByName = GetEndpointByName(sPIisWebServiceApplication, "net.tcp");
					if (null != endpointByName)
					{
						try
						{
							SPIisWebServiceEndpoint defaultEndpoint = sPIisWebServiceApplication.DefaultEndpoint;
							if (null != defaultEndpoint && string.Equals(defaultEndpoint.Name, endpointByName.Name, StringComparison.Ordinal))
							{
								base.Log.InfoTag(2458394u, "Updating the default endpoint to '{0}'", "http");
								SPIisWebServiceEndpoint endpointByName2 = GetEndpointByName(sPIisWebServiceApplication, "http");
								if (!(null != endpointByName2))
								{
									base.Log.WarningTag(2458395u, "The net.tcp endpoint cannot be deleted because an alternative default endpoint cannot be found for BDC service application.");
									break;
								}
								sPIisWebServiceApplication.DefaultEndpoint = endpointByName2;
								sPIisWebServiceApplication.Update();
							}
							endpointByName.Unprovision();
							base.Log.InfoTag(2458396u, "Successfully unprovisioned the net.tcp endpoint");
							endpointByName.Delete();
							base.Log.InfoTag(2458397u, "Successfully deleted the net.tcp endpoint");
						}
						catch (Exception exception)
						{
							base.Log.WarningTag(2458398u, "An error occurred while removing the net.tcp endpoint.  The service application should be re-created after upgrade.  Exception details: ", exception);
						}
					}
					else
					{
						base.Log.DebugTag(2458399u, "Unable to find the net.tcp endpoint for service application '{0}'", sPIisWebServiceApplication.Name);
					}
				}
			}
			return;
		}
		base.Log.DebugTag(2458400u, "Unable to get the BDC service object.");
	}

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
		SPIisWebServiceEndpoint result = null;
		foreach (SPIisWebServiceEndpoint endpoint in application.Endpoints)
		{
			if (string.Equals(endpointName, endpoint.Name, StringComparison.Ordinal))
			{
				result = endpoint;
				break;
			}
		}
		return result;
	}
}
