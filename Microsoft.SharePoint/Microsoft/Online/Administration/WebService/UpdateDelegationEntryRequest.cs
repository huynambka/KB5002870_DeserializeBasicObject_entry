using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003DE RID: 990
	[DataContract(Name = "UpdateDelegationEntryRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UpdateDelegationEntryRequest : Request
	{
		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x001F4B8F File Offset: 0x001F2D8F
		// (set) Token: 0x06002E45 RID: 11845 RVA: 0x001F4B97 File Offset: 0x001F2D97
		[DataMember]
		public DelegationEntry DelegationEntry
		{
			get
			{
				return this.DelegationEntryField;
			}
			set
			{
				this.DelegationEntryField = value;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x001F4BA0 File Offset: 0x001F2DA0
		// (set) Token: 0x06002E47 RID: 11847 RVA: 0x001F4BA8 File Offset: 0x001F2DA8
		[DataMember]
		public byte[] NewDelegationScope
		{
			get
			{
				return this.NewDelegationScopeField;
			}
			set
			{
				this.NewDelegationScopeField = value;
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x001F4BB1 File Offset: 0x001F2DB1
		// (set) Token: 0x06002E49 RID: 11849 RVA: 0x001F4BB9 File Offset: 0x001F2DB9
		[DataMember]
		public DateTime? NewEndTime
		{
			get
			{
				return this.NewEndTimeField;
			}
			set
			{
				this.NewEndTimeField = value;
			}
		}

		// Token: 0x0400212B RID: 8491
		private DelegationEntry DelegationEntryField;

		// Token: 0x0400212C RID: 8492
		private byte[] NewDelegationScopeField;

		// Token: 0x0400212D RID: 8493
		private DateTime? NewEndTimeField;
	}
}
