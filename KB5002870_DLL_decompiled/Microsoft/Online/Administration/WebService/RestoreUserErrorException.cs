using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RestoreUserErrorException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RestoreUserErrorException : DataOperationException
{
	private RestoreUserError[] RestoreUserErrorsField;

	[DataMember]
	public RestoreUserError[] RestoreUserErrors
	{
		get
		{
			return RestoreUserErrorsField;
		}
		set
		{
			RestoreUserErrorsField = value;
		}
	}
}
