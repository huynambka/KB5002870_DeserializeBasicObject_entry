using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetCompanyDirSyncEnabledRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetCompanyDirSyncEnabledRequest : Request
{
	private bool EnableDirSyncField;

	[DataMember]
	public bool EnableDirSync
	{
		get
		{
			return EnableDirSyncField;
		}
		set
		{
			EnableDirSyncField = value;
		}
	}
}
