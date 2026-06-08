using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D6 RID: 1238
	[DebuggerStepThrough]
	[DataContract(Name = "GetSubscriptionResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetSubscriptionResponse : Response
	{
		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x001F6CAD File Offset: 0x001F4EAD
		// (set) Token: 0x06003239 RID: 12857 RVA: 0x001F6CB5 File Offset: 0x001F4EB5
		[DataMember]
		public Subscription ReturnValue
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

		// Token: 0x040022A9 RID: 8873
		private Subscription ReturnValueField;
	}
}
