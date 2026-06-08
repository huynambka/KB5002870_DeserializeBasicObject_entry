using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000122 RID: 290
	internal class EDiscoveryHoldSnapshotLog : BaseSlapiEvent
	{
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x000926A4 File Offset: 0x000908A4
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x000926AC File Offset: 0x000908AC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EDiscoverySiteId { get; private set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x000926B5 File Offset: 0x000908B5
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x000926BD File Offset: 0x000908BD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid CaseId { get; private set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x000926C6 File Offset: 0x000908C6
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x000926CE File Offset: 0x000908CE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ContainerType { get; private set; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x000926D7 File Offset: 0x000908D7
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x000926DF File Offset: 0x000908DF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid HoldId { get; private set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x000926E8 File Offset: 0x000908E8
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x000926F0 File Offset: 0x000908F0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SourceType { get; private set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x000926F9 File Offset: 0x000908F9
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x00092701 File Offset: 0x00090901
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SourceId { get; private set; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0009270A File Offset: 0x0009090A
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x00092712 File Offset: 0x00090912
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0009271B File Offset: 0x0009091B
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00092723 File Offset: 0x00090923
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid WebId { get; private set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0009272C File Offset: 0x0009092C
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x00092734 File Offset: 0x00090934
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string ExchangeDN { get; private set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0009273D File Offset: 0x0009093D
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00092745 File Offset: 0x00090945
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int HoldStatus { get; private set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0009274E File Offset: 0x0009094E
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x00092756 File Offset: 0x00090956
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Email { get; private set; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0009275F File Offset: 0x0009095F
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x00092767 File Offset: 0x00090967
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ExchangeGuid { get; private set; }

		// Token: 0x06000E0D RID: 3597 RVA: 0x00092770 File Offset: 0x00090970
		public EDiscoveryHoldSnapshotLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EDiscoverySiteId", out obj) && obj is Guid)
			{
				this.EDiscoverySiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("CaseId", out obj) && obj is Guid)
			{
				this.CaseId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ContainerType", out obj) && obj is int)
			{
				this.ContainerType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("HoldId", out obj) && obj is Guid)
			{
				this.HoldId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SourceType", out obj) && obj is int)
			{
				this.SourceType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SourceId", out obj) && obj is int)
			{
				this.SourceId = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj) && obj is Guid)
			{
				this.WebId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ExchangeDN", out obj))
			{
				this.ExchangeDN = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HoldStatus", out obj) && obj is int)
			{
				this.HoldStatus = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Email", out obj))
			{
				this.Email = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ExchangeGuid", out obj) && obj is Guid)
			{
				this.ExchangeGuid = (Guid)obj;
			}
		}
	}
}
