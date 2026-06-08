using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ActivateUserResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ActivateUserResult : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string NewPasswordField;

	private bool PasswordResetSkippedField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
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
	public bool PasswordResetSkipped
	{
		get
		{
			return PasswordResetSkippedField;
		}
		set
		{
			PasswordResetSkippedField = value;
		}
	}
}
