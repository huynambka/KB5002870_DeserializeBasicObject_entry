using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "AppTileSizeHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal enum AppTileSizeHybrid
{
	[EnumMember]
	Small = 1,
	[EnumMember]
	Medium = 2,
	[EnumMember]
	Wide = 4
}
