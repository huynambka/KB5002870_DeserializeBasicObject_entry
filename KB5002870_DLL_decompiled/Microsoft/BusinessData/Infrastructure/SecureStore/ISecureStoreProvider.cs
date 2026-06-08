namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ISecureStoreProvider
{
	ISecureStoreProviderInformation ProviderInformation { get; }

	SecureStoreCredentialCollection GetCredentials(string appId);

	SecureStoreCredentialCollection GetRestrictedCredentials(string appId);

	string IssueTicket();

	SecureStoreCredentialCollection GetCredentialsUsingTicket(string ticket, string appId);

	void DeleteCredentials(string appId);
}
