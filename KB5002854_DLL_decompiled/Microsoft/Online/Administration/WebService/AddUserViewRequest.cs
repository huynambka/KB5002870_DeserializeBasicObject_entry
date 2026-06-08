using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddUserViewRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddUserViewRequest : Request
{
	private UserView ViewField;

	[DataMember]
	public UserView View
	{
		get
		{
			return ViewField;
		}
		set
		{
			ViewField = value;
		}
	}
}
