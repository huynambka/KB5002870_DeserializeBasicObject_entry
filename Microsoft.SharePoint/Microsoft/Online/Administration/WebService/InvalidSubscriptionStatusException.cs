using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200055D RID: 1373
	[DataContract(Name = "InvalidSubscriptionStatusException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class InvalidSubscriptionStatusException : InvalidUserLicenseException
	{
		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x0600335F RID: 13151 RVA: 0x001F7635 File Offset: 0x001F5835
		// (set) Token: 0x06003360 RID: 13152 RVA: 0x001F763D File Offset: 0x001F583D
		[DataMember]
		public SubscriptionStatus? SubscriptionStatus
		{
			get
			{
				return this.SubscriptionStatusField;
			}
			set
			{
				this.SubscriptionStatusField = value;
			}
		}

		// Token: 0x040022F9 RID: 8953
		private SubscriptionStatus? SubscriptionStatusField;
	}
}
