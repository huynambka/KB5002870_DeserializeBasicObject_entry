using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserSettingsErrorPage : LayoutsPageBase
{
	private const string _sourceUrlQueryString = "source";

	private const string _loginNameQueryString = "loginName";

	private const string _strJscriptPrviousPageId = "PreviousPageScriptId";

	private string _strJScriptWriteCookieAndReturnToPreviousPage = "function OnPreviousPageClicked(sourceUrl)\r\n                { \r\n                    document.cookie = \"" + SPRequestModule.IgnoreUserSettingsOutOfSync + "=1; path=/\"; \r\n                    window.location = sourceUrl;\r\n                }";

	protected HyperLink HLinkSettingsEditorPage;

	protected HyperLink HLinkSettingsPreviousPage;

	protected override void CreateChildControls()
	{
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "PreviousPageScriptId", _strJScriptWriteCookieAndReturnToPreviousPage);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "loginName");
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "source");
		HLinkSettingsPreviousPage.NavigateUrl = "javascript:OnPreviousPageClicked(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(value2) + "\");";
		if (!SPUtility.IsUserAnonymous)
		{
			SPSite val = new SPSite(value2);
			try
			{
				string text = null;
				if (val == null)
				{
					return;
				}
				SPWeb val2 = val.OpenWeb();
				SPUser byLoginNoThrow = val2.SiteUsers.GetByLoginNoThrow(value);
				if (byLoginNoThrow != null && (SPPersistedObject)null != (SPPersistedObject)(object)SPUserSettingsProviderManager.Local)
				{
					SPUserSettingsProvider userSettingsProvider = val.WebApplication.UserSettingsProvider;
					if (userSettingsProvider != null && userSettingsProvider.IsValid())
					{
						object providerContext = userSettingsProvider.GetProviderContext(byLoginNoThrow);
						text = userSettingsProvider.GetUserSettingsEditorUri(providerContext, byLoginNoThrow, new Uri(value2));
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					HLinkSettingsEditorPage.NavigateUrl = text;
				}
				else
				{
					HLinkSettingsEditorPage.Visible = false;
				}
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		HLinkSettingsEditorPage.Visible = false;
	}
}
