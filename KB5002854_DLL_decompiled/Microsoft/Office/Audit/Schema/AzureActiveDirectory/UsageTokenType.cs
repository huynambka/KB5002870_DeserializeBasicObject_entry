using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[Flags]
public enum UsageTokenType
{
	None = 0,
	AuthCode = 1,
	IdToken = 2,
	Jwt = 4,
	Password = 8,
	RefreshToken = 0x10,
	Saml11 = 0x20,
	Saml20 = 0x40,
	Session = 0x80,
	JwtBearer = 0x100,
	NewGenerationCredentials = 0x200,
	CompactTicket = 0x400,
	OfficeS2SAuthCode = 0x800,
	OrgIdDaToken = 0x1000,
	UserCode = 0x2000
}
