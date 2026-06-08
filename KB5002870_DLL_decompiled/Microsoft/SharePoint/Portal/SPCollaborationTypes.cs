using System;

namespace Microsoft.SharePoint.Portal;

[Flags]
internal enum SPCollaborationTypes
{
	None = 0,
	Intranet = 1,
	Extranet = 2,
	Lite = 4,
	PublicForSTenant = 8,
	ExtranetWithShareByLink = 0x10,
	ExtranetWithExistingShareByEmailUserOnly = 0x20
}
