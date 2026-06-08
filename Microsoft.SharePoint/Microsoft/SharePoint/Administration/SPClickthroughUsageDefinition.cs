using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC9 RID: 3017
	[Guid("09DC251C-3DE6-4dc1-8337-63EF20350089")]
	[Obsolete("Query click through collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPClickthroughUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600801C RID: 32796 RVA: 0x003A0AFA File Offset: 0x0039ECFA
		public SPClickthroughUsageDefinition()
		{
		}

		// Token: 0x0600801D RID: 32797 RVA: 0x003A0B02 File Offset: 0x0039ED02
		public SPClickthroughUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x17002581 RID: 9601
		// (get) Token: 0x0600801E RID: 32798 RVA: 0x003A0B12 File Offset: 0x0039ED12
		public override string TableName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17002582 RID: 9602
		// (get) Token: 0x0600801F RID: 32799 RVA: 0x003A0B19 File Offset: 0x0039ED19
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002583 RID: 9603
		// (get) Token: 0x06008020 RID: 32800 RVA: 0x003A0B1C File Offset: 0x0039ED1C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17002584 RID: 9604
		// (get) Token: 0x06008021 RID: 32801 RVA: 0x003A0B23 File Offset: 0x0039ED23
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPClickthroughUsageEntry);
			}
		}

		// Token: 0x17002585 RID: 9605
		// (get) Token: 0x06008022 RID: 32802 RVA: 0x003A0B2F File Offset: 0x0039ED2F
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002586 RID: 9606
		// (get) Token: 0x06008023 RID: 32803 RVA: 0x003A0B32 File Offset: 0x0039ED32
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPClickthroughUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002587 RID: 9607
		// (get) Token: 0x06008024 RID: 32804 RVA: 0x003A0B44 File Offset: 0x0039ED44
		public static SPClickthroughUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPClickthroughUsageDefinition>();
			}
		}

		// Token: 0x06008025 RID: 32805 RVA: 0x003A0B4B File Offset: 0x0039ED4B
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x06008026 RID: 32806 RVA: 0x003A0B50 File Offset: 0x0039ED50
		public override object[] ParseLogFileEntry(string line)
		{
			string[] array = line.Split(new char[] { '\t' });
			object[] array2 = new object[SPUsageEntry.CommonColumnCount + 8];
			object[] array3 = base.ParseLogFileCommonEntry(array);
			array3.CopyTo(array2, 0);
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = base.TryGetDateTime(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.DeserializeBase64String(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<bool>(array[commonColumnCount++], new SPUsageProvider.TryParse<bool>(bool.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<long>(array[commonColumnCount++], new SPUsageProvider.TryParse<long>(long.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<byte>(array[commonColumnCount++], new SPUsageProvider.TryParse<byte>(byte.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			return array2;
		}

		// Token: 0x06008027 RID: 32807 RVA: 0x003A0D23 File Offset: 0x0039EF23
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPClickthroughUsageEntry(value);
		}

		// Token: 0x02000BCA RID: 3018
		public enum ClickType
		{
			// Token: 0x0400484E RID: 18510
			Search,
			// Token: 0x0400484F RID: 18511
			PageView,
			// Token: 0x04004850 RID: 18512
			Custom
		}
	}
}
