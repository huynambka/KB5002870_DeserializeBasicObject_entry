using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "StringSyntaxValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(IncorrectPasswordException))]
[KnownType(typeof(InvalidPasswordContainMemberNameException))]
[KnownType(typeof(InvalidPasswordException))]
[KnownType(typeof(InvalidPasswordWeakException))]
internal class StringSyntaxValidationException : PropertyValidationException
{
	private string RegularExpressionField;

	[DataMember]
	public string RegularExpression
	{
		get
		{
			return RegularExpressionField;
		}
		set
		{
			RegularExpressionField = value;
		}
	}
}
