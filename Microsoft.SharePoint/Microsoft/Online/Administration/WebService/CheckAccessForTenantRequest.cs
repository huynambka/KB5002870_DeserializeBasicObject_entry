using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000433 RID: 1075
	[DebuggerStepThrough]
	[DataContract(Name = "CheckAccessForTenantRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class CheckAccessForTenantRequest : Request
	{
		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x001F590A File Offset: 0x001F3B0A
		// (set) Token: 0x06002FE0 RID: 12256 RVA: 0x001F5912 File Offset: 0x001F3B12
		[DataMember]
		public Guid TargetObject
		{
			get
			{
				return this.TargetObjectField;
			}
			set
			{
				this.TargetObjectField = value;
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06002FE1 RID: 12257 RVA: 0x001F591B File Offset: 0x001F3B1B
		// (set) Token: 0x06002FE2 RID: 12258 RVA: 0x001F5923 File Offset: 0x001F3B23
		[DataMember]
		public MsolTask Task
		{
			get
			{
				return this.TaskField;
			}
			set
			{
				this.TaskField = value;
			}
		}

		// Token: 0x040021CE RID: 8654
		private Guid TargetObjectField;

		// Token: 0x040021CF RID: 8655
		private MsolTask TaskField;
	}
}
