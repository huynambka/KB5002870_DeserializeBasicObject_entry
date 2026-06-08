using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveUserByUpnRequest : Request
{
	private bool? RemoveFromRecycleBinField;

	private string UserPrincipalNameField;

	[DataMember]
	public bool? RemoveFromRecycleBin
	{
		get
		{
			return RemoveFromRecycleBinField;
		}
		set
		{
			RemoveFromRecycleBinField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}
}
