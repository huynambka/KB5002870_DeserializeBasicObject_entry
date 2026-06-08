using System;
using System.Security;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ISecureStoreCredential : IDisposable
{
	SecureString Credential { get; }

	SecureStoreCredentialType CredentialType { get; }
}
