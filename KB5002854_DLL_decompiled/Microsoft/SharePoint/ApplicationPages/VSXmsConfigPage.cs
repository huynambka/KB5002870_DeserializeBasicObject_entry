using System;
using System.Globalization;
using System.Security;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.MobileMessage;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class VSXmsConfigPage : DialogAdminPageBase, ICallbackEventHandler
{
	private const string SmsTestServiceInfoTemplate = "\r\n            function SmsTestServiceInfo()\r\n            {{\r\n                var url = document.getElementById('{0}');\r\n                var userId = document.getElementById('{1}');\r\n                var password = document.getElementById('{2}');\r\n                var arg = 'service|' + url.value + '|' + userId.value + '|' + password.value;\r\n                {4};\r\n                var button = document.getElementById('{3}');\r\n                button.disabled = true;\r\n\r\n                var statusReport = document.getElementById('StatusReport');\r\n                if (statusReport != null)\r\n                {{\r\n                    setInnerText(statusReport, '{5}');\r\n                    statusReport.style.verticalAlign = 'middle';\r\n                    statusReport.style.color ='black';\r\n                }}\r\n\r\n                ShowProgressIcon(statusReport);\r\n            }}\r\n\r\n            function ShowProgressIcon(statusReport)\r\n            {{\r\n              var parentNode = statusReport.parentNode;\r\n\r\n              var progressImage = document.getElementById('ProgressImageId');\r\n              if (progressImage == null && parentNode != null)\r\n              {{\r\n                progressImage = document.createElement('img');\r\n                progressImage.id = 'ProgressImageId';\r\n                parentNode.insertBefore(progressImage, statusReport);\r\n              }}\r\n\r\n              if (progressImage != null)\r\n              {{\r\n                progressImage.src = '/_layouts/Images/progress-circle-24.gif';\r\n                progressImage.style.verticalAlign = 'middle';\r\n              }}\r\n            }}\r\n            \r\n            ";

	private const string OnSmsTestServiceInfoCompleteTemplate = "\r\n            function OnSmsTestServiceInfoComplete(rvalue, context)\r\n            {{\r\n                HideProgressIcon();\r\n                \r\n                var text;\r\n                var reqStatusArray = String(rvalue).split(\"|\");\r\n\r\n                var statusReport = document.getElementById('StatusReport');\r\n                if (reqStatusArray.length < 2)\r\n                {{\r\n                    text = '{2}';\t\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n                    \r\n                var text = reqStatusArray[1];\r\n                if (reqStatusArray[0] == '0')\r\n                {{\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n                else if (reqStatusArray[0] == '1')\r\n                {{\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n                else if (reqStatusArray[0] == '2')\r\n                {{\r\n                    SetReport(statusReport, text, 'green', '');\r\n                }}\r\n                else\r\n                {{\r\n                    text = '{2}';\t\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n\r\n                var url = document.getElementById('{0}');\r\n                var button = document.getElementById('{1}');\r\n                button.disabled = url.value.trim().length == 0;\r\n            }}\r\n\r\n            function HideProgressIcon()\r\n            {{\r\n              var progressImage = document.getElementById('ProgressImageId');\r\n              var parentNode = progressImage.parentNode;\r\n              if (progressImage != null && parentNode != null)\r\n              {{\r\n                parentNode.removeChild(progressImage);\r\n              }}\r\n            }}\r\n\r\n            function SetReport(statusReport, text, color, display)\r\n            {{\r\n                if (statusReport != null)\r\n                {{\r\n                    setInnerText(statusReport, text);\r\n                    statusReport.style.display = display;\r\n                    statusReport.style.color = color;\r\n                }}\r\n            }}\r\n            \r\n            ";

	protected TextBox SmsServiceUrl;

	protected Button SmsTestService;

	protected TextBox SmsUserId;

	protected TextBox SmsPassword;

	protected HiddenField SmsPasswordChanged;

	protected Button BtnSubmit;

	protected WebApplicationSelector Selector;

	private string SPStatus;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Page.SetFocus(SmsServiceUrl);
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null && SaveAccountSettings(currentItem))
		{
			EndOperation(0);
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		InitPageControls(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
	}

	protected override void OnPreRender(EventArgs e)
	{
		RegisterClientSideScripts();
		base.OnPreRender(e);
	}

	private void RegisterClientSideScripts()
	{
		Type type = GetType();
		RegisterSmsScripts(type);
	}

	private void RegisterSmsScripts(Type owner)
	{
		string text = null;
		string text2 = null;
		text = "OnAccountSettingsChanged";
		SmsServiceUrl.Attributes["onkeydown"] = string.Format(CultureInfo.InvariantCulture, "{0}();", new object[1] { text });
		SmsUserId.Attributes["onkeydown"] = string.Format(CultureInfo.InvariantCulture, "{0}();", new object[1] { text });
		text = "SmsTestServiceInfo";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, owner, text))
		{
			string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "arg", "OnSmsTestServiceInfoComplete", "");
			text2 = string.Format(CultureInfo.InvariantCulture, "\r\n            function SmsTestServiceInfo()\r\n            {{\r\n                var url = document.getElementById('{0}');\r\n                var userId = document.getElementById('{1}');\r\n                var password = document.getElementById('{2}');\r\n                var arg = 'service|' + url.value + '|' + userId.value + '|' + password.value;\r\n                {4};\r\n                var button = document.getElementById('{3}');\r\n                button.disabled = true;\r\n\r\n                var statusReport = document.getElementById('StatusReport');\r\n                if (statusReport != null)\r\n                {{\r\n                    setInnerText(statusReport, '{5}');\r\n                    statusReport.style.verticalAlign = 'middle';\r\n                    statusReport.style.color ='black';\r\n                }}\r\n\r\n                ShowProgressIcon(statusReport);\r\n            }}\r\n\r\n            function ShowProgressIcon(statusReport)\r\n            {{\r\n              var parentNode = statusReport.parentNode;\r\n\r\n              var progressImage = document.getElementById('ProgressImageId');\r\n              if (progressImage == null && parentNode != null)\r\n              {{\r\n                progressImage = document.createElement('img');\r\n                progressImage.id = 'ProgressImageId';\r\n                parentNode.insertBefore(progressImage, statusReport);\r\n              }}\r\n\r\n              if (progressImage != null)\r\n              {{\r\n                progressImage.src = '/_layouts/Images/progress-circle-24.gif';\r\n                progressImage.style.verticalAlign = 'middle';\r\n              }}\r\n            }}\r\n            \r\n            ", SPHttpUtility.EcmaScriptStringLiteralEncode(SmsServiceUrl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(SmsUserId.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(SmsPassword.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(SmsTestService.ClientID), callbackEventReference, SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("XmsConnectToService", new object[0])));
			SPPageContentManager.RegisterClientScriptBlock(Page, owner, text, text2);
			SmsTestService.Attributes["onclick"] = string.Format(CultureInfo.InvariantCulture, "{0}();return false;", new object[1] { text });
		}
		text = "OnSmsTestServiceInfoComplete";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, owner, text))
		{
			text2 = string.Format(CultureInfo.InvariantCulture, "\r\n            function OnSmsTestServiceInfoComplete(rvalue, context)\r\n            {{\r\n                HideProgressIcon();\r\n                \r\n                var text;\r\n                var reqStatusArray = String(rvalue).split(\"|\");\r\n\r\n                var statusReport = document.getElementById('StatusReport');\r\n                if (reqStatusArray.length < 2)\r\n                {{\r\n                    text = '{2}';\t\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n                    \r\n                var text = reqStatusArray[1];\r\n                if (reqStatusArray[0] == '0')\r\n                {{\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n                else if (reqStatusArray[0] == '1')\r\n                {{\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n                else if (reqStatusArray[0] == '2')\r\n                {{\r\n                    SetReport(statusReport, text, 'green', '');\r\n                }}\r\n                else\r\n                {{\r\n                    text = '{2}';\t\r\n                    SetReport(statusReport, text, 'red', '');\r\n                }}\r\n\r\n                var url = document.getElementById('{0}');\r\n                var button = document.getElementById('{1}');\r\n                button.disabled = url.value.trim().length == 0;\r\n            }}\r\n\r\n            function HideProgressIcon()\r\n            {{\r\n              var progressImage = document.getElementById('ProgressImageId');\r\n              var parentNode = progressImage.parentNode;\r\n              if (progressImage != null && parentNode != null)\r\n              {{\r\n                parentNode.removeChild(progressImage);\r\n              }}\r\n            }}\r\n\r\n            function SetReport(statusReport, text, color, display)\r\n            {{\r\n                if (statusReport != null)\r\n                {{\r\n                    setInnerText(statusReport, text);\r\n                    statusReport.style.display = display;\r\n                    statusReport.style.color = color;\r\n                }}\r\n            }}\r\n            \r\n            ", new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(SmsServiceUrl.ClientID),
				SPHttpUtility.EcmaScriptStringLiteralEncode(SmsTestService.ClientID),
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("XmsConfigGeneralError", new object[0]))
			});
			SPPageContentManager.RegisterClientScriptBlock(Page, owner, text, text2);
		}
		SmsPassword.Attributes["onkeydown"] = string.Format(CultureInfo.InvariantCulture, "OnPasswordChanged({0});", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(SmsPasswordChanged.ClientID) });
	}

	public string GetCallbackResult()
	{
		return SPStatus;
	}

	public void RaiseCallbackEvent(string inputText)
	{
		SPStatus = string.Format(CultureInfo.InvariantCulture, "0|{0}", new object[1] { SPResource.GetString("XmsConfigGeneralError", new object[0]) });
		if (string.IsNullOrEmpty(inputText))
		{
			return;
		}
		char[] separator = new char[1] { '|' };
		string[] array = inputText.Split(separator, StringSplitOptions.None);
		if (array.Length >= 4 && array[0] == "service")
		{
			if (TestService(array[1], out var serviceStatus))
			{
				SecureString password = SPSecureString.FromString(array[3]);
				serviceStatus = TestUserCrentials(array[1], array[2], password);
				SPStatus = ((!string.IsNullOrEmpty(serviceStatus)) ? string.Format(CultureInfo.InvariantCulture, "1|{0}|{1}", new object[2]
				{
					SPResource.GetString("XmsInvalidUserPassword", new object[0]),
					serviceStatus
				}) : string.Format(CultureInfo.InvariantCulture, "2|{0}", new object[1] { SPResource.GetString("XmsConfigValidAccount", new object[0]) }));
			}
			else
			{
				SPStatus = string.Format(CultureInfo.InvariantCulture, "0|{0}|{1}", new object[2]
				{
					SPResource.GetString("XmsServiceIsUnavailable", new object[0]),
					serviceStatus
				});
			}
		}
	}

	private string TestUserCrentials(string serviceUrl, string userId, SecureString password)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		string text = string.Empty;
		string result = SPResource.GetString("XmsConfigGeneralError", new object[0]);
		try
		{
			SPMobileMessagingAccount val = new SPMobileMessagingAccount("Sms", serviceUrl, userId, password);
			val.UpdateServiceProvider();
			if (val.ServiceProvider != null && ((SPMobileMessageServiceResponse)val.ServiceProvider).IsValid && val.UpdateUserInfo())
			{
				result = string.Empty;
			}
		}
		catch (UriFormatException)
		{
			text = SPResource.GetString("XmsConfigUriError", new object[0]);
		}
		if (text.Length != 0)
		{
			result = text;
		}
		return result;
	}

	private bool TestService(string serviceUrl, out string serviceStatus)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		string text = string.Empty;
		serviceStatus = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPResource.GetString("XmsConfigGeneralError", new object[0]) });
		if (!IsValidServiceUrl(serviceUrl))
		{
			serviceStatus = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPResource.GetString("XmsConfigUriError", new object[0]) });
			return false;
		}
		try
		{
			serviceStatus = string.Empty;
			SPMobileMessagingAccount val = new SPMobileMessagingAccount("Sms", serviceUrl, string.Empty, SPSecureString.FromString(string.Empty));
			val.UpdateServiceProvider();
			if (val.ServiceProvider == null || !((SPMobileMessageServiceResponse)val.ServiceProvider).IsValid)
			{
				serviceStatus = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPResource.GetString("XmsConfigInvalidServiceProvider", new object[0]) });
			}
		}
		catch (UriFormatException)
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPResource.GetString("XmsConfigUriError", new object[0]) });
		}
		catch (InvalidOperationException)
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { SPResource.GetString("XmsConfigInvalidServiceProvider", new object[0]) });
		}
		if (text.Length != 0)
		{
			serviceStatus = text;
		}
		return string.IsNullOrEmpty(serviceStatus);
	}

	protected void SmsServiceUrl_ServerValidator(object sender, ServerValidateEventArgs e)
	{
		if (e != null)
		{
			e.IsValid = IsValidServiceUrl(SmsServiceUrl.Text.Trim());
		}
	}

	private void InitPageControls(SPWebApplication webApp)
	{
		if ((SPPersistedObject)(object)webApp != (SPPersistedObject)null)
		{
			ResetAccountSettings(webApp);
			LoadAccountSettings(webApp.OutboundSmsServiceAccount);
			SmsTestService.Enabled = false;
			BtnSubmit.Enabled = true;
		}
	}

	private void ResetAccountSettings(SPWebApplication webApp)
	{
		TextBox smsServiceUrl = SmsServiceUrl;
		TextBox smsUserId = SmsUserId;
		string text = (SmsPassword.Text = string.Empty);
		string text2 = (smsUserId.Text = text);
		smsServiceUrl.Text = text2;
		SmsPasswordChanged.Value = "false";
		SmsPassword.TextMode = TextBoxMode.Password;
		BtnSubmit.Enabled = false;
	}

	private void LoadAccountSettings(SPMobileMessagingAccount sAccount)
	{
		if (sAccount != null)
		{
			SmsServiceUrl.Text = sAccount.ServiceUrl;
			SmsUserId.Text = sAccount.UserId;
		}
	}

	private static bool IsValidServiceUrl(string serviceUrl)
	{
		Uri result = null;
		if (Uri.TryCreate(serviceUrl, UriKind.Absolute, out result))
		{
			return result.Scheme == Uri.UriSchemeHttps;
		}
		return false;
	}

	private static bool IsValidServiceUrl(string serviceUrl, out string errorText)
	{
		try
		{
			errorText = string.Empty;
			Uri uri = new Uri(serviceUrl, UriKind.Absolute);
			if (uri.Scheme != Uri.UriSchemeHttps)
			{
				errorText = SPResource.GetString("XmsConfigInvalidXmsSPUrlDetail", new object[0]);
			}
		}
		catch (UriFormatException ex)
		{
			errorText = ex.Message;
		}
		return string.IsNullOrEmpty(errorText);
	}

	private bool SaveAccountSettings(SPWebApplication webApp)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
		{
			return false;
		}
		string serviceUrl = SmsServiceUrl.Text.Trim();
		if (!string.IsNullOrEmpty(serviceUrl))
		{
			CodeToRunElevated val = null;
			string errorText = null;
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidServiceUrl(serviceUrl, out errorText))
			{
				stringBuilder.AppendFormat(SPResource.GetString("XmsConfigInvalidSmsSPUrl", new object[1] { errorText }));
				throw new SPException(stringBuilder.ToString());
			}
			SecureString password = null;
			string userId = SmsUserId.Text.Trim();
			SPMobileMessagingAccount outboundSmsServiceAccount = webApp.OutboundSmsServiceAccount;
			if (IsAccountSettingChanged(outboundSmsServiceAccount, serviceUrl, userId, SmsPasswordChanged))
			{
				password = SPSecureString.FromString(SmsPassword.Text.Trim());
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0027: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Expected O, but got Unknown
						webApp.UpdateSmsAccount(new SPMobileMessagingAccount(string.Empty, serviceUrl, userId, password));
						SmsPasswordChanged.Value = "false";
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
		}
		else
		{
			SecureString emptyPassword = SPSecureString.FromString(string.Empty);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Expected O, but got Unknown
				webApp.UpdateSmsAccount(new SPMobileMessagingAccount(string.Empty, string.Empty, string.Empty, emptyPassword));
			});
		}
		return true;
	}

	private bool IsAccountSettingChanged(SPMobileMessagingAccount account, string serviceUrl, string userId, HiddenField isPasswordDirty)
	{
		if (account == null)
		{
			return true;
		}
		if (serviceUrl.Equals(account.ServiceUrl, StringComparison.OrdinalIgnoreCase) && userId.Equals(account.UserId, StringComparison.OrdinalIgnoreCase))
		{
			return isPasswordDirty.Value.Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
