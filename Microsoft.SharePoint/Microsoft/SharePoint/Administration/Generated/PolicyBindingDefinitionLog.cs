using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000128 RID: 296
	internal class PolicyBindingDefinitionLog : BaseSlapiEvent
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x000934E0 File Offset: 0x000916E0
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000934E8 File Offset: 0x000916E8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyBindingDefinitionId { get; private set; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000934F1 File Offset: 0x000916F1
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x000934F9 File Offset: 0x000916F9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyDefinitionId { get; private set; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00093502 File Offset: 0x00091702
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x0009350A File Offset: 0x0009170A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyRuleDefinitionId { get; private set; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00093513 File Offset: 0x00091713
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x0009351B File Offset: 0x0009171B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyAssociationId { get; private set; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00093524 File Offset: 0x00091724
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x0009352C File Offset: 0x0009172C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00093535 File Offset: 0x00091735
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x0009353D File Offset: 0x0009173D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WorkLoad { get; private set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00093546 File Offset: 0x00091746
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x0009354E File Offset: 0x0009174E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Mode { get; private set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00093557 File Offset: 0x00091757
		// (set) Token: 0x06000E8A RID: 3722 RVA: 0x0009355F File Offset: 0x0009175F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid Version { get; private set; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00093568 File Offset: 0x00091768
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x00093570 File Offset: 0x00091770
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Source { get; private set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00093579 File Offset: 0x00091779
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x00093581 File Offset: 0x00091781
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CreatedDateTime { get; private set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0009358A File Offset: 0x0009178A
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x00093592 File Offset: 0x00091792
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime ChangedDateTime { get; private set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0009359B File Offset: 0x0009179B
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x000935A3 File Offset: 0x000917A3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsExempt { get; private set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x000935AC File Offset: 0x000917AC
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x000935B4 File Offset: 0x000917B4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Scope { get; private set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x000935BD File Offset: 0x000917BD
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x000935C5 File Offset: 0x000917C5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AlternativeScope { get; private set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x000935CE File Offset: 0x000917CE
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x000935D6 File Offset: 0x000917D6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PolicyApplyStatus { get; private set; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x000935DF File Offset: 0x000917DF
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x000935E7 File Offset: 0x000917E7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BindingType { get; private set; }

		// Token: 0x06000E9B RID: 3739 RVA: 0x000935F0 File Offset: 0x000917F0
		public PolicyBindingDefinitionLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PolicyBindingDefinitionId", out obj) && obj is Guid)
			{
				this.PolicyBindingDefinitionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PolicyDefinitionId", out obj) && obj is Guid)
			{
				this.PolicyDefinitionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PolicyRuleDefinitionId", out obj) && obj is Guid)
			{
				this.PolicyRuleDefinitionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PolicyAssociationId", out obj) && obj is Guid)
			{
				this.PolicyAssociationId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WorkLoad", out obj) && obj is int)
			{
				this.WorkLoad = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Mode", out obj) && obj is int)
			{
				this.Mode = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Version", out obj) && obj is Guid)
			{
				this.Version = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Source", out obj) && obj is int)
			{
				this.Source = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CreatedDateTime", out obj) && obj is DateTime)
			{
				this.CreatedDateTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ChangedDateTime", out obj) && obj is DateTime)
			{
				this.ChangedDateTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsExempt", out obj) && obj is bool)
			{
				this.IsExempt = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("Scope", out obj))
			{
				this.Scope = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AlternativeScope", out obj))
			{
				this.AlternativeScope = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PolicyApplyStatus", out obj) && obj is int)
			{
				this.PolicyApplyStatus = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("BindingType", out obj) && obj is int)
			{
				this.BindingType = (int)obj;
			}
		}
	}
}
