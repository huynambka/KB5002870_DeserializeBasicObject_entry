using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000126 RID: 294
	internal class PolicyDefinitionLog : BaseSlapiEvent
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00092DE8 File Offset: 0x00090FE8
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x00092DF0 File Offset: 0x00090FF0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyDefinitionId { get; private set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00092DF9 File Offset: 0x00090FF9
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x00092E01 File Offset: 0x00091001
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00092E0A File Offset: 0x0009100A
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x00092E12 File Offset: 0x00091012
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WorkLoad { get; private set; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x00092E1B File Offset: 0x0009101B
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x00092E23 File Offset: 0x00091023
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Mode { get; private set; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00092E2C File Offset: 0x0009102C
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x00092E34 File Offset: 0x00091034
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid Version { get; private set; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00092E3D File Offset: 0x0009103D
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x00092E45 File Offset: 0x00091045
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Enabled { get; private set; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00092E4E File Offset: 0x0009104E
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x00092E56 File Offset: 0x00091056
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Scenario { get; private set; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00092E5F File Offset: 0x0009105F
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00092E67 File Offset: 0x00091067
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CreatedDateTime { get; private set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00092E70 File Offset: 0x00091070
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00092E78 File Offset: 0x00091078
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime ChangedDateTime { get; private set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00092E81 File Offset: 0x00091081
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00092E89 File Offset: 0x00091089
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Comment { get; private set; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00092E92 File Offset: 0x00091092
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00092E9A File Offset: 0x0009109A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CreatedBy { get; private set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00092EA3 File Offset: 0x000910A3
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x00092EAB File Offset: 0x000910AB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LastModifiedBy { get; private set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00092EB4 File Offset: 0x000910B4
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x00092EBC File Offset: 0x000910BC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Priority { get; private set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00092EC5 File Offset: 0x000910C5
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00092ECD File Offset: 0x000910CD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CanonicalId { get; private set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00092ED6 File Offset: 0x000910D6
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x00092EDE File Offset: 0x000910DE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid DefaultPolicyRuleId { get; private set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x00092EE7 File Offset: 0x000910E7
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x00092EEF File Offset: 0x000910EF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Source { get; private set; }

		// Token: 0x06000E59 RID: 3673 RVA: 0x00092EF8 File Offset: 0x000910F8
		public PolicyDefinitionLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PolicyDefinitionId", out obj) && obj is Guid)
			{
				this.PolicyDefinitionId = (Guid)obj;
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
			if (entry.CustomProperties.TryGetValue("Enabled", out obj) && obj is bool)
			{
				this.Enabled = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("Scenario", out obj) && obj is int)
			{
				this.Scenario = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CreatedDateTime", out obj) && obj is DateTime)
			{
				this.CreatedDateTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ChangedDateTime", out obj) && obj is DateTime)
			{
				this.ChangedDateTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("Comment", out obj))
			{
				this.Comment = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CreatedBy", out obj))
			{
				this.CreatedBy = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LastModifiedBy", out obj))
			{
				this.LastModifiedBy = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Priority", out obj) && obj is int)
			{
				this.Priority = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CanonicalId", out obj))
			{
				this.CanonicalId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DefaultPolicyRuleId", out obj) && obj is Guid)
			{
				this.DefaultPolicyRuleId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Source", out obj) && obj is int)
			{
				this.Source = (int)obj;
			}
		}
	}
}
