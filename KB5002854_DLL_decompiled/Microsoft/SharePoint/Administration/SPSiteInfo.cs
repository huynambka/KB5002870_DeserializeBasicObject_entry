using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInfo
{
	public Guid WebApplicationId { get; internal set; }

	public Guid DatabaseId { get; internal set; }

	public Guid SiteSubscriptionId { get; internal set; }

	public Guid SiteId { get; internal set; }

	public string Path { get; internal set; }

	public long DiskQuota { get; internal set; }

	public long DiskUsed { get; internal set; }

	public long DiskWarning { get; internal set; }

	public int TemplateId { get; internal set; }

	public DateTime TimeCreated { get; internal set; }

	public DateTime TimeDeleted { get; internal set; }

	public DateTime LastContentChange { get; internal set; }

	public string PlatformVersion { get; internal set; }

	internal uint SiteFlags { get; set; }

	internal SPSite.SiteFlags2Field SiteFlags2 { get; set; }

	public string SiteOwnerLogin { get; internal set; }

	public string SiteOwnerSystemUserKey { get; internal set; }

	public int AuditFlags { get; internal set; }

	public bool TrimAuditLog { get; internal set; }

	public string SiteSecondaryOwnerLogin { get; internal set; }

	public string SiteOwnerName { get; internal set; }

	public string SiteSecondaryOwnerName { get; internal set; }

	public CultureInfo Locale { get; internal set; }

	public SPTimeZone TimeZone { get; internal set; }

	public double CurrentResourceUsage { get; internal set; }

	public double UserCodeMaximumLevel { get; internal set; }

	public double UserCodeWarningLevel { get; internal set; }

	public string Title { get; internal set; }

	public SPStorageMetrics StorageMetrics { get; private set; }

	public string DatabaseName { get; internal set; }

	internal bool HostHeaderIsSiteName { get; set; }

	public uint Language { get; internal set; }

	public Guid GroupId { get; internal set; }

	internal short Configuration { get; set; }

	internal long DenyPermMask { get; set; }

	internal int LifeCycleFlags { get; set; }

	internal string SiteUrls { get; set; }

	internal bool IsProjectEnabled { get; set; }

	internal string SiteClassification { get; set; }

	internal string SiteOwnerEmail { get; set; }

	internal string SiteSecondaryOwnerEmail { get; set; }

	public Guid HubSiteId { get; set; }

	internal SPSiteInfo()
	{
		StorageMetrics = new SPStorageMetrics();
	}
}
