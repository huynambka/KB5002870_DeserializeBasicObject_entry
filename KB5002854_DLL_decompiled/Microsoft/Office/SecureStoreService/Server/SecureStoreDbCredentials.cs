using System;
using System.Collections.Generic;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
internal class SecureStoreDbCredentials
{
	private IList<SecureStoreServiceClaim> claims;

	private SerializableSecureStoreCredentialCollection credentials;

	public IList<SecureStoreServiceClaim> Claims => claims;

	public SerializableSecureStoreCredentialCollection Credentials => credentials;

	public SecureStoreDbCredentials(IList<SecureStoreServiceClaim> claims, SerializableSecureStoreCredentialCollection credentials)
	{
		if (credentials == null)
		{
			throw new ArgumentNullException("credentials");
		}
		this.claims = claims;
		this.credentials = credentials;
	}
}
