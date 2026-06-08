using System.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding;

internal class AzureAppContext
{
	private AzureAccount account;

	private AzureStorageAccount storage;

	private SqlAzureAccount sqlaccount;

	private HostedServicePrefix hostedServicePrefix;

	public string SubscriptionId => account.SubscriptionId;

	public X509Certificate2 ManagementApiCert => account.ManagementApiCert;

	public string CommonStorageAccountName => storage.AccountName;

	public string CommonStorageAccountKey => storage.Key;

	public string SqlAzureMasterDbAdminName => sqlaccount.AdminName;

	public SecureString SqlAzureMasterDbAdminPassword => sqlaccount.Password;

	public string SqlAzureServerName => sqlaccount.ServerName;

	public string HostedServicePrefix => hostedServicePrefix.Name;

	public string AzureServiceEndPoint => hostedServicePrefix.EndPoint;

	public AzureAppContext()
	{
		account = new AzureAccount();
		storage = new AzureStorageAccount();
		sqlaccount = new SqlAzureAccount();
		hostedServicePrefix = new HostedServicePrefix();
	}

	public bool IsAzureAccountAvailable()
	{
		if (!string.IsNullOrWhiteSpace(account.SubscriptionId))
		{
			return true;
		}
		return false;
	}
}
