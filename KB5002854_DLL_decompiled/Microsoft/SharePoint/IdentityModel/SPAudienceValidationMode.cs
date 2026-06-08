using System;

namespace Microsoft.SharePoint.IdentityModel;

[Flags]
internal enum SPAudienceValidationMode
{
	None = 0,
	AbsoluteUri = 1,
	RelativeUri = 2,
	ProofTokenLogin = 4,
	AbsoluteUriWithTenantId = 8,
	GuidAppId = 0x10
}
