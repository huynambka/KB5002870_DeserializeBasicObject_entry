using System;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ICredentialEntry
{
	Uri GetCredentialManagementUrl(string appId);
}
