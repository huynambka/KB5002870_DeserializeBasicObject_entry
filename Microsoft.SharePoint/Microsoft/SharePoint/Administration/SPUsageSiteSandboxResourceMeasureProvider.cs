using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C38 RID: 3128
	[Guid("2539AEF4-50F0-47C3-88A1-F43EF718925A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPUsageSiteSandboxResourceMeasureProvider : SPUsageProvider
	{
		// Token: 0x06008652 RID: 34386 RVA: 0x003BC930 File Offset: 0x003BAB30
		public SPUsageSiteSandboxResourceMeasureProvider()
		{
		}

		// Token: 0x06008653 RID: 34387 RVA: 0x003BC938 File Offset: 0x003BAB38
		public SPUsageSiteSandboxResourceMeasureProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170027F1 RID: 10225
		// (get) Token: 0x06008654 RID: 34388 RVA: 0x003BC944 File Offset: 0x003BAB44
		public static SPUsageTableDefinition TableDefinition
		{
			get
			{
				if (SPUsageSiteSandboxResourceMeasureProvider.table == null)
				{
					SPUsageTableDefinition spusageTableDefinition = new SPUsageTableDefinition("SandboxSiteResourceMeasure");
					spusageTableDefinition.AddColumn("SiteId", SqlDbType.UniqueIdentifier);
					spusageTableDefinition.AddColumn("MaxResourceMeasureName", SqlDbType.NVarChar, 256);
					spusageTableDefinition.AddColumn("MaxResourceMeasure", SqlDbType.Float);
					spusageTableDefinition.AddColumn("AvgResourceMeasureName", SqlDbType.NVarChar, 256);
					spusageTableDefinition.AddColumn("AvgResourceMeasure", SqlDbType.Float);
					Interlocked.CompareExchange<SPUsageTableDefinition>(ref SPUsageSiteSandboxResourceMeasureProvider.table, spusageTableDefinition, null);
				}
				return SPUsageSiteSandboxResourceMeasureProvider.table;
			}
		}

		// Token: 0x170027F2 RID: 10226
		// (get) Token: 0x06008655 RID: 34389 RVA: 0x003BC9BE File Offset: 0x003BABBE
		public override string TableName
		{
			get
			{
				return SPUsageSiteSandboxResourceMeasureProvider.TableDefinition.Name;
			}
		}

		// Token: 0x170027F3 RID: 10227
		// (get) Token: 0x06008656 RID: 34390 RVA: 0x003BC9CC File Offset: 0x003BABCC
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					List<SPColumnDefinition> list = new List<SPColumnDefinition>();
					SPUsageTableDefinition tableDefinition = SPUsageSiteSandboxResourceMeasureProvider.TableDefinition;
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

		// Token: 0x170027F4 RID: 10228
		// (get) Token: 0x06008657 RID: 34391 RVA: 0x003BCA80 File Offset: 0x003BAC80
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPUsageSiteSandboxResourceMeasureEntry);
			}
		}

		// Token: 0x170027F5 RID: 10229
		// (get) Token: 0x06008658 RID: 34392 RVA: 0x003BCA8C File Offset: 0x003BAC8C
		public override string Description
		{
			get
			{
				return SPResource.GetString("SiteSandboxResourceMeasureProviderDescription", new object[0]);
			}
		}

		// Token: 0x06008659 RID: 34393 RVA: 0x003BCA9E File Offset: 0x003BAC9E
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPUsageSiteSandboxResourceMeasureEntry(value);
		}

		// Token: 0x04004BA0 RID: 19360
		internal const string NameOfTable = "SandboxSiteResourceMeasure";

		// Token: 0x04004BA1 RID: 19361
		internal const string SiteIdColumnName = "SiteId";

		// Token: 0x04004BA2 RID: 19362
		internal const string MaxResourceMeasureNameColumnName = "MaxResourceMeasureName";

		// Token: 0x04004BA3 RID: 19363
		internal const string MaxResourceMeasureColumnName = "MaxResourceMeasure";

		// Token: 0x04004BA4 RID: 19364
		internal const string AvgResourceMeasureNameColumnName = "AvgResourceMeasureName";

		// Token: 0x04004BA5 RID: 19365
		internal const string AvgResourceMeasureColumnName = "AvgResourceMeasure";

		// Token: 0x04004BA6 RID: 19366
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x04004BA7 RID: 19367
		private static SPUsageTableDefinition table;
	}
}
