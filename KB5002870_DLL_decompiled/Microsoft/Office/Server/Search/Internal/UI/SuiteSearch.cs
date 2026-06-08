using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SuiteSearch : LayoutsPageBase
{
	private const string exchangeCookieName = "O365-ExchangeGuid";

	protected Literal PageScriptBlock;

	private static SearchServiceApplicationProxy searchAppProxy;

	private List<SourceRecord> sources;

	protected HiddenField DataProviderConfigField;

	private SearchServiceApplicationProxy SearchApplicationProxy
	{
		get
		{
			if ((SPPersistedObject)(object)searchAppProxy != (SPPersistedObject)null)
			{
				return searchAppProxy;
			}
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				return null;
			}
			SPSite site = SPContext.Current.Site;
			SPServiceContext context = SPServiceContext.GetContext(site);
			if (context == (SPServiceContext)null)
			{
				return null;
			}
			searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			return searchAppProxy;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SuiteSearch))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (HttpContext.Current.Request.Cookies["O365-ExchangeGuid"] == null)
		{
			SourceRecord exchangeResultSource = GetExchangeResultSource();
			if (exchangeResultSource != null)
			{
				HttpContext.Current.Response.SetCookie(new HttpCookie("O365-ExchangeGuid", exchangeResultSource.Id.ToString()));
			}
		}
	}

	private bool PopulateSources()
	{
		if (sources == null)
		{
			if ((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null)
			{
				SearchObjectFilter filter = new SearchObjectFilter(SearchObjectLevel.SPWeb);
				sources = SearchApplicationProxy.GetResultSourceList(filter, includeInactive: false);
			}
			if (sources == null)
			{
				return false;
			}
		}
		return true;
	}

	private SourceRecord GetExchangeResultSource()
	{
		if (PopulateSources())
		{
			return sources.Find((SourceRecord sr) => sr.ProviderId == SearchProvider.ExchangeSearchProviderGuid);
		}
		return null;
	}
}
