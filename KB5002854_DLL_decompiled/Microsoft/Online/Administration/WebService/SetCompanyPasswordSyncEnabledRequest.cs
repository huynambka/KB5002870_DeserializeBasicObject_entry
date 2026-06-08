using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetCompanyPasswordSyncEnabledRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetCompanyPasswordSyncEnabledRequest : Request
{
	private bool EnablePasswordSyncField;

	[DataMember]
	public bool EnablePasswordSync
	{
		get
		{
			return EnablePasswordSyncField;
		}
		set
		{
			EnablePasswordSyncField = value;
		}
	}
}
