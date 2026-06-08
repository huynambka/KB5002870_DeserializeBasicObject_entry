using System;

namespace Microsoft.SharePoint.Administration;

public sealed class SPSiteCollectionAddParameters
{
	private int _timeZoneId;

	private int _asyncFeatureActivationDelaySeconds;

	public SPSiteSubscription SiteSubscription { get; set; }

	public string SiteUrl { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public uint LCID { get; set; }

	public int TimeZoneId
	{
		get
		{
			return _timeZoneId;
		}
		set
		{
			_timeZoneId = value;
		}
	}

	public int CompatibilityLevel { get; set; }

	public string WebTemplate { get; set; }

	public string OwnerLogin { get; set; }

	public string OwnerName { get; set; }

	public string OwnerEmail { get; set; }

	public string SecondaryContactLogin { get; set; }

	public string SecondaryContactName { get; set; }

	public string SecondaryContactEmail { get; set; }

	public string DatabaseServer { get; set; }

	public string DatabaseName { get; set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public string QuotaTemplate { get; set; }

	public bool UseHostHeaderAsSiteName { get; set; }

	public bool CreateFromSiteMaster { get; set; }

	public SPContentDatabase ContentDatabase { get; set; }

	public string DenyPermMaskGroupId { get; set; }

	public bool ShareByEmailEnabled { get; set; }

	public Guid DesignPackageId { get; set; }

	public Guid HubSiteId { get; set; }

	public Guid WebTemplateExtensionId { get; set; }

	internal string SSCRootWebUrl { get; set; }

	internal bool OverrideCompatibilityRestriction { get; set; }

	internal bool CreatingSiteMaster { get; set; }

	internal bool EffectiveCreateFromSiteMaster { get; set; }

	internal bool SiteDatabaseOnSqlAzure { get; set; }

	public bool BatchTableCopy { get; set; }

	public int AsyncFeatureActivationDelaySeconds
	{
		get
		{
			return _asyncFeatureActivationDelaySeconds;
		}
		set
		{
			_asyncFeatureActivationDelaySeconds = value;
		}
	}

	public string RequestorUserKey { get; set; }

	public string RequestorUserLogin { get; set; }

	public string RequestorClientIP { get; set; }

	public string RequestorUserAgent { get; set; }

	public string Classification { get; set; }
}
