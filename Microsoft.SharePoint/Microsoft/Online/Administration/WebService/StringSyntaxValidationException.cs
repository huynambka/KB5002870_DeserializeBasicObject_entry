using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200057D RID: 1405
	[KnownType(typeof(IncorrectPasswordException))]
	[KnownType(typeof(InvalidPasswordContainMemberNameException))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[KnownType(typeof(InvalidPasswordException))]
	[KnownType(typeof(InvalidPasswordWeakException))]
	[DataContract(Name = "StringSyntaxValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class StringSyntaxValidationException : PropertyValidationException
	{
		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x060033B1 RID: 13233 RVA: 0x001F78DE File Offset: 0x001F5ADE
		// (set) Token: 0x060033B2 RID: 13234 RVA: 0x001F78E6 File Offset: 0x001F5AE6
		[DataMember]
		public string RegularExpression
		{
			get
			{
				return this.RegularExpressionField;
			}
			set
			{
				this.RegularExpressionField = value;
			}
		}

		// Token: 0x04002312 RID: 8978
		private string RegularExpressionField;
	}
}
