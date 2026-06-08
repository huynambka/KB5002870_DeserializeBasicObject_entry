using System.Globalization;

namespace Microsoft.Office.Access.Services.Database;

internal class AzureManagementAccount
{
	public string SubscriptionId { get; set; }

	public string Domain { get; set; }

	public string Location { get; set; }

	public string AzureManagementUrl { get; private set; }

	public AzureManagementAccount(string domain, string subscriptionId, string location)
	{
		Domain = domain;
		SubscriptionId = subscriptionId;
		Location = location;
		AzureManagementUrl = GetAzureManagementUrl(domain, subscriptionId);
	}

	public string GetAzureManagementFirewallUrl(string serverUrl)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/firewallrules/AccessServicesFirewallRule", new object[2]
		{
			AzureManagementUrl,
			GetServerNameFromServerURL(serverUrl)
		});
	}

	private static string GetAzureManagementUrl(string domain, string subscriptionId)
	{
		return string.Format(CultureInfo.InvariantCulture, "https://management.{0}:8443/{1}/servers", new object[2] { domain, subscriptionId });
	}

	public static string GetServerNameFromServerURL(string serverUrl)
	{
		return serverUrl.Substring(0, serverUrl.IndexOf('.'));
	}
}
