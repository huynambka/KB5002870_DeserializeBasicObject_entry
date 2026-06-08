using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class GlobalAdminPageBase : Page
{
	internal const string HomePageUrl = "/default.aspx";

	private SPGlobalAdmin m_GlobalAdmin;

	private SPWeb m_Web;

	protected virtual bool AccessibleBySharePointAdminGroup => true;

	protected virtual bool AccessibleByDelegatedAdminGroup => false;

	public virtual string PageToRedirectOnOK => GetParentBucketURL();

	public virtual string PageToRedirectOnCancel => GetParentBucketURL();

	protected SPGlobalAdmin GlobalAdmin
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (m_GlobalAdmin == null)
			{
				m_GlobalAdmin = new SPGlobalAdmin();
				Context.Items["Microsoft.SharePoint.Admin.GlobalAdmin"] = m_GlobalAdmin;
			}
			return m_GlobalAdmin;
		}
	}

	protected SPAdministrationWebApplication CentralAdmin => SPAdministrationWebApplication.Local;

	protected virtual string[] RequiredPageParameters => new string[0];

	protected virtual string PageToRedirectOnMissingPageParameter => null;

	protected bool IsPopUI => !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "IsDlg"));

	protected string DefaultContentDatabaseName
	{
		get
		{
			SPWebService contentService = SPWebService.ContentService;
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = contentService.DefaultDatabaseInstance.NormalizedDataSource;
			sqlConnectionStringBuilder.InitialCatalog = "WSS_Content";
			if (string.IsNullOrEmpty(contentService.DefaultDatabaseUsername))
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = contentService.DefaultDatabaseUsername;
				sqlConnectionStringBuilder.Password = contentService.DefaultDatabasePassword;
			}
			SPDatabase.GenerateRandomName(ref sqlConnectionStringBuilder);
			return sqlConnectionStringBuilder.InitialCatalog;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_Web == null)
			{
				m_Web = SPControl.GetContextWeb(Context);
			}
			return m_Web;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		string text = Context.Request.RawUrl.ToLowerInvariant();
		if (!text.StartsWith("/_admin/"))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString("AdminVs401Message", new object[0])));
		}
		SPUtilityInternal.EnsureNTAuthentication(Context);
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		bool flag = true;
		if (AccessibleBySharePointAdminGroup)
		{
			flag = !local.CurrentUserIsAdministrator();
			if (flag && AccessibleByDelegatedAdminGroup)
			{
				SPAdministrationWebApplication local2 = SPAdministrationWebApplication.Local;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)local2 && local2.CurrentUserIsDelegatedAdministrator())
				{
					flag = false;
				}
			}
		}
		else
		{
			SPRequestAny requestAny = SPFarm.RequestAny;
			try
			{
				if (requestAny == null)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				flag = !requestAny.Request.IsCurrentUserMachineAdmin();
			}
			finally
			{
				((IDisposable)requestAny)?.Dispose();
			}
		}
		if (flag)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString("AdminVs401Message", new object[0])));
		}
		string[] requiredPageParameters = RequiredPageParameters;
		for (int i = 0; i < requiredPageParameters.Length; i++)
		{
			if (!string.IsNullOrEmpty((string)ViewState[requiredPageParameters[i]]))
			{
				continue;
			}
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, requiredPageParameters[i]);
			if (string.IsNullOrEmpty(value))
			{
				value = SPRequestParameterUtility.GetValue<string>(base.Request, requiredPageParameters[i], (SPRequestParameterSource)1);
			}
			if (string.IsNullOrEmpty(value))
			{
				if (PageToRedirectOnMissingPageParameter == null)
				{
					throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { requiredPageParameters[i] }));
				}
				SPUtility.Redirect(PageToRedirectOnMissingPageParameter, (SPRedirectFlags)0, Context);
			}
			ViewState[requiredPageParameters[i]] = value;
		}
		HideQuickLaunchHeaderAndFooter();
	}

	protected string GetParentBucketURL()
	{
		string result = "/default.aspx";
		SiteMapProvider siteMapProvider = SiteMap.Providers["SPXmlAdminContentMapProvider"];
		if (siteMapProvider != null)
		{
			SiteMapNode siteMapNode = siteMapProvider.FindSiteMapNode(HttpContext.Current);
			if (siteMapNode != null && siteMapNode.ParentNode != null)
			{
				result = siteMapNode.ParentNode.Url;
			}
		}
		return result;
	}

	protected void RedirectOnOK()
	{
		SPUtility.Redirect(PageToRedirectOnOK, (SPRedirectFlags)16, Context);
	}

	protected void RedirectToOperationsPage()
	{
		SPUtility.Redirect(PageToRedirectOnOK, (SPRedirectFlags)16, Context);
	}

	protected void RedirectToApplicationManagementPage()
	{
		SPUtility.Redirect(PageToRedirectOnOK, (SPRedirectFlags)16, Context);
	}

	protected void RedirectToApplicationManagementPage(SPLongOperation longOp)
	{
		longOp.End(PageToRedirectOnOK, (SPRedirectFlags)16, Context, (string)null);
	}

	protected void RedirectToErrorPage(string errorMessage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(errorMessage);
	}

	protected string GetResource(string resourceId, params object[] values)
	{
		string text = (string)GetGlobalResourceObject("spadmin", resourceId);
		return SPUtility.SubstituteArgumentValues(text, values);
	}

	protected string AppendSourceToUrl(string strUrl)
	{
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
		if (IsValidNextPage(value))
		{
			strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "Source", value);
		}
		return strUrl;
	}

	protected static bool IsValidGuid(string strGuid)
	{
		if (string.IsNullOrEmpty(strGuid))
		{
			return false;
		}
		bool result = false;
		try
		{
			new Guid(strGuid);
			result = true;
		}
		catch (FormatException)
		{
		}
		return result;
	}

	protected static bool IsValidNextPage(string strNextPage)
	{
		if (strNextPage == null)
		{
			return false;
		}
		int num = strNextPage.IndexOf("?");
		if (num < 0)
		{
			num = strNextPage.Length;
		}
		if (num == 0)
		{
			return false;
		}
		strNextPage = strNextPage.Substring(0, num);
		strNextPage = strNextPage.ToLower(CultureInfo.InvariantCulture);
		if (!strNextPage.EndsWith(".aspx"))
		{
			return false;
		}
		num = strNextPage.IndexOf(".aspx");
		if (num <= 0)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (!char.IsLetterOrDigit(strNextPage, i) && strNextPage[i] != '/')
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		string script = "var _fV4UI = true;";
		if (Web.UIVersion > 3 && Page != null)
		{
			ScriptManager.RegisterStartupScript(Page, typeof(GlobalAdminPageBase), "v4flag", script, addScriptTags: true);
		}
		if (Page.Form != null)
		{
			ScriptManager.RegisterClientScriptBlock(this, typeof(GlobalAdminPageBase), "FormNameVariable", "var MSOWebPartPageFormName = '" + base.Form.Name + "';", addScriptTags: true);
		}
		base.OnPreRender(e);
	}

	private void HideQuickLaunchHeaderAndFooter()
	{
		if (base.Master != null && base.Master.FindControl("PlaceHolderLeftNavBar") is ContentPlaceHolder contentPlaceHolder)
		{
			if (contentPlaceHolder.FindControl("PlaceHolderQuickLaunchTop") is ContentPlaceHolder contentPlaceHolder2)
			{
				contentPlaceHolder2.Visible = false;
			}
			if (contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottom") is ContentPlaceHolder contentPlaceHolder3)
			{
				contentPlaceHolder3.Visible = false;
			}
		}
	}
}
