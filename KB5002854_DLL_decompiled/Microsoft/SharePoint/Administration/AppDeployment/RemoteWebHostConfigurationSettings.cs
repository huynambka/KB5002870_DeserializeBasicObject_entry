namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class RemoteWebHostConfigurationSettings
{
	public string ClientId { get; private set; }

	public string ClientSecret { get; private set; }

	public string SecondaryClientSecret { get; private set; }

	public string LastClientSecretUpdate { get; private set; }

	public string ClientSecretExpirationDate { get; private set; }

	public string Realm { get; private set; }

	public string SqlAzureConnectionString { get; private set; }

	public RemoteWebHostConfigurationSettings(string clientId, string clientSecret, string secondaryClientSecret, string lastClientSecretUpdate, string clientSecretExpirationDate, string realm, string sqlAzureConnectionString)
	{
		ClientId = clientId;
		ClientSecret = clientSecret;
		SecondaryClientSecret = secondaryClientSecret;
		LastClientSecretUpdate = lastClientSecretUpdate;
		ClientSecretExpirationDate = clientSecretExpirationDate;
		Realm = realm;
		SqlAzureConnectionString = sqlAzureConnectionString;
	}
}
