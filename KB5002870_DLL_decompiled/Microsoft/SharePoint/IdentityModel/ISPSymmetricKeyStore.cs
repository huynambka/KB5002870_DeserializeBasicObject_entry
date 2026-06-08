using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.IdentityModel;

internal interface ISPSymmetricKeyStore
{
	byte[] GetKeyForHashedProofToken(IDictionary<string, string> header, IDictionary<string, string> payload);

	byte[] GetSPSiteKey(Guid siteId);
}
