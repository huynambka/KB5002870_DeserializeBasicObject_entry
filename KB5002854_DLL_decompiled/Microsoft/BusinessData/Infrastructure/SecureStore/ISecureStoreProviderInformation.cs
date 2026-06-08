namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ISecureStoreProviderInformation
{
	string AssemblyName { get; }

	string Version { get; }

	string Vendor { get; }
}
