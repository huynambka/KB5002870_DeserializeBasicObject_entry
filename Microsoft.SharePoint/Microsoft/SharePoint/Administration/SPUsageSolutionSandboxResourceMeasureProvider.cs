using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C3D RID: 3133
	[Guid("D807DDE5-AB28-4607-B40F-5A30B960706B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPUsageSolutionSandboxResourceMeasureProvider : SPUsageProvider
	{
		// Token: 0x060086A9 RID: 34473 RVA: 0x003BEE0C File Offset: 0x003BD00C
		public SPUsageSolutionSandboxResourceMeasureProvider()
		{
		}

		// Token: 0x060086AA RID: 34474 RVA: 0x003BEE14 File Offset: 0x003BD014
		public SPUsageSolutionSandboxResourceMeasureProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002809 RID: 10249
		// (get) Token: 0x060086AB RID: 34475 RVA: 0x003BEE20 File Offset: 0x003BD020
		public static SPUsageTableDefinition TableDefinition
		{
			get
			{
				if (SPUsageSolutionSandboxResourceMeasureProvider.table == null)
				{
					SPUsageTableDefinition spusageTableDefinition = new SPUsageTableDefinition("SandboxSolutionResourceMeasure");
					spusageTableDefinition.AddColumn("SiteId", SqlDbType.UniqueIdentifier);
					spusageTableDefinition.AddColumn("SolutionId", SqlDbType.UniqueIdentifier);
					spusageTableDefinition.AddColumn("MaxResourceMeasureName", SqlDbType.NVarChar, 256);
					spusageTableDefinition.AddColumn("MaxResourceMeasure", SqlDbType.Float);
					spusageTableDefinition.AddColumn("RecentInvocationCount", SqlDbType.Int);
					spusageTableDefinition.AddColumn("OnActivation", SqlDbType.Bit);
					Interlocked.CompareExchange<SPUsageTableDefinition>(ref SPUsageSolutionSandboxResourceMeasureProvider.table, spusageTableDefinition, null);
				}
				return SPUsageSolutionSandboxResourceMeasureProvider.table;
			}
		}

		// Token: 0x1700280A RID: 10250
		// (get) Token: 0x060086AC RID: 34476 RVA: 0x003BEEA1 File Offset: 0x003BD0A1
		public override string TableName
		{
			get
			{
				return SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition.Name;
			}
		}

		// Token: 0x1700280B RID: 10251
		// (get) Token: 0x060086AD RID: 34477 RVA: 0x003BEEB0 File Offset: 0x003BD0B0
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					List<SPColumnDefinition> list = new List<SPColumnDefinition>();
					SPUsageTableDefinition tableDefinition = SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition;
					foreach (object obj in tableDefinition)
					{
						SPUsageColumnDefinition spusageColumnDefinition = (SPUsageColumnDefinition)obj;
						if (-1 != spusageColumnDefinition.Length)
						{
							list.Add(new SPColumnDefinition(spusageColumnDefinition.Name, spusageColumnDefinition.Type, spusageColumnDefinition.Length));
						}
						else
						{
							list.Add(new SPColumnDefinition(spusageColumnDefinition.Name, spusageColumnDefinition.Type));
						}
					}
					this.m_Columns = list;
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700280C RID: 10252
		// (get) Token: 0x060086AE RID: 34478 RVA: 0x003BEF64 File Offset: 0x003BD164
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPUsageSolutionSandboxResourceMeasureEntry);
			}
		}

		// Token: 0x1700280D RID: 10253
		// (get) Token: 0x060086AF RID: 34479 RVA: 0x003BEF70 File Offset: 0x003BD170
		public override string Description
		{
			get
			{
				return SPResource.GetString("SolutionSandboxResourceMeasureProviderDescription", new object[0]);
			}
		}

		// Token: 0x060086B0 RID: 34480 RVA: 0x003BEF82 File Offset: 0x003BD182
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPUsageSolutionSandboxResourceMeasureEntry(value);
		}

		// Token: 0x04004BB3 RID: 19379
		internal const string NameOfTable = "SandboxSolutionResourceMeasure";

		// Token: 0x04004BB4 RID: 19380
		internal const string SiteIdColumnName = "SiteId";

		// Token: 0x04004BB5 RID: 19381
		internal const string SolutionIdColumnName = "SolutionId";

		// Token: 0x04004BB6 RID: 19382
		internal const string MaxResourceMeasureNameColumnName = "MaxResourceMeasureName";

		// Token: 0x04004BB7 RID: 19383
		internal const string MaxResourceMeasureColumnName = "MaxResourceMeasure";

		// Token: 0x04004BB8 RID: 19384
		internal const string RecentInvocationCountColumnName = "RecentInvocationCount";

		// Token: 0x04004BB9 RID: 19385
		internal const string OnActivationColumnName = "OnActivation";

		// Token: 0x04004BBA RID: 19386
		internal const int MaxResourceMeasureNameLength = 256;

		// Token: 0x04004BBB RID: 19387
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x04004BBC RID: 19388
		private static SPUsageTableDefinition table;
	}
}
