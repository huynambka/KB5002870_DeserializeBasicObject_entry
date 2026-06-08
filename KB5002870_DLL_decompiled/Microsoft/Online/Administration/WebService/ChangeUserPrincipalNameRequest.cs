using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ChangeUserPrincipalNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ChangeUserPrincipalNameRequest : Request
{
	private string ImmutableIdField;

	private string NewPasswordField;

	private string NewUserPrincipalNameField;

	private Guid ObjectIdField;

	[DataMember]
	public string ImmutableId
	{
		get
		{
			return ImmutableIdField;
		}
		set
		{
			ImmutableIdField = value;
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
