using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000443 RID: 1091
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetSubscriptionRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetSubscriptionRequest : Request
	{
		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x001F5B66 File Offset: 0x001F3D66
		// (set) Token: 0x06003028 RID: 12328 RVA: 0x001F5B6E File Offset: 0x001F3D6E
		[DataMember]
		public Guid SubscriptionId
		{
			get
			{
				return this.SubscriptionIdField;
			}
			set
			{
				this.SubscriptionIdField = value;
			}
		}

		// Token: 0x040021EA RID: 8682
		private Guid SubscriptionIdField;
	}
}
