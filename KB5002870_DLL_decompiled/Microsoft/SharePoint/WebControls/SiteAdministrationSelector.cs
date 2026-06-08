using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteAdministrationSelector : ContextSelector<SPSiteAdministration>
{
	private bool m_UseContentDatabaseOnly;

	private SPContentDatabase m_ContentDatabase;

	internal virtual SPSiteCollection.CollectionType SiteCollectionType => SPSiteCollection.CollectionType.NonRedirected;

	internal bool UseContentDatabaseOnly
	{
		get
		{
			return m_UseContentDatabaseOnly;
		}
		set
		{
			m_UseContentDatabaseOnly = value;
		}
	}

	internal SPContentDatabase ContentDatabase
	{
		get
		{
			return m_ContentDatabase;
		}
		set
		{
			m_ContentDatabase = value;
		}
	}

	protected override string NavigateUrl
	{
		get
		{
			string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SelectSite.aspx", "Mode", SiteCollectionType.ToString());
			if (UseContentDatabaseOnly)
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "UseContentDatabase", "1");
			}
			if (AllowAdministrationWebApplication)
			{
				return text;
			}
			return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "AllowAdministrationWebApplication", "false");
		}
	}

	protected override string TypeName => SPResource.GetString("SiteTypeName");

	public bool AllowAdministrationWebApplication
	{
		get
		{
			if (ViewState["AllowAdministrationWebApplication"] == null)
			{
				return true;
			}
			return (bool)ViewState["AllowAdministrationWebApplication"];
		}
		set
		{
			ViewState["AllowAdministrationWebApplication"] = value;
		}
	}

	public override string CurrentName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				return base.CurrentItem.Url;
			}
			return string.Empty;
		}
	}

	protected override string Key => "SiteId";

	public SiteAdministrationSelector()
	{
		base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight"), NumberFormatInfo.InvariantInfo);
		base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth"), NumberFormatInfo.InvariantInfo);
	}

	protected override SPSiteAdministration GetItem()
	{
		try
		{
			if (!string.IsNullOrEmpty(base.CurrentId))
			{
				Guid siteId = new Guid(base.CurrentId);
				SPSiteCache.ClearLookupIdCacheEntry(siteId);
				SPSiteAdministration sPSiteAdministration = null;
				if (!UseContentDatabaseOnly)
				{
					sPSiteAdministration = new SPSiteAdministration(siteId);
				}
				else
				{
					sPSiteAdministration = new SPSiteAdministration(ContentDatabase, SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(ContentDatabase, siteId));
					ContentDatabase.SetUnattachedDatabase(isUI: true);
				}
				if (sPSiteAdministration.Exists)
				{
					if (!AllowAdministrationWebApplication)
					{
						SPWebApplication webApplication = sPSiteAdministration.WebApplication;
						if (webApplication is SPAdministrationWebApplication && !UseContentDatabaseOnly)
						{
							return null;
						}
					}
					return sPSiteAdministration;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	protected override string DefaultSelectionId()
	{
		if (UseContentDatabaseOnly)
		{
			if (ContentDatabase != null)
			{
				{
					IEnumerator enumerator = ContentDatabase.Sites.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							SPSite sPSite = (SPSite)enumerator.Current;
							return sPSite.ID.ToString();
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
			}
			return null;
		}
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			foreach (SPWebApplication webApplication in contentService.WebApplications)
			{
				{
					IEnumerator enumerator3 = webApplication.Sites.GetEnumerator();
					try
					{
						if (enumerator3.MoveNext())
						{
							SPSite sPSite2 = (SPSite)enumerator3.Current;
							return sPSite2.ID.ToString();
						}
					}
					finally
					{
						IDisposable disposable2 = enumerator3 as IDisposable;
						if (disposable2 != null)
						{
							disposable2.Dispose();
						}
					}
				}
			}
		}
		return null;
	}
}
