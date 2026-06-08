using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE6 RID: 3046
	[Guid("c10e5027-ef2b-4715-94ee-dfb72d8afa65")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPSiteCreationUsageProvider : SPUsageProvider
	{
		// Token: 0x060082EA RID: 33514 RVA: 0x003AB753 File Offset: 0x003A9953
		public SPSiteCreationUsageProvider()
		{
		}

		// Token: 0x060082EB RID: 33515 RVA: 0x003AB9D7 File Offset: 0x003A9BD7
		public SPSiteCreationUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170026C0 RID: 9920
		// (get) Token: 0x060082EC RID: 33516 RVA: 0x003ABA08 File Offset: 0x003A9C08
		public override string TableName
		{
			get
			{
				return "SiteCreationUsage";
			}
		}

		// Token: 0x170026C1 RID: 9921
		// (get) Token: 0x060082ED RID: 33517 RVA: 0x003ABA0F File Offset: 0x003A9C0F
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x170026C2 RID: 9922
		// (get) Token: 0x060082EE RID: 33518 RVA: 0x003ABA1C File Offset: 0x003A9C1C
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPSiteCreationUsageEntry);
			}
		}

		// Token: 0x170026C3 RID: 9923
		// (get) Token: 0x060082EF RID: 33519 RVA: 0x003ABA28 File Offset: 0x003A9C28
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteCreationUsageProviderDescription", new object[0]);
			}
		}

		// Token: 0x060082F0 RID: 33520 RVA: 0x003ABA3A File Offset: 0x003A9C3A
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPSiteCreationUsageEntry(value);
		}

		// Token: 0x060082F1 RID: 33521 RVA: 0x003ABA44 File Offset: 0x003A9C44
		internal static void LogUsage(SPMonitoredScope scope, Guid siteId, string rootWebTemplate, bool creatingSiteMaster, bool createFromSiteMaster, bool batchTableCopy, bool siteDatabaseOnSqlAzure)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (scope == null)
			{
				return;
			}
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			SPSqlQueryCounter monitor2 = scope.GetMonitor<SPSqlQueryCounter>();
			SPServiceCallCounter monitor3 = scope.GetMonitor<SPServiceCallCounter>();
			SPCPUCycleCounter monitor4 = scope.GetMonitor<SPCPUCycleCounter>();
			SPSiteCreationMonitor monitor5 = scope.GetMonitor<SPSiteCreationMonitor>();
			if (local != null)
			{
				SPSiteCreationUsageEntry spsiteCreationUsageEntry = new SPSiteCreationUsageEntry
				{
					SiteId = siteId,
					RootWebTemplate = rootWebTemplate,
					CreationTimeMs = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L)),
					SqlQueryCount = ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1L)),
					SqlQueryTime = ((monitor2 != null) ? monitor2.TotalDuration : (-1L)),
					SqlConnectionTime = ((monitor2 != null) ? monitor2.TotalConnectionDuration : (-1L)),
					SlowestQueryDatabase = ((monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A"),
					CpuDuration = ((monitor4 != null) ? Convert.ToInt64(monitor4.ValueInMS, CultureInfo.InvariantCulture) : (-1L)),
					CpuCycles = ((monitor4 != null) ? Convert.ToInt64(monitor4.Value, CultureInfo.InvariantCulture) : (-1L)),
					ServiceCallCount = ((monitor3 != null) ? Convert.ToInt64(monitor3.Value, CultureInfo.InvariantCulture) : (-1L)),
					ServiceCallDuration = ((monitor3 != null) ? monitor3.TotalDuration : (-1L)),
					CreatingSiteMaster = creatingSiteMaster,
					CreateFromSiteMaster = createFromSiteMaster,
					BatchTableCopy = batchTableCopy,
					SiteDatabaseOnSqlAzure = siteDatabaseOnSqlAzure,
					DatabaseCheckMillisec = ((monitor5 != null) ? monitor5.DatabaseCheckMillisec : 0L),
					SiteMasterCheckMillisec = ((monitor5 != null) ? monitor5.SiteMasterCheckMillisec : 0L),
					ConfigDBCreateSiteMillisec = ((monitor5 != null) ? monitor5.ConfigDBCreateSiteMillisec : 0L),
					SpRequestCreateSiteMillisec = ((monitor5 != null) ? monitor5.SpRequestCreateSiteMillisec : 0L),
					QuotaTemplateMillisec = ((monitor5 != null) ? monitor5.QuotaTemplateMillisec : 0L),
					NonSiteMasterBasedCreationMillisec = ((monitor5 != null) ? monitor5.NonSiteMasterBasedCreationMillisec : 0L),
					EnsureSiteMasterMillisec = ((monitor5 != null) ? monitor5.EnsureSiteMasterMillisec : 0L),
					UpdateSiteSettingsMillisec = ((monitor5 != null) ? monitor5.UpdateSiteSettingsMillisec : 0L),
					UpdateRootWebPropertiesMillisec = ((monitor5 != null) ? monitor5.UpdateRootWebPropertiesMillisec : 0L),
					CopyFinalizationMillisec = ((monitor5 != null) ? monitor5.CopyFinalizationMillisec : 0L),
					UpdateSiteSettingsUserInfoMillisec = ((monitor5 != null) ? monitor5.UpdateSiteSettingsUserInfoMillisec : 0L),
					UpdateSiteSettingsOwnerMillisec = ((monitor5 != null) ? monitor5.UpdateSiteSettingsOwnerMillisec : 0L),
					UpdateSiteSettingsSubscriptionMillisec = ((monitor5 != null) ? monitor5.UpdateSiteSettingsSubscriptionMillisec : 0L),
					SiteCopyTimeMs = ((monitor5 != null) ? monitor5.SiteCopyTimeMs : (-1L)),
					SiteCopySqlQueryCount = ((monitor5 != null) ? monitor5.SiteCopySqlQueryCount : (-1L)),
					FeatureActivationTimeMs = ((monitor5 != null) ? monitor5.FeatureActivationTimeMs : (-1L)),
					FeatureActivationSqlQueryCount = ((monitor5 != null) ? monitor5.FeatureActivationSqlQueryCount : (-1L)),
					RowCopyTimeMs = ((monitor5 != null) ? monitor5.RowCopyTimeMs : (-1L))
				};
				local.LogUsage(spsiteCreationUsageEntry);
			}
		}

		// Token: 0x040049A1 RID: 18849
		private const string name = "SiteCreationUsage";

		// Token: 0x040049A2 RID: 18850
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("RootWebTemplate", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("CreationTimeMs", SqlDbType.BigInt),
			new SPColumnDefinition("SqlQueryCount", SqlDbType.BigInt),
			new SPColumnDefinition("SqlQueryTime", SqlDbType.BigInt),
			new SPColumnDefinition("SqlConnectionTime", SqlDbType.BigInt),
			new SPColumnDefinition("SlowestQueryDatabase", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("CpuDuration", SqlDbType.BigInt),
			new SPColumnDefinition("CpuCycles", SqlDbType.BigInt),
			new SPColumnDefinition("ServiceCallDuration", SqlDbType.BigInt),
			new SPColumnDefinition("ServiceCallCount", SqlDbType.BigInt),
			new SPColumnDefinition("CreatingSiteMaster", SqlDbType.Bit),
			new SPColumnDefinition("CreateFromSiteMaster", SqlDbType.Bit),
			new SPColumnDefinition("BatchTableCopy", SqlDbType.Bit),
			new SPColumnDefinition("SiteCopyTimeMs", SqlDbType.BigInt),
			new SPColumnDefinition("SiteCopySqlQueryCount", SqlDbType.BigInt),
			new SPColumnDefinition("FeatureActivationTimeMs", SqlDbType.BigInt),
			new SPColumnDefinition("FeatureActivationSqlQueryCount", SqlDbType.BigInt),
			new SPColumnDefinition("RowCopyTimeMs", SqlDbType.BigInt),
			new SPColumnDefinition("SiteDatabaseOnSqlAzure", SqlDbType.Bit),
			new SPColumnDefinition("DatabaseCheckMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("SiteMasterCheckMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("ConfigDBCreateSiteMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("SpRequestCreateSiteMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("QuotaTemplateMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("NonSiteMasterBasedCreationMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("EnsureSiteMasterMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("UpdateSiteSettingsMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("UpdateRootWebPropertiesMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("CopyFinalizationMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("UpdateSiteSettingsUserInfoMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("UpdateSiteSettingsOwnerMillisec", SqlDbType.BigInt),
			new SPColumnDefinition("UpdateSiteSettingsSubscriptionMillisec", SqlDbType.BigInt)
		});
	}
}
