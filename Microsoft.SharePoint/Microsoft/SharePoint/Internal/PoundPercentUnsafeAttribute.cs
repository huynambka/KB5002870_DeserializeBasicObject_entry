using System;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x02002E2E RID: 11822
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	public sealed class PoundPercentUnsafeAttribute : Attribute
	{
		// Token: 0x0601C96A RID: 117098 RVA: 0x009C1D56 File Offset: 0x009BFF56
		public PoundPercentUnsafeAttribute()
		{
		}

		// Token: 0x0601C96B RID: 117099 RVA: 0x009C1D5E File Offset: 0x009BFF5E
		public PoundPercentUnsafeAttribute(string message)
			: this(message, null)
		{
		}

		// Token: 0x0601C96C RID: 117100 RVA: 0x009C1D68 File Offset: 0x009BFF68
		public PoundPercentUnsafeAttribute(string message, string id)
		{
			this.Message = message;
			this.ID = id;
		}

		// Token: 0x1700947B RID: 38011
		// (get) Token: 0x0601C96D RID: 117101 RVA: 0x009C1D7E File Offset: 0x009BFF7E
		// (set) Token: 0x0601C96E RID: 117102 RVA: 0x009C1D86 File Offset: 0x009BFF86
		public string Message { get; set; }

		// Token: 0x1700947C RID: 38012
		// (get) Token: 0x0601C96F RID: 117103 RVA: 0x009C1D8F File Offset: 0x009BFF8F
		// (set) Token: 0x0601C970 RID: 117104 RVA: 0x009C1D97 File Offset: 0x009BFF97
		public bool AlternateNotImplemented { get; set; }

		// Token: 0x1700947D RID: 38013
		// (get) Token: 0x0601C971 RID: 117105 RVA: 0x009C1DA0 File Offset: 0x009BFFA0
		// (set) Token: 0x0601C972 RID: 117106 RVA: 0x009C1DA8 File Offset: 0x009BFFA8
		public string ID { get; set; }
	}
}
