using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000103 RID: 259
	internal class AccessAppObject : BaseSlapiEvent
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0008CC74 File Offset: 0x0008AE74
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x0008CC7C File Offset: 0x0008AE7C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0008CC85 File Offset: 0x0008AE85
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0008CC8D File Offset: 0x0008AE8D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ID { get; private set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0008CC96 File Offset: 0x0008AE96
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x0008CC9E File Offset: 0x0008AE9E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Type { get; private set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0008CCA7 File Offset: 0x0008AEA7
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x0008CCAF File Offset: 0x0008AEAF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TypeNumber { get; private set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0008CCB8 File Offset: 0x0008AEB8
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x0008CCC0 File Offset: 0x0008AEC0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Definition { get; private set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0008CCC9 File Offset: 0x0008AEC9
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0008CCD1 File Offset: 0x0008AED1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DescendantCountSerialization { get; private set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0008CCDA File Offset: 0x0008AEDA
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x0008CCE2 File Offset: 0x0008AEE2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ParentID { get; private set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0008CCEB File Offset: 0x0008AEEB
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x0008CCF3 File Offset: 0x0008AEF3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string CreatedBy { get; private set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0008CCFC File Offset: 0x0008AEFC
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0008CD04 File Offset: 0x0008AF04
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string ModifiedBy { get; private set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0008CD0D File Offset: 0x0008AF0D
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x0008CD15 File Offset: 0x0008AF15
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime LastModified { get; private set; }

		// Token: 0x06000AAA RID: 2730 RVA: 0x0008CD20 File Offset: 0x0008AF20
		public AccessAppObject(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ID", out obj) && obj is int)
			{
				this.ID = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Type", out obj))
			{
				this.Type = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TypeNumber", out obj) && obj is int)
			{
				this.TypeNumber = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Definition", out obj))
			{
				this.Definition = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DescendantCountSerialization", out obj))
			{
				this.DescendantCountSerialization = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ParentID", out obj) && obj is int)
			{
				this.ParentID = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CreatedBy", out obj))
			{
				this.CreatedBy = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ModifiedBy", out obj))
			{
				this.ModifiedBy = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LastModified", out obj) && obj is DateTime)
			{
				this.LastModified = (DateTime)obj;
			}
		}
	}
}
