using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B2 RID: 1202
	[DebuggerStepThrough]
	[DataContract(Name = "ListUsersByStrongAuthenticationResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListUsersByStrongAuthenticationResponse : Response
	{
		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x060031AA RID: 12714 RVA: 0x001F6808 File Offset: 0x001F4A08
		// (set) Token: 0x060031AB RID: 12715 RVA: 0x001F6810 File Offset: 0x001F4A10
		[DataMember]
		public ListUserResults ReturnValue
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

		// Token: 0x04002274 RID: 8820
		private ListUserResults ReturnValueField;
	}
}
