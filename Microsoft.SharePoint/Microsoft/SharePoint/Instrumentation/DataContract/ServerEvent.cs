using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BAA RID: 7082
	[DataContract(Name = "S", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class ServerEvent : Event
	{
		// Token: 0x1700561A RID: 22042
		// (get) Token: 0x0601199E RID: 72094 RVA: 0x006D2FE9 File Offset: 0x006D11E9
		// (set) Token: 0x0601199F RID: 72095 RVA: 0x006D2FF1 File Offset: 0x006D11F1
		[DataMember(Name = "CID")]
		public Guid CorrelationId { get; set; }
	}
}
