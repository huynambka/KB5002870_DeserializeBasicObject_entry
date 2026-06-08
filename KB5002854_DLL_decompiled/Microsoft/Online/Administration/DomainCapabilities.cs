using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainCapabilities", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[Flags]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum DomainCapabilities
{
	[EnumMember]
	None = 0,
	[EnumMember]
	Email = 1,
	[EnumMember]
	Sharepoint = 2,
	[EnumMember]
	OfficeCommunicationsOnline = 4,
	[EnumMember]
	SharepointDefault = 8,
	[EnumMember]
	FullRedelegation = 0x10,
	[EnumMember]
	SharePointPublic = 0x80,
	[EnumMember]
	OrgIdAuthentication = 0x100,
	[EnumMember]
	Yammer = 0x200,
	[EnumMember]
	Intune = 0x400,
	[EnumMember]
	All = 0x79F
}
