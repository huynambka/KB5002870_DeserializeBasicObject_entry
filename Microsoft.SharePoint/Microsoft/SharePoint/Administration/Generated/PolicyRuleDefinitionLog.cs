using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000127 RID: 295
	internal class PolicyRuleDefinitionLog : BaseSlapiEvent
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00093164 File Offset: 0x00091364
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x0009316C File Offset: 0x0009136C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyDefinitionId { get; private set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00093175 File Offset: 0x00091375
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x0009317D File Offset: 0x0009137D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PolicyRuleDefinitionId { get; private set; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00093186 File Offset: 0x00091386
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x0009318E File Offset: 0x0009138E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00093197 File Offset: 0x00091397
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x0009319F File Offset: 0x0009139F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WorkLoad { get; private set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x000931A8 File Offset: 0x000913A8
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x000931B0 File Offset: 0x000913B0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Mode { get; private set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x000931B9 File Offset: 0x000913B9
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x000931C1 File Offset: 0x000913C1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid Version { get; private set; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x000931CA File Offset: 0x000913CA
		// (set) Token: 0x06000E67 RID: 3687 RVA: 0x000931D2 File Offset: 0x000913D2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Enabled { get; private set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000931DB File Offset: 0x000913DB
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x000931E3 File Offset: 0x000913E3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Scenario { get; private set; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x000931EC File Offset: 0x000913EC
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x000931F4 File Offset: 0x000913F4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CreatedDateTime { get; private set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x000931FD File Offset: 0x000913FD
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00093205 File Offset: 0x00091405
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime ChangedDateTime { get; private set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x0009320E File Offset: 0x0009140E
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x00093216 File Offset: 0x00091416
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Comment { get; private set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x0009321F File Offset: 0x0009141F
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x00093227 File Offset: 0x00091427
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CreatedBy { get; private set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00093230 File Offset: 0x00091430
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x00093238 File Offset: 0x00091438
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LastModifiedBy { get; private set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00093241 File Offset: 0x00091441
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x00093249 File Offset: 0x00091449
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Priority { get; private set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00093252 File Offset: 0x00091452
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x0009325A File Offset: 0x0009145A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ruleBlob { get; private set; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00093263 File Offset: 0x00091463
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x0009326B File Offset: 0x0009146B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Source { get; private set; }

		// Token: 0x06000E7A RID: 3706 RVA: 0x00093274 File Offset: 0x00091474
		public PolicyRuleDefinitionLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PolicyDefinitionId", out obj) && obj is Guid)
			{
				this.PolicyDefinitionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PolicyRuleDefinitionId", out obj) && obj is Guid)
			{
				this.PolicyRuleDefinitionId = (Guid)obj;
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
			if (entry.CustomProperties.TryGetValue("ruleBlob", out obj))
			{
				this.ruleBlob = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Source", out obj) && obj is int)
			{
				this.Source = (int)obj;
			}
		}
	}
}
