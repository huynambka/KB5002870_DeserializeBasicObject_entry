using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server.AdminUI;

public class VisioServiceLanding : BasePage
{
	protected HtmlAnchor globalSettingsLink;

	protected HtmlAnchor trustedDataProviderLink;

	protected Literal pageDescriptionText;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((Page)(object)this).ViewStateUserKey = ((Page)(object)this).Session.SessionID;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.Request.QueryString.Count == 0 || ((Control)(object)this).Page.Request.QueryString["appid"] == null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)0, HttpContext.Current, string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
			{
				"ErrorText",
				SPEncode.UrlEncode(StringResourceManager.GetString("InvalidServiceApplicationIdSpecified"))
			}));
		}
		string text = ((Control)(object)this).Page.Request.QueryString["appid"].ToString();
		string serviceApplicationName = GetServiceApplicationName(text);
		if (string.IsNullOrEmpty(serviceApplicationName))
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)0, HttpContext.Current, string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
			{
				"ErrorText",
				SPEncode.UrlEncode(StringResourceManager.GetString("InvalidServiceApplicationIdSpecified"))
			}));
		}
		globalSettingsLink.HRef = string.Format(CultureInfo.InvariantCulture, "VisioEditServiceSettings.aspx?appid={0}", new object[1] { text });
		trustedDataProviderLink.HRef = string.Format(CultureInfo.InvariantCulture, "VisioDataProviders.aspx?appid={0}", new object[1] { text });
		pageDescriptionText.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("ManageVisioServicePageDescription"), new object[1] { serviceApplicationName }));
	}

	private static string GetServiceApplicationName(string serviceapplicationid)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("FarmNotFound"));
		}
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsService>();
			return ((SPPersistedObject)((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)[new Guid(serviceapplicationid)]).Name;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}
}
