using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[DataContract]
[Flags]
public enum Workload
{
	None = 0,
	[EnumMember]
	Exchange = 1,
	[EnumMember]
	SharePoint = 2,
	[EnumMember]
	Intune = 4,
	[EnumMember]
	OneDriveForBusiness = 8,
	[EnumMember]
	PublicFolder = 0x10,
	[EnumMember]
	SharePointOnPremises = 0x20,
	[EnumMember]
	ExchangeOnPremises = 0x40,
	[EnumMember]
	AuditAlerting = 0x80,
	[EnumMember]
	Skype = 0x100,
	[EnumMember]
	ModernGroup = 0x200
}
