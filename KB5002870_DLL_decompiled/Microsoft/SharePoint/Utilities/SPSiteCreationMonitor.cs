using System;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPSiteCreationMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	public string Name => "Site Creation Monitor";

	public object Value => null;

	public string Description => "Record performance data related to site creation";

	public bool ValueIsExcessive => false;

	public long SiteCopyTimeMs { get; set; }

	public long SiteCopySqlQueryCount { get; set; }

	public long FeatureActivationTimeMs { get; set; }

	public long FeatureActivationSqlQueryCount { get; set; }

	public long RowCopyTimeMs { get; set; }

	public long DatabaseCheckMillisec { get; set; }

	public long SiteMasterCheckMillisec { get; set; }

	public long ConfigDBCreateSiteMillisec { get; set; }

	public long SpRequestCreateSiteMillisec { get; set; }

	public long QuotaTemplateMillisec { get; set; }

	public long NonSiteMasterBasedCreationMillisec { get; set; }

	public long EnsureSiteMasterMillisec { get; set; }

	public long UpdateSiteSettingsMillisec { get; set; }

	public long UpdateRootWebPropertiesMillisec { get; set; }

	public long CopyFinalizationMillisec { get; set; }

	public long UpdateSiteSettingsUserInfoMillisec { get; set; }

	public long UpdateSiteSettingsOwnerMillisec { get; set; }

	public long UpdateSiteSettingsSubscriptionMillisec { get; set; }

	public long SPUnifiedAuditingMillisec { get; set; }

	void IDisposable.Dispose()
	{
	}

	public string RenderValueForWeb()
	{
		return "";
	}
}
