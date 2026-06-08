using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchProxy : SearchCentralAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormRadioButton noProxyServer;

	protected InputFormRadioButton useProxyServer;

	protected InputFormTextBox proxyAddress;

	protected InputFormTextBox proxyPort;

	protected InputFormCheckBox bypassProxyServer;

	protected InputFormTextBox ignoreProxyList;

	protected InputFormCustomValidator ignoreProxyListValidator;

	protected InputFormCheckBox useProxyForFederation;

	private void Page_PreRender(object sender, EventArgs e)
	{
		if (((Page)(object)this).Request.QueryString["sa"] != null)
		{
			SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
			if ((SPPersistedObject)(object)currentSearchApplication == (SPPersistedObject)null)
			{
				throw new SearchApplicationNotSelectedException();
			}
			UserVerification.ThrowIfNotSearchAdmin(currentSearchApplication);
		}
		RegisterScripts();
		pageTitle.Text = StringResourceManager.GetString(LocStringId.EditSearchProxy_PageTitle_Label);
		pageHeader.Text = StringResourceManager.GetString(LocStringId.EditSearchProxy_PageTitle_Label);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		((CheckBox)(object)noProxyServer).Checked = false;
		((CheckBox)(object)useProxyServer).Checked = false;
		((CheckBox)(object)useProxyForFederation).Checked = SearchService.Service.UseCrawlProxyForFederation;
		if (SearchService.Service.ProxyType == ProxyType.Proxy && SearchService.Service.WebProxy.Address != null)
		{
			((CheckBox)(object)useProxyServer).Checked = true;
			((TextBox)(object)proxyAddress).Text = SearchService.Service.WebProxy.Address.Scheme + "://" + SearchService.Service.WebProxy.Address.Host;
			((TextBox)(object)proxyPort).Text = SearchService.Service.WebProxy.Address.Port.ToString(NumberFormatInfo.CurrentInfo);
			((CheckBox)(object)bypassProxyServer).Checked = SearchService.Service.WebProxy.BypassProxyOnLocal;
			if (SearchService.Service.WebProxy.BypassList.Length > 0)
			{
				char[] trimChars = new char[1] { ';' };
				StringBuilder stringBuilder = new StringBuilder();
				string[] bypassList = SearchService.Service.WebProxy.BypassList;
				foreach (string text in bypassList)
				{
					stringBuilder.Append(text.Trim(trimChars));
					stringBuilder.Append(";");
				}
				((TextBox)(object)ignoreProxyList).Text = stringBuilder.ToString();
			}
			((Page)(object)this).SetFocus((Control)(object)useProxyServer);
		}
		else
		{
			((CheckBox)(object)noProxyServer).Checked = true;
			((Page)(object)this).SetFocus((Control)(object)noProxyServer);
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (((CheckBox)(object)noProxyServer).Checked)
		{
			SearchService.Service.ProxyType = ProxyType.Direct;
			SearchService.Service.WebProxy.Address = null;
			SearchService.Service.WebProxy.BypassProxyOnLocal = false;
			SearchService.Service.WebProxy.BypassList = new string[0];
			SearchService.Service.UseCrawlProxyForFederation = false;
		}
		else
		{
			SearchService.Service.ProxyType = ProxyType.Proxy;
			SearchService.Service.WebProxy.Address = new Uri(((TextBox)(object)proxyAddress).Text + ":" + ((TextBox)(object)proxyPort).Text);
			SearchService.Service.WebProxy.BypassProxyOnLocal = ((CheckBox)(object)bypassProxyServer).Checked;
			string text = ((TextBox)(object)ignoreProxyList).Text;
			if (string.IsNullOrEmpty(text))
			{
				SearchService.Service.WebProxy.BypassList = new string[0];
			}
			else
			{
				string[] array = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ";" + array[i];
				}
				SearchService.Service.WebProxy.BypassList = array;
			}
			SearchService.Service.UseCrawlProxyForFederation = ((CheckBox)(object)useProxyForFederation).Checked;
		}
		((SPPersistedObject)SearchService.Service).Update();
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                     var ret ='refreshpanel()';\r\n                     window.frameElement.commonModalDialogClose(1, ret);\r\n                     </script>", addScriptTags: false);
		}
		else if (((Page)(object)this).Request.QueryString["sa"] != null)
		{
			SPUtility.Redirect("/searchadministration.aspx?appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(((Page)(object)this).Request).ToString(), (SPRedirectFlags)65, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect("/searchfarmdashboard.aspx", (SPRedirectFlags)65, HttpContext.Current);
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                     if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                     </script>", addScriptTags: false);
		}
		else if (((Page)(object)this).Request.QueryString["sa"] != null)
		{
			SPUtility.Redirect("/searchadministration.aspx?appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(((Page)(object)this).Request).ToString(), (SPRedirectFlags)65, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect("/searchfarmdashboard.aspx", (SPRedirectFlags)65, HttpContext.Current);
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>\r\n                    function EnableProxySettings(enable)\r\n                    {\r\n                        document.getElementById('" + ((Control)(object)proxyAddress).ClientID + "').disabled = !enable;\r\n                        document.getElementById('" + ((Control)(object)proxyPort).ClientID + "').disabled = !enable;\r\n                        document.getElementById('" + ((Control)(object)bypassProxyServer).ClientID + "').disabled = !enable;\r\n                        document.getElementById('" + ((Control)(object)ignoreProxyList).ClientID + "').disabled = !enable;\r\n                        document.getElementById('" + ((Control)(object)useProxyForFederation).ClientID + "').disabled = !enable;\r\n\r\n                    }");
		stringBuilder.Append("\r\n                        if (_spBodyOnLoadFunctionNames == null)\r\n                        { \r\n                            _spBodyOnLoadFunctionNames = new Array();\r\n                        }\r\n                        _spBodyOnLoadFunctionNames.push('OnLoad');\r\n\r\n                        function OnLoad()\r\n                        {\r\n                            EnableProxySettings(document.getElementById('" + ((Control)(object)useProxyServer).ClientID + "').checked);\r\n                        }\r\n                </script>");
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__EditFarmSettingsScripts__", stringBuilder.ToString());
	}

	public void ValidateProxyAddress(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!((CheckBox)(object)useProxyServer).Checked)
		{
			return;
		}
		string text = ((TextBox)(object)proxyAddress).Text;
		if (text.Length > 1024)
		{
			args.IsValid = false;
			return;
		}
		if (string.Compare(text, "http://", StringComparison.OrdinalIgnoreCase) == 0)
		{
			args.IsValid = false;
			return;
		}
		Uri uri = null;
		try
		{
			uri = new Uri(((TextBox)(object)proxyAddress).Text);
		}
		catch (UriFormatException)
		{
			text = "http://" + text;
			try
			{
				uri = new Uri(text);
			}
			catch
			{
				args.IsValid = false;
				return;
			}
			((TextBox)(object)proxyAddress).Text = "http://" + ((TextBox)(object)proxyAddress).Text;
		}
		catch
		{
			args.IsValid = false;
			return;
		}
		if (uri.PathAndQuery != "/")
		{
			args.IsValid = false;
		}
		else if (!string.IsNullOrEmpty(((TextBox)(object)proxyPort).Text) && ValidProxyPort())
		{
			try
			{
				uri = new Uri(text + ":" + ((TextBox)(object)proxyPort).Text);
			}
			catch
			{
				args.IsValid = false;
			}
		}
	}

	public void ValidateProxyPort(object source, ServerValidateEventArgs args)
	{
		if (((CheckBox)(object)useProxyServer).Checked)
		{
			args.IsValid = ValidProxyPort();
		}
		else
		{
			args.IsValid = true;
		}
	}

	private bool ValidProxyPort()
	{
		if (!string.IsNullOrEmpty(((TextBox)(object)proxyPort).Text))
		{
			int result = 0;
			if (!int.TryParse(((TextBox)(object)proxyPort).Text, out result))
			{
				return false;
			}
			if (result < 0)
			{
				return false;
			}
		}
		return true;
	}

	public void ValidateIgnoreProxyList(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!((CheckBox)(object)useProxyServer).Checked || string.IsNullOrEmpty(((TextBox)(object)ignoreProxyList).Text))
		{
			return;
		}
		string text = string.Empty;
		string[] array = ((TextBox)(object)ignoreProxyList).Text.Split(';');
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				text = array[i];
				if (text.Length >= 255)
				{
					args.IsValid = false;
					ignoreProxyListValidator.ErrorMessage = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditFarmSettings_IgnoreProxyAddressTooLong_Error), new object[1] { text });
					break;
				}
				new Regex(";" + text);
			}
		}
		catch
		{
			args.IsValid = false;
			ignoreProxyListValidator.ErrorMessage = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditFarmSettings_InvalidIgnoreProxyAddress_Error), new object[1] { text });
		}
	}
}
