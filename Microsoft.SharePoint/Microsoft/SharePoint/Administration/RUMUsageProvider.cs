using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE4 RID: 3044
	[Guid("4BB073CA-40B3-40DC-9DD1-1CDF3BBC9AE0")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class RUMUsageProvider : SPUsageProvider
	{
		// Token: 0x060082CF RID: 33487 RVA: 0x003AB040 File Offset: 0x003A9240
		public RUMUsageProvider()
		{
		}

		// Token: 0x060082D0 RID: 33488 RVA: 0x003AB048 File Offset: 0x003A9248
		public RUMUsageProvider(SPFarm spFarm)
			: base(spFarm)
		{
		}

		// Token: 0x170026B6 RID: 9910
		// (get) Token: 0x060082D1 RID: 33489 RVA: 0x003AB051 File Offset: 0x003A9251
		public override string TableName
		{
			get
			{
				return "RUMUsage";
			}
		}

		// Token: 0x170026B7 RID: 9911
		// (get) Token: 0x060082D2 RID: 33490 RVA: 0x003AB058 File Offset: 0x003A9258
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170026B8 RID: 9912
		// (get) Token: 0x060082D3 RID: 33491 RVA: 0x003AB05C File Offset: 0x003A925C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					List<SPColumnDefinition> list = new List<SPColumnDefinition>();
					List<RUMColl> list2 = SPRUMConstants.TsNames[0U];
					for (int i = 0; i < list2.Count; i++)
					{
						list.Add(new SPColumnDefinition(list2[i].name, list2[i].dbType));
					}
					this.m_Columns = list;
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170026B9 RID: 9913
		// (get) Token: 0x060082D4 RID: 33492 RVA: 0x003AB0C4 File Offset: 0x003A92C4
		public override Type UsageEntryType
		{
			get
			{
				return typeof(RUMUsageEntry);
			}
		}

		// Token: 0x170026BA RID: 9914
		// (get) Token: 0x060082D5 RID: 33493 RVA: 0x003AB0D0 File Offset: 0x003A92D0
		public override string Description
		{
			get
			{
				return SPResource.GetString("RUMUsageProviderDescription", new object[0]);
			}
		}

		// Token: 0x170026BB RID: 9915
		// (get) Token: 0x060082D6 RID: 33494 RVA: 0x003AB0E2 File Offset: 0x003A92E2
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("RUMUsageProviderTitle", new object[0]);
			}
		}

		// Token: 0x170026BC RID: 9916
		// (get) Token: 0x060082D7 RID: 33495 RVA: 0x003AB0F4 File Offset: 0x003A92F4
		public static RUMUsageProvider Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<RUMUsageProvider>();
			}
		}

		// Token: 0x170026BD RID: 9917
		// (get) Token: 0x060082D8 RID: 33496 RVA: 0x003AB0FC File Offset: 0x003A92FC
		// (set) Token: 0x060082D9 RID: 33497 RVA: 0x003AB120 File Offset: 0x003A9320
		public bool CEIPRUMEnabled
		{
			get
			{
				SPDiagnosticsService local = SPDiagnosticsService.Local;
				return local != null && local.ClientPerformanceMeasurementEnabled;
			}
			set
			{
				SPDiagnosticsService local = SPDiagnosticsService.Local;
				if (local != null)
				{
					local.ClientPerformanceMeasurementEnabled = value;
				}
			}
		}

		// Token: 0x060082DA RID: 33498 RVA: 0x003AB144 File Offset: 0x003A9344
		public override object[] ParseLogFileEntry(string line)
		{
			string[] array = line.Split(new char[] { '\t' });
			object[] array2 = new object[SPUsageEntry.CommonColumnCount + SPRUMConstants.TsNames[0U].Count];
			object[] array3 = base.ParseLogFileCommonEntry(array);
			array3.CopyTo(array2, 0);
			List<RUMColl> list = SPRUMConstants.TsNames[0U];
			for (int i = 0; i < list.Count; i++)
			{
				array2[i + SPUsageEntry.CommonColumnCount] = list[i].tryParseTypeOrDefaultValue(array[i + SPUsageEntry.CommonColumnCount]);
			}
			return array2;
		}

		// Token: 0x060082DB RID: 33499 RVA: 0x003AB1DC File Offset: 0x003A93DC
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new RUMUsageEntry(value);
		}

		// Token: 0x060082DC RID: 33500 RVA: 0x003AB1E4 File Offset: 0x003A93E4
		public void WriteUsageEntries(Guid pageCorrelationId, Dictionary<uint, object> properties)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				RUMUsageEntry rumusageEntry = new RUMUsageEntry(pageCorrelationId, 0U, properties);
				local.LogUsage(rumusageEntry);
			}
		}

		// Token: 0x060082DD RID: 33501 RVA: 0x003AB214 File Offset: 0x003A9414
		public override void OnUnprovisioning()
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if (local != null)
			{
				local.ClientPerformanceMeasurementEnabled = false;
				local.Update();
			}
			base.OnUnprovisioning();
		}

		// Token: 0x060082DE RID: 33502 RVA: 0x003AB244 File Offset: 0x003A9444
		public void SaveSettings()
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if (local != null)
			{
				local.Update();
			}
		}

		// Token: 0x060082DF RID: 33503 RVA: 0x003AB266 File Offset: 0x003A9466
		internal static object TryParseULongOrDefaultValue(string aValue)
		{
			return SPUsageProvider.TryGetValueOrDefault<ulong>(aValue, new SPUsageProvider.TryParse<ulong>(ulong.TryParse));
		}

		// Token: 0x060082E0 RID: 33504 RVA: 0x003AB27F File Offset: 0x003A947F
		internal static object TryParseIntOrDefaultValue(string aValue)
		{
			return SPUsageProvider.TryGetValueOrDefault<int>(aValue, new SPUsageProvider.TryParse<int>(int.TryParse));
		}

		// Token: 0x0400499E RID: 18846
		private List<SPColumnDefinition> m_Columns;
	}
}
