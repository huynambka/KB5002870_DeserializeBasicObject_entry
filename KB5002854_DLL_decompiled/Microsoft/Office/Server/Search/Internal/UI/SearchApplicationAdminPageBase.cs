using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchApplicationAdminPageBase : SearchCentralAdminPageBase
{
	internal static string NtscScriptKey = "__SearchApplicationNtscWorkaround";

	private SearchServiceApplication currentSearchApplication;

	private bool accessibleInReadOnlyMode;

	public SearchServiceApplication CurrentSearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)currentSearchApplication == (SPPersistedObject)null)
			{
				currentSearchApplication = GetCurrentSearchApplication(cached: false);
			}
			return currentSearchApplication;
		}
	}

	public bool AccessibleInReadOnlyMode
	{
		get
		{
			return accessibleInReadOnlyMode;
		}
		set
		{
			accessibleInReadOnlyMode = value;
		}
	}

	protected Guid SearchApplicationId
	{
		get
		{
			if (((Control)(object)this).ViewState["appid"] == null)
			{
				Guid currentSearchApplicationId = GetCurrentSearchApplicationId();
				if (Guid.Empty != currentSearchApplicationId)
				{
					((Control)(object)this).ViewState["appid"] = currentSearchApplicationId;
				}
				return currentSearchApplicationId;
			}
			return (Guid)((Control)(object)this).ViewState["appid"];
		}
		set
		{
			((Control)(object)this).ViewState["appid"] = value;
		}
	}

	protected bool IsSearchApplicationFast
	{
		get
		{
			if (((Control)(object)this).ViewState["FastApplication"] == null)
			{
				SearchServiceApplication searchServiceApplication = CurrentSearchApplication;
				if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
				{
					return false;
				}
				((Control)(object)this).ViewState["FastApplication"] = ((SPPersistedObject)searchServiceApplication).Properties.ContainsKey(FastServiceApplicationPropertiesHelper.GetPropertyString(FastServiceApplicationProperties.FASTSearchAdminServiceLocation));
			}
			return (bool)((Control)(object)this).ViewState["FastApplication"];
		}
		set
		{
			((Control)(object)this).ViewState["FastApplication"] = value;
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

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Guid currentSearchApplicationId = GetCurrentSearchApplicationId();
		if (currentSearchApplicationId == Guid.Empty)
		{
			if (SearchApplicationId == Guid.Empty)
			{
				throw new SearchApplicationNotSelectedException();
			}
		}
		else
		{
			SearchApplicationId = currentSearchApplicationId;
		}
		if (AccessibleInReadOnlyMode)
		{
			UserVerification.ThrowIfNotSearchAdminWithLeastPrivilege(CurrentSearchApplication);
		}
		else
		{
			UserVerification.ThrowIfNotSearchAdmin(CurrentSearchApplication);
		}
		IsReadOnlyMode = UserVerification.IsAdminWithReadOnlyAccess(CurrentSearchApplication);
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(NtscScriptKey))
		{
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), NtscScriptKey, GetNtscJavaScript());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		Control siteMapPathControl = (Control)(object)GetSiteMapPathControl((Control)(object)this);
		if (siteMapPathControl != null)
		{
			while (siteMapPathControl.Controls.Count > 1)
			{
				siteMapPathControl.Controls.RemoveAt(1);
			}
		}
	}

	private static ListSiteMapPath GetSiteMapPathControl(Control c)
	{
		ListSiteMapPath val = (ListSiteMapPath)(object)((c is ListSiteMapPath) ? c : null);
		if (val != null)
		{
			return val;
		}
		foreach (Control control in c.Controls)
		{
			val = GetSiteMapPathControl(control);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	internal static string GetNtscJavaScript()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("   \r\n            <script language='javascript'>\r\n                // force webform_initcallback to be called during page load time\r\n                if (typeof(firstCalled) != 'undefined')\r\n                    firstCalled = false;\r\n                var browser=navigator.appName;\r\n                if(browser == \"Netscape\")\r\n                { \r\n                    HTMLElement.prototype.click = function() \r\n                    { \r\n                        var evt = this.ownerDocument.createEvent('MouseEvents'); \r\n                        evt.initMouseEvent('click', true, true, \r\n                            this.ownerDocument.defaultView, 1, 0, 0, 0, 0, false, false, false, \r\n                            false, 0, null); \r\n                        this.dispatchEvent(evt); \r\n                    } \r\n                }\r\n            </script>");
		return stringBuilder.ToString();
	}

	protected Guid GetCurrentSearchApplicationId()
	{
		return GetCurrentSearchApplicationId(((Page)(object)this).Request);
	}

	protected SearchServiceApplication GetCurrentSearchApplication()
	{
		return GetCurrentSearchApplication(cached: true);
	}

	protected SearchServiceApplication GetCurrentSearchApplication(bool cached)
	{
		Guid searchApplicationId = SearchApplicationId;
		if (searchApplicationId == Guid.Empty)
		{
			return null;
		}
		SearchServiceApplication searchServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(searchApplicationId);
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && !cached)
		{
			searchServiceApplication = ((SPPersistedObject)searchServiceApplication).Clone() as SearchServiceApplication;
		}
		return searchServiceApplication;
	}

	internal static Guid GetCurrentSearchApplicationId(HttpRequest request)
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

	internal static SearchServiceApplication GetCurrentSearchApplication(HttpRequest request, bool cached)
	{
		Guid currentSearchApplicationId = GetCurrentSearchApplicationId(request);
		if (currentSearchApplicationId == Guid.Empty)
		{
			return null;
		}
		SearchServiceApplication searchServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(currentSearchApplicationId);
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && !cached)
		{
			searchServiceApplication = ((SPPersistedObject)searchServiceApplication).Clone() as SearchServiceApplication;
		}
		return searchServiceApplication;
	}

	protected string FormatPageUrlWithSSAId(string baseUrl)
	{
		return FormatPageUrl(baseUrl, (IBackupRestore)(object)CurrentSearchApplication);
	}

	internal static string FormatPageUrl(string baseUrl, IBackupRestore searchApp)
	{
		return FormatPageUrl(baseUrl, searchApp.Id);
	}

	internal static string FormatPageUrl(string baseUrl, Guid searchAppId)
	{
		int num = baseUrl.IndexOf("?", StringComparison.OrdinalIgnoreCase);
		if (num > -1)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}&{1}={{{2}}}", new object[3]
			{
				baseUrl,
				"appid",
				searchAppId.ToString()
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}?{1}={{{2}}}", new object[3]
		{
			baseUrl,
			"appid",
			searchAppId.ToString()
		});
	}

	internal static string AddSearchApplicationParameterToUrl(string baseUrl, SearchServiceApplication ssa)
	{
		string parameterValue = "{" + ((SPPersistedObject)ssa).Id.ToString() + "}";
		return AddParameterToUrl(baseUrl, "appid", parameterValue);
	}

	internal static string AddParameterToUrl(string baseUrl, string parameterName, string parameterValue)
	{
		int num = baseUrl.IndexOf("?");
		if (num > -1)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}", new object[3] { baseUrl, parameterName, parameterValue });
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", new object[3] { baseUrl, parameterName, parameterValue });
	}
}
