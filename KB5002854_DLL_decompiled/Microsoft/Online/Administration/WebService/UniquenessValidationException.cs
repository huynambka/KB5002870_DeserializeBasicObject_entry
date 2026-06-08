using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "UniquenessValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UniquenessValidationException : PropertyValidationException
{
	private string[] ConflictingValuesField;

	[DataMember]
	public string[] ConflictingValues
	{
		get
		{
			return ConflictingValuesField;
		}
		set
		{
			ConflictingValuesField = value;
		}
	}
}
