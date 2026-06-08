using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RestoreUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RestoreUserByUpnRequest : Request
{
	private bool? AutoReconcileProxyConflictsField;

	private string NewUserPrincipalNameField;

	private string UserPrincipalNameField;

	[DataMember]
	public bool? AutoReconcileProxyConflicts
	{
		get
		{
			return AutoReconcileProxyConflictsField;
		}
		set
		{
			AutoReconcileProxyConflictsField = value;
		}
	}

	[DataMember]
	public string NewUserPrincipalName
	{
		get
		{
			return NewUserPrincipalNameField;
		}
		set
		{
			NewUserPrincipalNameField = value;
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
