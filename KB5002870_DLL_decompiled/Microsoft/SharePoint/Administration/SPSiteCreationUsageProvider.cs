using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("c10e5027-ef2b-4715-94ee-dfb72d8afa65")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSiteCreationUsageProvider : SPUsageProvider
{
	private const string name = "SiteCreationUsage";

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

	public override string TableName => "SiteCreationUsage";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPSiteCreationUsageEntry);

	public override string Description => SPResource.GetString("SPSiteCreationUsageProviderDescription");

	public SPSiteCreationUsageProvider()
	{
	}

	public SPSiteCreationUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPSiteCreationUsageEntry(value);
	}

	internal static void LogUsage(SPMonitoredScope scope, Guid siteId, string rootWebTemplate, bool creatingSiteMaster, bool createFromSiteMaster, bool batchTableCopy, bool siteDatabaseOnSqlAzure)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (scope != null)
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			SPSqlQueryCounter monitor2 = scope.GetMonitor<SPSqlQueryCounter>();
			SPServiceCallCounter monitor3 = scope.GetMonitor<SPServiceCallCounter>();
			SPCPUCycleCounter monitor4 = scope.GetMonitor<SPCPUCycleCounter>();
			SPSiteCreationMonitor monitor5 = scope.GetMonitor<SPSiteCreationMonitor>();
			if (local != null)
			{
				SPSiteCreationUsageEntry sPSiteCreationUsageEntry = new SPSiteCreationUsageEntry();
				sPSiteCreationUsageEntry.SiteId = siteId;
				sPSiteCreationUsageEntry.RootWebTemplate = rootWebTemplate;
				sPSiteCreationUsageEntry.CreationTimeMs = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1));
				sPSiteCreationUsageEntry.SqlQueryCount = ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1));
				sPSiteCreationUsageEntry.SqlQueryTime = monitor2?.TotalDuration ?? (-1);
				sPSiteCreationUsageEntry.SqlConnectionTime = monitor2?.TotalConnectionDuration ?? (-1);
				sPSiteCreationUsageEntry.SlowestQueryDatabase = ((monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A");
				sPSiteCreationUsageEntry.CpuDuration = ((monitor4 != null) ? Convert.ToInt64(monitor4.ValueInMS, CultureInfo.InvariantCulture) : (-1));
				sPSiteCreationUsageEntry.CpuCycles = ((monitor4 != null) ? Convert.ToInt64(monitor4.Value, CultureInfo.InvariantCulture) : (-1));
				sPSiteCreationUsageEntry.ServiceCallCount = ((monitor3 != null) ? Convert.ToInt64(monitor3.Value, CultureInfo.InvariantCulture) : (-1));
				sPSiteCreationUsageEntry.ServiceCallDuration = monitor3?.TotalDuration ?? (-1);
				sPSiteCreationUsageEntry.CreatingSiteMaster = creatingSiteMaster;
				sPSiteCreationUsageEntry.CreateFromSiteMaster = createFromSiteMaster;
				sPSiteCreationUsageEntry.BatchTableCopy = batchTableCopy;
				sPSiteCreationUsageEntry.SiteDatabaseOnSqlAzure = siteDatabaseOnSqlAzure;
				sPSiteCreationUsageEntry.DatabaseCheckMillisec = monitor5?.DatabaseCheckMillisec ?? 0;
				sPSiteCreationUsageEntry.SiteMasterCheckMillisec = monitor5?.SiteMasterCheckMillisec ?? 0;
				sPSiteCreationUsageEntry.ConfigDBCreateSiteMillisec = monitor5?.ConfigDBCreateSiteMillisec ?? 0;
				sPSiteCreationUsageEntry.SpRequestCreateSiteMillisec = monitor5?.SpRequestCreateSiteMillisec ?? 0;
				sPSiteCreationUsageEntry.QuotaTemplateMillisec = monitor5?.QuotaTemplateMillisec ?? 0;
				sPSiteCreationUsageEntry.NonSiteMasterBasedCreationMillisec = monitor5?.NonSiteMasterBasedCreationMillisec ?? 0;
				sPSiteCreationUsageEntry.EnsureSiteMasterMillisec = monitor5?.EnsureSiteMasterMillisec ?? 0;
				sPSiteCreationUsageEntry.UpdateSiteSettingsMillisec = monitor5?.UpdateSiteSettingsMillisec ?? 0;
				sPSiteCreationUsageEntry.UpdateRootWebPropertiesMillisec = monitor5?.UpdateRootWebPropertiesMillisec ?? 0;
				sPSiteCreationUsageEntry.CopyFinalizationMillisec = monitor5?.CopyFinalizationMillisec ?? 0;
				sPSiteCreationUsageEntry.UpdateSiteSettingsUserInfoMillisec = monitor5?.UpdateSiteSettingsUserInfoMillisec ?? 0;
				sPSiteCreationUsageEntry.UpdateSiteSettingsOwnerMillisec = monitor5?.UpdateSiteSettingsOwnerMillisec ?? 0;
				sPSiteCreationUsageEntry.UpdateSiteSettingsSubscriptionMillisec = monitor5?.UpdateSiteSettingsSubscriptionMillisec ?? 0;
				sPSiteCreationUsageEntry.SiteCopyTimeMs = monitor5?.SiteCopyTimeMs ?? (-1);
				sPSiteCreationUsageEntry.SiteCopySqlQueryCount = monitor5?.SiteCopySqlQueryCount ?? (-1);
				sPSiteCreationUsageEntry.FeatureActivationTimeMs = monitor5?.FeatureActivationTimeMs ?? (-1);
				sPSiteCreationUsageEntry.FeatureActivationSqlQueryCount = monitor5?.FeatureActivationSqlQueryCount ?? (-1);
				sPSiteCreationUsageEntry.RowCopyTimeMs = monitor5?.RowCopyTimeMs ?? (-1);
				SPSiteCreationUsageEntry usageEntry = sPSiteCreationUsageEntry;
				local.LogUsage(usageEntry);
			}
		}
	}
}
