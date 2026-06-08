using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C1 RID: 1217
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "LookupObjectNameByIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class LookupObjectNameByIdResponse : Response
	{
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060031D7 RID: 12759 RVA: 0x001F697F File Offset: 0x001F4B7F
		// (set) Token: 0x060031D8 RID: 12760 RVA: 0x001F6987 File Offset: 0x001F4B87
		[DataMember]
		public NameLookupResult[] ReturnValue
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

		// Token: 0x04002283 RID: 8835
		private NameLookupResult[] ReturnValueField;
	}
}
