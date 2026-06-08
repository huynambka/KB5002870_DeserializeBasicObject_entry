using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200057E RID: 1406
	[DebuggerStepThrough]
	[KnownType(typeof(InvalidPasswordContainMemberNameException))]
	[KnownType(typeof(IncorrectPasswordException))]
	[KnownType(typeof(InvalidPasswordWeakException))]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "InvalidPasswordException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class InvalidPasswordException : StringSyntaxValidationException
	{
	}
}
