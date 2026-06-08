using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.10.0")]
internal sealed class AddSubscriptionSettingsServiceApplicationHttpBinding : SPFarmAction
{
	public override string Description => "Add the http endpoint to each subscription settings service application.";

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
					base.Log.InfoTag(2458375u, "Updating service application '{0}'", sPIisWebServiceApplication.Name);
					SPIisWebServiceEndpoint endpointByName = GetEndpointByName(sPIisWebServiceApplication, "http");
					if (null == endpointByName)
					{
						base.Log.InfoTag(2458376u, "Adding the http endpoint");
						sPIisWebServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "optimized");
						base.Log.InfoTag(2458377u, "Successfully added the http endpoint");
					}
					else
					{
						base.Log.InfoTag(2458378u, "The http endpoint already exists");
					}
				}
			}
			return;
		}
		base.Log.WarningTag(2458379u, "Unable to get the service object.");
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
