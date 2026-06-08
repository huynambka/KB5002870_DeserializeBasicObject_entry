using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "LookupObjectIdByPrincipalNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class LookupObjectIdByPrincipalNameRequest : Request
{
	private IdLookupEntry[] NameListField;

	[DataMember]
	public IdLookupEntry[] NameList
	{
		get
		{
			return NameListField;
		}
		set
		{
			NameListField = value;
		}
	}
}
