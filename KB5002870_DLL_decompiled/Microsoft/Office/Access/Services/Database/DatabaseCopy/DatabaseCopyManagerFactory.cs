using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal static class DatabaseCopyManagerFactory
{
	private const string DefaultManagementEndpoint = "core.windows.net";

	public static string GetManagementEndpoint => "core.windows.net";

	public static IDatabaseCopyManager Create(string subscriptionId, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		return new DatabaseCopyManager(subscriptionId, managementEndpoint, managementCertificate);
	}

	public static IDatabaseCopyManager Create()
	{
		return new DatabaseCopyManagerForSterlingServer();
	}
}
