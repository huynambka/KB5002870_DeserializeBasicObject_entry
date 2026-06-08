namespace Microsoft.SharePoint.Administration.AppDeployment;

internal sealed class RemoteWebSiteDeploymentConstants
{
	public const int EstimatedDurationInMinutes = 5;

	public const int WebDeployRetryCount = 5;

	public const string WebSiteName = "WebSiteName";

	public const string UpgradeWebSiteName = "UpgradeWebSiteName";

	public const string UpgradeWebSiteHostName = "UpgradeWebSiteHostName";

	public const string RemoteWebUrl = "RemoteWebUrl";

	public const string ClientId = "ClientId";

	public const string ClientSecret = "ClientSecret";

	public const string SecondaryClientSecret = "SecondaryClientSecret";

	public const string HostedAppSigningKey = "HostedAppSigningKey";

	public const string Realm = "Realm";

	public const string SqlAzureConnectionString = "SqlAzureConnectionString";

	public const string DatabaseCredentialsTargetAppId = "DatabaseCredentialsTargetAppId";

	public const string ServerReferenceId = "ServerReferenceId";

	public const string DatabaseName = "DatabaseName";

	public const string SecretState = "SecretState";

	public const string UnencodedOAuthAppId = "UnencodedOAuthAppId";

	public const string LastClientSecretUpdate = "LastClientSecretUpdate";

	public const string ClientSecretExpirationDate = "ClientSecretExpirationDate";

	public const string SecureStoreTargetApplicationName = "__RemoteAppManagementInfo__";

	public const string RemoteWebSiteBaseUrl = "https://{0}";

	public const string CreatedSecret = "CreatedSecret";

	public const string RegisteredSecret = "RegisteredSecret";

	public const string SwappedSecret = "SwappedSecret";

	public const int AppSecretExpirationTimeYears = 3;

	internal const string RemoteAppRedirectUrl = "https://{0}/Redirect_uri.aspx";

	public const string WebSiteNameFormat = "{0}-{1}-{2}";
}
