using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D7 RID: 1239
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListSubscriptionsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListSubscriptionsResponse : Response
	{
		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x001F6CC6 File Offset: 0x001F4EC6
		// (set) Token: 0x0600323C RID: 12860 RVA: 0x001F6CCE File Offset: 0x001F4ECE
		[DataMember]
		public Subscription[] ReturnValue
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

		// Token: 0x040022AA RID: 8874
		private Subscription[] ReturnValueField;
	}
}
