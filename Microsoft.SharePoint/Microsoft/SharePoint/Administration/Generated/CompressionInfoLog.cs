using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200013B RID: 315
	internal class CompressionInfoLog : BaseSlapiEvent
	{
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0009635C File Offset: 0x0009455C
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x00096364 File Offset: 0x00094564
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerName { get; private set; }

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0009636D File Offset: 0x0009456D
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x00096375 File Offset: 0x00094575
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0009637E File Offset: 0x0009457E
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x00096386 File Offset: 0x00094586
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileExtension { get; private set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0009638F File Offset: 0x0009458F
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00096397 File Offset: 0x00094597
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalUncompressedSize { get; private set; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x000963A0 File Offset: 0x000945A0
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x000963A8 File Offset: 0x000945A8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalCompressedSize { get; private set; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x000963B1 File Offset: 0x000945B1
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x000963B9 File Offset: 0x000945B9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CompressionType { get; private set; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x000963C2 File Offset: 0x000945C2
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x000963CA File Offset: 0x000945CA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CompressionLevel { get; private set; }

		// Token: 0x06001042 RID: 4162 RVA: 0x000963D4 File Offset: 0x000945D4
		public CompressionInfoLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ServerName", out obj))
			{
				this.ServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileExtension", out obj))
			{
				this.FileExtension = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TotalUncompressedSize", out obj) && obj is long)
			{
				this.TotalUncompressedSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalCompressedSize", out obj) && obj is long)
			{
				this.TotalCompressedSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CompressionType", out obj))
			{
				this.CompressionType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CompressionLevel", out obj) && obj is int)
			{
				this.CompressionLevel = (int)obj;
			}
		}
	}
}
