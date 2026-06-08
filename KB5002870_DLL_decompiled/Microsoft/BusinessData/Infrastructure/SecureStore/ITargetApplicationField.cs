namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ITargetApplicationField
{
	string Name { get; }

	bool IsMasked { get; }

	SecureStoreCredentialType CredentialType { get; }
}
