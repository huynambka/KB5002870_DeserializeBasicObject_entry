using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000420 RID: 1056
	[DataContract(Name = "RetryUserProvisioningRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RetryUserProvisioningRequest : Request
	{
		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x001F5652 File Offset: 0x001F3852
		// (set) Token: 0x06002F8D RID: 12173 RVA: 0x001F565A File Offset: 0x001F385A
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x040021AE RID: 8622
		private Guid ObjectIdField;
	}
}
