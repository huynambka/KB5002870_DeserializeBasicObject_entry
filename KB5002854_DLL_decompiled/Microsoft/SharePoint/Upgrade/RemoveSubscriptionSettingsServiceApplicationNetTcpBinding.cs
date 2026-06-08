using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.11.0")]
internal sealed class RemoveSubscriptionSettingsServiceApplicationNetTcpBinding : SPFarmAction
{
	private const string NetTcpEndpointName = "net.tcp";

	public override string Description => "Remove the net.tcp endpoint from each subscription settings service application.";

	public override void Upgrade()
	{
		SPSubscriptionSettingsService value = base.Farm.Services.GetValue<SPSubscriptionSettingsService>();
		if (null != value)
		{
			foreach (SPServiceApplication application in value.Applications)
			{
				SPIisWebServiceApplication sPIisWebServiceApplication = application as SPIisWebServiceApplication;
				if (null != sPIisWebServiceApplication && sPIisWebServiceApplication is SPSubscriptionSettingsServiceApplication)
				{
					base.Log.InfoTag(2458380u, "Updating service application '{0}'", sPIisWebServiceApplication.Name);
					SPIisWebServiceEndpoint endpointByName = GetEndpointByName(sPIisWebServiceApplication, "net.tcp");
					if (null != endpointByName)
					{
						try
						{
							SPIisWebServiceEndpoint defaultEndpoint = sPIisWebServiceApplication.DefaultEndpoint;
							if (null != defaultEndpoint && string.Equals(defaultEndpoint.Name, endpointByName.Name, StringComparison.Ordinal))
							{
								SPIisWebServiceEndpoint endpointByName2 = GetEndpointByName(sPIisWebServiceApplication, "http");
								if (!(null != endpointByName2))
								{
									base.Log.InfoTag(2458381u, "The net.tcp endpoint cannot be deleted because an alternative default endpoint cannot be found.");
									break;
								}
								sPIisWebServiceApplication.DefaultEndpoint = endpointByName2;
								sPIisWebServiceApplication.Update();
							}
							endpointByName.Unprovision();
							base.Log.InfoTag(2458382u, "Successfully unprovisioned the net.tcp endpoint");
							endpointByName.Delete();
							base.Log.InfoTag(2458383u, "Successfully deleted the net.tcp endpoint");
						}
						catch (Exception exception)
						{
							base.Log.WarningTag(2458384u, "An error occurred while removing the net.tcp endpoint.  The service application should be re-created after upgrade.  Exception details: ", exception);
						}
					}
					else
					{
						base.Log.DebugTag(2458385u, "Unable to find the net.tcp endpoint");
					}
				}
			}
			return;
		}
		base.Log.DebugTag(2458386u, "Unable to get the service object.");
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
