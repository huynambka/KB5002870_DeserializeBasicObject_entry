using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchObjectAdminPageBase : LayoutsPageBase
{
	protected SearchObjectLevel? _PageLevel;

	protected SearchObjectOwner _PageOwner;

	protected ISearchServiceApplication _SearchApplication;

	protected BreadcrumbSection breadcrumbs;

	internal static Dictionary<SearchObjectLevel, LocStringId> LevelGroupLSIDs = new Dictionary<SearchObjectLevel, LocStringId>
	{
		{
			SearchObjectLevel.SPWeb,
			LocStringId.SearchObjectAdmin_SPWebGroup
		},
		{
			SearchObjectLevel.SPSite,
			LocStringId.SearchObjectAdmin_SPSiteGroup
		},
		{
			SearchObjectLevel.SPSiteSubscription,
			LocStringId.SearchObjectAdmin_SPSiteSubscriptionGroup
		},
		{
			SearchObjectLevel.Ssa,
			LocStringId.SearchObjectAdmin_SSAGroup
		}
	};

	internal static Dictionary<SearchObjectLevel, LocStringId> CurrentLevelGroupLSIDs = new Dictionary<SearchObjectLevel, LocStringId>
	{
		{
			SearchObjectLevel.SPWeb,
			LocStringId.SearchObjectAdmin_CurrentSPWebGroup
		},
		{
			SearchObjectLevel.SPSite,
			LocStringId.SearchObjectAdmin_CurrentSPSiteGroup
		},
		{
			SearchObjectLevel.SPSiteSubscription,
			LocStringId.SearchObjectAdmin_CurrentSPSiteSubscriptionGroup
		},
		{
			SearchObjectLevel.Ssa,
			LocStringId.SearchObjectAdmin_CurrentSSAGroup
		}
	};

	internal static Dictionary<SearchObjectLevel, LocStringId> CurrentLevelLSIDs = new Dictionary<SearchObjectLevel, LocStringId>
	{
		{
			SearchObjectLevel.SPWeb,
			LocStringId.SearchObjectAdmin_CurrentSPWeb
		},
		{
			SearchObjectLevel.SPSite,
			LocStringId.SearchObjectAdmin_CurrentSPSite
		},
		{
			SearchObjectLevel.SPSiteSubscription,
			LocStringId.SearchObjectAdmin_CurrentSPSiteSubscription
		},
		{
			SearchObjectLevel.Ssa,
			LocStringId.SearchObjectAdmin_CurrentSSA
		}
	};

	internal static Dictionary<SearchObjectLevel, string> LevelParameterValues = new Dictionary<SearchObjectLevel, string>
	{
		{
			SearchObjectLevel.SPWeb,
			"site"
		},
		{
			SearchObjectLevel.SPSite,
			"sitecol"
		},
		{
			SearchObjectLevel.SPSiteSubscription,
			"tenant"
		},
		{
			SearchObjectLevel.Ssa,
			"service"
		}
	};

	protected string PageLevelParam => GetPageLevelParam(_PageLevel.Value);

	protected Guid SearchApplicationId => GetCurrentSearchApplicationId(((Control)(object)this).Page.Request);

	protected bool IsSearchApplicationExtended
	{
		get
		{
			if (((Control)(object)this).ViewState["ExtendedApplication"] == null)
			{
				SearchServiceApplication searchServiceApplication = _SearchApplication as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
				{
					return false;
				}
				((Control)(object)this).ViewState["ExtendedApplication"] = false;
			}
			return (bool)((Control)(object)this).ViewState["ExtendedApplication"];
		}
	}

	protected bool IsReadOnlyMode
	{
		get
		{
			if (((Control)(object)this).ViewState["ReadOnlyMode"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["ReadOnlyMode"];
		}
		set
		{
			((Control)(object)this).ViewState["ReadOnlyMode"] = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		CssRegistration.Register("searchadmin.css");
	}

	public SearchObjectAdminPageBase()
	{
		((Control)this).Init += SearchAdminCanaryValidate;
		((Control)this).Init += DoAccessControl;
		((TemplateControl)this).Error += ErrorHandler;
	}

	internal void ErrorHandler(object sender, EventArgs e)
	{
		Exception lastError = ((Page)this).Server.GetLastError();
		Exception ex = lastError;
		while (ex.InnerException != null)
		{
			ex = ex.InnerException;
		}
		ULS.SendExceptionTag(4018242u, ULSCat.msoulscat_SEARCH_Admin, ex);
		if (ex is SearchServiceNotFoundException)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(CultureInfo.InvariantCulture, ex.Message));
			return;
		}
		throw ex;
	}

	internal void SearchAdminCanaryValidate(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			SearchAdminCanaryValidate(fHasWriteOperations: true, fRedirectForInvalidCanary: true);
		}
	}

	private void DoAccessControl(object sender, EventArgs e)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Invalid comparison between Unknown and I4
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		string text = HttpContext.Current.Request["level"];
		string.IsNullOrEmpty(text);
		SPWeb web = SPContext.Current.Web;
		if (!string.IsNullOrEmpty(text) && web != null && web.CurrentUser != null && SPSearchUtility.DoesUserHavePermissions(((UnsecuredLayoutsPageBase)this).Web, (SPBasePermissions)4096))
		{
			SPSite site = web.Site;
			if (text.Equals(LevelParameterValues[SearchObjectLevel.SPWeb]))
			{
				if (UserVerification.IsWebAuditor(web) || SPSearchUtility.DoesUserHavePermissions(web, (SPBasePermissions)256))
				{
					_PageLevel = SearchObjectLevel.SPWeb;
					_SearchApplication = GetSearchServiceApplicationProxy();
				}
			}
			else if (text.Equals(LevelParameterValues[SearchObjectLevel.SPSite]))
			{
				if (UserVerification.IsSiteAuditor(site))
				{
					_PageLevel = SearchObjectLevel.SPSite;
					_SearchApplication = GetSearchServiceApplicationProxy();
				}
			}
			else if (text.Equals(LevelParameterValues[SearchObjectLevel.SPSiteSubscription]))
			{
				if (site != null && (int)site.AdministrationSiteType == 1)
				{
					if (SPContext.Current.SiteSubscription == null || (SPSiteSubscriptionIdentifier)null == SPContext.Current.Site.SiteSubscription.Id)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantAdminNoSiteSubscription", new object[0]));
					}
					if (Microsoft.Office.Server.Search.WebControls.SearchCommon.IsUserAnonymous)
					{
						SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException(SPResource.GetString("TenantAdminAnonUsersAreNotAllowed", new object[0])));
					}
					if (SPSearchUtility.DoesUserHavePermissions(web, (SPBasePermissions)131072))
					{
						_PageLevel = SearchObjectLevel.SPSiteSubscription;
						_SearchApplication = GetSearchServiceApplicationProxy();
					}
				}
			}
			else if (text.Equals(LevelParameterValues[SearchObjectLevel.Ssa]))
			{
				string text2 = ((Control)(object)this).Context.Request.RawUrl.ToLowerInvariant();
				if (!text2.StartsWith("/_admin/"))
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString("AdminVs401Message", new object[0])));
				}
				WindowsSecurity.EnsureNTAuthentication(((Control)(object)this).Context);
				SPFarm local = SPFarm.Local;
				if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				if (site != null && IsCentralAdministrationSite(site))
				{
					UserVerification.ThrowIfNotSearchAdmin(GetSearchServiceApplication());
					_SearchApplication = GetSearchServiceApplication();
					_PageLevel = SearchObjectLevel.Ssa;
				}
			}
			if (_PageLevel.HasValue)
			{
				_PageOwner = new SearchObjectOwner(_PageLevel.Value, web);
				HttpContext.Current.Cache.Insert("SearchAdminPageLevel", _PageLevel.Value);
			}
		}
		if (_PageOwner == null)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	internal static void SearchAdminCanaryValidate(bool fHasWriteOperations, bool fRedirectForInvalidCanary)
	{
		if (fHasWriteOperations && !SPUtility.ValidateFormDigest())
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected virtual bool IsSiteSettingsUpgradeRequired()
	{
		return false;
	}

	protected void UpgradeSiteSettingsWithRedirect(string redirectLink, SPRedirectFlags redirectOptions)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ULS.SendTraceTag(2484361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Site upgrade is not supported for GET Request. Redirect url '<name>{0}</name>'.", new object[1] { redirectLink }));
			return;
		}
		if (IsSiteSettingsUpgradeRequired())
		{
			if (_PageLevel != SearchObjectLevel.SPSite)
			{
				SearchObjectLevel? pageLevel = _PageLevel;
				if (pageLevel.GetValueOrDefault() != SearchObjectLevel.SPWeb || !pageLevel.HasValue)
				{
					goto IL_01a0;
				}
			}
			SPSite site = SPContext.Current.Site;
			SiteSettings siteSettings = new SiteSettings(site);
			if (siteSettings.GetUpgradeStatus() != SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				try
				{
					SPLongOperation val = new SPLongOperation((Page)(object)this);
					try
					{
						val.LeadingHTML = StringResourceManager.GetString(LocStringId.SearchAdmin_SiteSettingsUpgrade_Label);
						val.Begin();
						try
						{
							SiteSettingsUpgradeStatus siteSettingsUpgradeStatus = siteSettings.Upgrade();
							if (siteSettingsUpgradeStatus == SiteSettingsUpgradeStatus.NotUpgraded)
							{
								ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.SearchAdmin_SiteSettingsUpgradeNotStarted_Label));
							}
							if (siteSettingsUpgradeStatus == SiteSettingsUpgradeStatus.UpgradeInProgress)
							{
								ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.SearchAdmin_SiteSettingsUpgrade_Label));
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2209226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception while upgrading site settings: {0}", new object[1] { Logs.ExceptionInfo(ex) }));
							ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.SearchAdmin_SiteSettingsUpgradeError_Label));
						}
						val.End(redirectLink, redirectOptions, ((Control)(object)this).Context, (string)null);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2209227u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception while upgrading site settings: {0}", new object[1] { Logs.ExceptionInfo(ex3) }));
					ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.SearchAdmin_SiteSettingsUpgradeError_Label));
					return;
				}
			}
		}
		goto IL_01a0;
		IL_01a0:
		SPUtility.Redirect(redirectLink, redirectOptions, HttpContext.Current);
	}

	protected static bool IsCentralAdministrationSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.WebApplication is SPAdministrationWebApplication)
		{
			return true;
		}
		return false;
	}

	protected static void GetSearchObjectLevel(string level, out SearchObjectLevel objectLevel)
	{
		if (level.Equals(LevelParameterValues[SearchObjectLevel.SPWeb]))
		{
			objectLevel = SearchObjectLevel.SPWeb;
			return;
		}
		if (level.Equals(LevelParameterValues[SearchObjectLevel.SPSite]))
		{
			objectLevel = SearchObjectLevel.SPSite;
			return;
		}
		if (level.Equals(LevelParameterValues[SearchObjectLevel.SPSiteSubscription]))
		{
			objectLevel = SearchObjectLevel.SPSiteSubscription;
			return;
		}
		if (level.Equals(LevelParameterValues[SearchObjectLevel.Ssa]))
		{
			objectLevel = SearchObjectLevel.Ssa;
			return;
		}
		objectLevel = SearchObjectLevel.SPWeb;
		ErrorUtility.RedirectToStandardErrorPage(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.IncorrectSearchObjectLevel), new object[1] { string.Empty }));
	}

	internal static string GetPageLevelParam(SearchObjectLevel level)
	{
		return "level=" + LevelParameterValues[level];
	}

	private SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		SearchServiceApplicationProxy searchServiceApplicationProxy = SPServiceContext.Current.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		return searchServiceApplicationProxy;
	}

	private Guid GetCurrentSearchApplicationId(HttpRequest request)
	{
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(request.QueryString["appid"]))
		{
			try
			{
				result = new Guid(request.QueryString["appid"]);
			}
			catch (FormatException)
			{
				result = Guid.Empty;
			}
		}
		return result;
	}

	private SearchServiceApplication GetSearchServiceApplication()
	{
		Guid currentSearchApplicationId = GetCurrentSearchApplicationId(HttpContext.Current.Request);
		if (currentSearchApplicationId == Guid.Empty)
		{
			return null;
		}
		SearchServiceApplication searchServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(currentSearchApplicationId);
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			searchServiceApplication = ((SPPersistedObject)searchServiceApplication).Clone() as SearchServiceApplication;
		}
		return searchServiceApplication;
	}

	protected Breadcrumb GetSiteSettingsPageBreadcrumb()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Breadcrumb val = new Breadcrumb();
		val.NavigateUrl = "settings.aspx";
		val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SiteSettings_SearchAdminBreadcrumb));
		return val;
	}
}
