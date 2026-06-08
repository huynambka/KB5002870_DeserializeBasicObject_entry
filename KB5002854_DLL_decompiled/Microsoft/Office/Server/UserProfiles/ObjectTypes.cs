using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
public enum ObjectTypes
{
	All = 0x1FFF,
	Anniversary = 4,
	Colleague = 0x40,
	Custom = 0x400,
	DLMembership = 8,
	MultiValueProperty = 2,
	None = 0,
	[Obsolete("This enum value is no longer supported.")]
	OrganizationMembership = 0x1000,
	[Obsolete("This enum value is no longer supported.")]
	OrganizationProfile = 0x800,
	PersonalizationSite = 0x80,
	QuickLink = 0x20,
	SingleValueProperty = 1,
	SiteMembership = 0x10,
	UserProfile = 0x100,
	WebLog = 0x200
}
