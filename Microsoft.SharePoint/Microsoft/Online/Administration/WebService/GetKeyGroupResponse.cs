using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200048A RID: 1162
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetKeyGroupResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetKeyGroupResponse : Response
	{
		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x001F6420 File Offset: 0x001F4620
		// (set) Token: 0x06003133 RID: 12595 RVA: 0x001F6428 File Offset: 0x001F4628
		[DataMember]
		public KeyGroup ReturnValue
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

		// Token: 0x0400224C RID: 8780
		private KeyGroup ReturnValueField;
	}
}
