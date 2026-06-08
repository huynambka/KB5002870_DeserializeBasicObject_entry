using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ResetUserPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ResetUserPasswordRequest : Request
{
	private bool? ForceChangePasswordField;

	private bool? ForceChangePasswordOnlyField;

	private string NewPasswordField;

	private Guid ObjectIdField;

	[DataMember]
	public bool? ForceChangePassword
	{
		get
		{
			return ForceChangePasswordField;
		}
		set
		{
			ForceChangePasswordField = value;
		}
	}

	[DataMember]
	public bool? ForceChangePasswordOnly
	{
		get
		{
			return ForceChangePasswordOnlyField;
		}
		set
		{
			ForceChangePasswordOnlyField = value;
		}
	}

	[DataMember]
	public string NewPassword
	{
		get
		{
			return NewPasswordField;
		}
		set
		{
			NewPasswordField = value;
		}
	}

	[DataMember]
	public Guid ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}
}
