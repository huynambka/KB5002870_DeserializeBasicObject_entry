using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.DirectoryServices;

[DataContract(Name = "DirSyncDeletionPreventionType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.DirectoryServices")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum DirSyncDeletionPreventionType
{
	[EnumMember]
	Disabled,
	[EnumMember]
	EnabledForCount,
	[EnumMember]
	EnabledForPercentage
}
