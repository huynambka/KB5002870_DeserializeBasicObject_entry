using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000102 RID: 258
	internal class SpoSignalToOls : BaseSlapiEvent
	{
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0008C6F4 File Offset: 0x0008A8F4
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0008C6FC File Offset: 0x0008A8FC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid OlsCorrelationId { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0008C705 File Offset: 0x0008A905
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0008C70D File Offset: 0x0008A90D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SignalActionType { get; private set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0008C716 File Offset: 0x0008A916
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x0008C71E File Offset: 0x0008A91E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SignalSuccessfullySent { get; private set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0008C727 File Offset: 0x0008A927
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x0008C72F File Offset: 0x0008A92F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AppTokenDispatchTime { get; private set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0008C738 File Offset: 0x0008A938
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0008C740 File Offset: 0x0008A940
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double SignalConversionTime { get; private set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0008C749 File Offset: 0x0008A949
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0008C751 File Offset: 0x0008A951
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AppTokenWaitTime { get; private set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0008C75A File Offset: 0x0008A95A
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0008C762 File Offset: 0x0008A962
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double MintTokenCreationTime { get; private set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0008C76B File Offset: 0x0008A96B
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x0008C773 File Offset: 0x0008A973
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double PostTime { get; private set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x0008C77C File Offset: 0x0008A97C
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x0008C784 File Offset: 0x0008A984
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double TotalTime { get; private set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0008C78D File Offset: 0x0008A98D
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x0008C795 File Offset: 0x0008A995
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfAttempts { get; private set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0008C79E File Offset: 0x0008A99E
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0008C7A6 File Offset: 0x0008A9A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorCode { get; private set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x0008C7AF File Offset: 0x0008A9AF
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x0008C7B7 File Offset: 0x0008A9B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool LogicalIdConstructedInSpo { get; private set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0008C7C0 File Offset: 0x0008A9C0
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x0008C7C8 File Offset: 0x0008A9C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TokenReadFromCache { get; private set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0008C7D1 File Offset: 0x0008A9D1
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x0008C7D9 File Offset: 0x0008A9D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HttpStatusCode { get; private set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0008C7E2 File Offset: 0x0008A9E2
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x0008C7EA File Offset: 0x0008A9EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string OlsServerName { get; private set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0008C7F3 File Offset: 0x0008A9F3
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x0008C7FB File Offset: 0x0008A9FB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantId { get; private set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0008C804 File Offset: 0x0008AA04
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0008C80C File Offset: 0x0008AA0C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double ActionToBatchTime { get; private set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0008C815 File Offset: 0x0008AA15
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x0008C81D File Offset: 0x0008AA1D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double BatchToSignalTime { get; private set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0008C826 File Offset: 0x0008AA26
		// (set) Token: 0x06000A86 RID: 2694 RVA: 0x0008C82E File Offset: 0x0008AA2E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double TotalTimeUserView { get; private set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0008C837 File Offset: 0x0008AA37
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x0008C83F File Offset: 0x0008AA3F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0008C848 File Offset: 0x0008AA48
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x0008C850 File Offset: 0x0008AA50
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EntitySet { get; private set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0008C859 File Offset: 0x0008AA59
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0008C861 File Offset: 0x0008AA61
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ActorId { get; private set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0008C86A File Offset: 0x0008AA6A
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x0008C872 File Offset: 0x0008AA72
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x0008C87B File Offset: 0x0008AA7B
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x0008C883 File Offset: 0x0008AA83
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ListId { get; private set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0008C88C File Offset: 0x0008AA8C
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0008C894 File Offset: 0x0008AA94
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x0008C89D File Offset: 0x0008AA9D
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x0008C8A5 File Offset: 0x0008AAA5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UniqueId { get; private set; }

		// Token: 0x06000A95 RID: 2709 RVA: 0x0008C8B0 File Offset: 0x0008AAB0
		public SpoSignalToOls(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("OlsCorrelationId", out obj) && obj is Guid)
			{
				this.OlsCorrelationId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SignalActionType", out obj))
			{
				this.SignalActionType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SignalSuccessfullySent", out obj) && obj is bool)
			{
				this.SignalSuccessfullySent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("AppTokenDispatchTime", out obj) && obj is double)
			{
				this.AppTokenDispatchTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("SignalConversionTime", out obj) && obj is double)
			{
				this.SignalConversionTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AppTokenWaitTime", out obj) && obj is double)
			{
				this.AppTokenWaitTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("MintTokenCreationTime", out obj) && obj is double)
			{
				this.MintTokenCreationTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("PostTime", out obj) && obj is double)
			{
				this.PostTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalTime", out obj) && obj is double)
			{
				this.TotalTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfAttempts", out obj) && obj is int)
			{
				this.NumberOfAttempts = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ErrorCode", out obj))
			{
				this.ErrorCode = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LogicalIdConstructedInSpo", out obj) && obj is bool)
			{
				this.LogicalIdConstructedInSpo = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TokenReadFromCache", out obj) && obj is bool)
			{
				this.TokenReadFromCache = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("HttpStatusCode", out obj))
			{
				this.HttpStatusCode = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("OlsServerName", out obj))
			{
				this.OlsServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj))
			{
				this.TenantId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ActionToBatchTime", out obj) && obj is double)
			{
				this.ActionToBatchTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("BatchToSignalTime", out obj) && obj is double)
			{
				this.BatchToSignalTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalTimeUserView", out obj) && obj is double)
			{
				this.TotalTimeUserView = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj))
			{
				this.SiteId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EntitySet", out obj))
			{
				this.EntitySet = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ActorId", out obj))
			{
				this.ActorId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ListId", out obj))
			{
				this.ListId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj))
			{
				this.WebId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UniqueId", out obj))
			{
				this.UniqueId = obj as string;
			}
		}
	}
}
