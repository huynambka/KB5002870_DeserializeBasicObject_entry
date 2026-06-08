using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E0 RID: 992
	[DataContract(Name = "RemoveKeyGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class RemoveKeyGroupRequest : Request
	{
		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x001F4BE3 File Offset: 0x001F2DE3
		// (set) Token: 0x06002E4F RID: 11855 RVA: 0x001F4BEB File Offset: 0x001F2DEB
		[DataMember]
		public Guid KeyGroupId
		{
			get
			{
				return this.KeyGroupIdField;
			}
			set
			{
				this.KeyGroupIdField = value;
			}
		}

		// Token: 0x0400212F RID: 8495
		private Guid KeyGroupIdField;
	}
}
