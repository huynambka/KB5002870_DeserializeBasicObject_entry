using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetApplicationDataRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetApplicationDataRequest : Request
{
	private string ApplicationKeyField;

	[DataMember]
	public string ApplicationKey
	{
		get
		{
			return ApplicationKeyField;
		}
		set
		{
			ApplicationKeyField = value;
		}
	}
}
