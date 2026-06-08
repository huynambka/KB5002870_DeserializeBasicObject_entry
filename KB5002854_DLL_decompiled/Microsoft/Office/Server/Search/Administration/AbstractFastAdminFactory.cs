using System;
using System.Configuration;
using System.Globalization;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class AbstractFastAdminFactory
{
	protected string adminServiceLocation;

	protected string adminServiceUser;

	protected abstract string ServicePostfix { get; }

	protected abstract string ConfigPath { get; }

	protected abstract string ContractType { get; }

	private string UpnIdentity
	{
		get
		{
			string text = adminServiceUser;
			if (text == null)
			{
				text = "";
			}
			return text;
		}
	}

	protected AbstractFastAdminFactory(string adminLocation, string adminUser)
	{
		adminServiceLocation = adminLocation;
		adminServiceUser = adminUser;
	}

	protected string GetServiceAddress()
	{
		string protocolHostPort = FastServiceApplicationPropertiesHelper.GetProtocolHostPort(adminServiceLocation);
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { protocolHostPort, ServicePostfix });
	}

	internal string GetEndpointConfigurationName()
	{
		Uri address = new Uri(GetServiceAddress());
		return GetEndpointConfigurationName(address);
	}

	internal Configuration GetConfiguration()
	{
		string configPath = ConfigPath;
		string endpointConfigurationName = GetEndpointConfigurationName();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(configPath);
		Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
		ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(configuration);
		string key = "contractType:" + ContractType + ";name:" + endpointConfigurationName;
		ChannelEndpointElement channelEndpointElement = sectionGroup.Client.Endpoints[key];
		channelEndpointElement.Address = new Uri(GetServiceAddress());
		channelEndpointElement.Identity.UserPrincipalName.Value = UpnIdentity;
		return configuration;
	}

	protected static string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeNetTcp)
		{
			return string.Empty;
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		return "http";
	}
}
