using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BAD RID: 2989
	[Guid("045B216C-CD91-45a7-9D53-9E546B898B80")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAnalyticsUsageDefinition : SPUsageProvider
	{
		// Token: 0x06007E94 RID: 32404 RVA: 0x0039B90A File Offset: 0x00399B0A
		public SPAnalyticsUsageDefinition()
		{
		}

		// Token: 0x06007E95 RID: 32405 RVA: 0x0039B912 File Offset: 0x00399B12
		public SPAnalyticsUsageDefinition(SPFarm spFarm)
			: base(spFarm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x170024DE RID: 9438
		// (get) Token: 0x06007E96 RID: 32406 RVA: 0x0039B922 File Offset: 0x00399B22
		public override string TableName
		{
			get
			{
				return "AnalyticsUsage";
			}
		}

		// Token: 0x170024DF RID: 9439
		// (get) Token: 0x06007E97 RID: 32407 RVA: 0x0039B929 File Offset: 0x00399B29
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170024E0 RID: 9440
		// (get) Token: 0x06007E98 RID: 32408 RVA: 0x0039B92C File Offset: 0x00399B2C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170024E1 RID: 9441
		// (get) Token: 0x06007E99 RID: 32409 RVA: 0x0039B92F File Offset: 0x00399B2F
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPAnalyticsUsageEntry);
			}
		}

		// Token: 0x170024E2 RID: 9442
		// (get) Token: 0x06007E9A RID: 32410 RVA: 0x0039B93B File Offset: 0x00399B3B
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAnalyticsUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170024E3 RID: 9443
		// (get) Token: 0x06007E9B RID: 32411 RVA: 0x0039B94D File Offset: 0x00399B4D
		public static SPAnalyticsUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPAnalyticsUsageDefinition>();
			}
		}

		// Token: 0x06007E9C RID: 32412 RVA: 0x0039B954 File Offset: 0x00399B54
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x06007E9D RID: 32413 RVA: 0x0039B958 File Offset: 0x00399B58
		public override object[] ParseLogFileEntry(string line)
		{
			string[] array = line.Split(new char[] { '\t' });
			object[] array2 = new object[SPUsageEntry.CommonColumnCount + 9];
			object[] array3 = base.ParseLogFileCommonEntry(array);
			array3.CopyTo(array2, 0);
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			return array2;
		}

		// Token: 0x06007E9E RID: 32414 RVA: 0x0039BA8E File Offset: 0x00399C8E
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPAnalyticsUsageEntry(value);
		}

		// Token: 0x0400478E RID: 18318
		private const string ProviderName = "AnalyticsUsage";
	}
}
