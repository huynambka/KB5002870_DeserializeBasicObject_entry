using System;

namespace Microsoft.SharePoint.Administration;

public sealed class SPSiteQuery
{
	internal delegate bool ShouldContinueDelegate();

	private uint m_pageSize = 5000u;

	private bool m_readOnlyIntent;

	public Guid? SiteSubscriptionId { get; set; }

	public string PathFilter { get; set; }

	internal string ExcludePathFilter { get; set; }

	public int? TemplateId { get; set; }

	public Guid DatabaseIdStart { get; set; }

	public Guid SiteIdStart { get; set; }

	public bool? IsDeleted { get; set; }

	public bool IsPathFilterExact { get; set; }

	internal uint PageSize
	{
		get
		{
			return m_pageSize;
		}
		set
		{
			m_pageSize = ((value == 0 || value > 5000) ? 5000u : value);
		}
	}

	internal SPSite.BitField SiteFlags { get; set; }

	internal SPSite.SiteFlags2Field SiteFlags2 { get; set; }

	internal SPSite.BitField NotSiteFlags { get; set; }

	internal SPSite.SiteFlags2Field NotSiteFlags2 { get; set; }

	internal int? ProvisionConfigId { get; set; }

	private ShouldContinueDelegate ShouldContinueCallback { get; set; }

	internal Guid DatabaseIdRestart { get; set; }

	internal Guid SiteIdRestart { get; set; }

	internal SPWebApplication WebApplication { get; set; }

	internal SPContentDatabase ContentDatabase { get; set; }

	internal bool ReadOnlyIntent
	{
		get
		{
			return m_readOnlyIntent;
		}
		set
		{
			m_readOnlyIntent = value;
		}
	}

	public SPSiteQuery(SPWebApplication wa)
	{
		Initialize();
		WebApplication = wa;
	}

	public SPSiteQuery(SPContentDatabase db)
	{
		Initialize();
		ContentDatabase = db;
	}

	private void Initialize()
	{
		IsDeleted = false;
		IsPathFilterExact = false;
		ShouldContinueCallback = null;
		SiteFlags = SPSite.BitField.Invalid;
		SiteFlags2 = SPSite.SiteFlags2Field.Invalid;
		NotSiteFlags = SPSite.BitField.Invalid;
		NotSiteFlags2 = SPSite.SiteFlags2Field.Invalid;
	}

	public SPSiteInfoCollection Execute()
	{
		return Execute(null);
	}

	internal SPSiteInfoCollection Execute(ShouldContinueDelegate scDelegate)
	{
		if (ContentDatabase == null && string.IsNullOrEmpty(PathFilter) && !SiteSubscriptionId.HasValue && string.IsNullOrEmpty(ExcludePathFilter))
		{
			throw new InvalidOperationException(SPResource.GetString("SiteInfoQuery_InvalidQuery"));
		}
		if (scDelegate != null)
		{
			ShouldContinueCallback = scDelegate;
		}
		return new SPSiteInfoCollection(this);
	}

	internal bool ShouldContinue()
	{
		if (ShouldContinueCallback != null)
		{
			return ShouldContinueCallback();
		}
		return true;
	}
}
