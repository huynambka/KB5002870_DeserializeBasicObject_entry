using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E0 RID: 1248
	[DataContract(Name = "GetPasswordPolicyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class GetPasswordPolicyResponse : Response
	{
		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x001F6DA7 File Offset: 0x001F4FA7
		// (set) Token: 0x06003257 RID: 12887 RVA: 0x001F6DAF File Offset: 0x001F4FAF
		[DataMember]
		public PasswordPolicy ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x040022B3 RID: 8883
		private PasswordPolicy ReturnValueField;
	}
}
