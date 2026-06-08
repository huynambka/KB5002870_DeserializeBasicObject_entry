using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MySiteWizardColleagueSuggestionsWebPart : WebPartLoc
{
	internal const string CHECKBOXID = "cbSources";

	internal const string FIELD_CONTACTSLIST_MAIL = "fclMail";

	internal const string FIELD_CONTACTSLIST_MSGR = "fclMsgr";

	internal const string FIELD_CONTACTSLIST_SEPARATOR = ";;";

	private const string FIELD_ERRORCODE_MAIL = "errMail";

	private const string FIELD_ERRORCODE_MSGR = "errMsgr";

	private const string ERRORCODE_NOACTIVEX = "-1";

	private const string ERRORCODE_UNKNOWNEXCEPTION = "-2";

	private const string ERRORCODE_OLDACTIVEX = "-3";

	private const uint ERRORCODE_MSGR_NOT_FOUND = 2147484929u;

	private const uint ERRORCODE_MSGR_ERROR = 2147484930u;

	private const uint ERRORCODE_MSGR_OFFLINE = 2147484931u;

	private const uint ERRORCODE_OLK_NOT_FOUND = 2147485185u;

	private const uint ERRORCODE_ERR_DATA = 2147485441u;

	private const uint ERRORCODE_ERR_URLMISMATCH = 2147485442u;

	private bool m_bHasErroredOut;

	private bool m_bHasOutlookError;

	private bool m_bHasIMError;

	public bool HasOutlookError => m_bHasOutlookError;

	public bool HasIMError => m_bHasIMError;

	private void RenderError(string errorCode)
	{
		if (errorCode != null && errorCode.Length != 0 && !m_bHasErroredOut)
		{
			string text = null;
			switch (errorCode)
			{
			case "-1":
				text = StringResourceManager.GetString((LocStringId)4534);
				m_bHasErroredOut = true;
				break;
			case "-2":
				text = StringResourceManager.GetString((LocStringId)4535);
				m_bHasErroredOut = true;
				break;
			case "-3":
				text = StringResourceManager.GetString((LocStringId)4536);
				m_bHasErroredOut = true;
				break;
			}
			uint num = 0u;
			try
			{
				num = (uint)int.Parse(errorCode, NumberFormatInfo.CurrentInfo);
			}
			catch
			{
			}
			switch (num)
			{
			case 2147485442u:
				text = StringResourceManager.GetString((LocStringId)4538);
				m_bHasErroredOut = true;
				break;
			case 2147484929u:
				text = StringResourceManager.GetString((LocStringId)4537);
				m_bHasIMError = true;
				break;
			case 2147484930u:
				text = StringResourceManager.GetString((LocStringId)4539);
				m_bHasIMError = true;
				break;
			case 2147484931u:
				text = StringResourceManager.GetString((LocStringId)4540);
				m_bHasIMError = true;
				break;
			case 2147485185u:
				text = StringResourceManager.GetString((LocStringId)4541);
				m_bHasOutlookError = true;
				break;
			case 2147485441u:
				text = StringResourceManager.GetString((LocStringId)4535);
				break;
			}
			if (text == null)
			{
				text = StringResourceManager.GetString((LocStringId)4535);
				m_bHasErroredOut = true;
			}
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "suggestions_error", errorCode);
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "errMail", (SPRequestParameterSource)1);
		string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "errMsgr", (SPRequestParameterSource)1);
		((Control)(object)this).Page.EnableEventValidation = false;
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "fclMail", (string)null);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "fclMsgr", (string)null);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "errMail", value);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "errMsgr", value2);
		PrivacyPolicyManager instance = PrivacyPolicyManager.GetInstance();
		_ = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesOnMySite];
		_ = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesRecommendations];
		if (!m_bHasErroredOut)
		{
			RenderError(value);
		}
		if (!m_bHasErroredOut)
		{
			RenderError(value2);
		}
		base.OnInit(sender, e);
	}

	protected string GetInitScript()
	{
		bool flag = true;
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (!((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)68719476736L) || !UserProfileGlobal.IsWindowsAuth())
		{
			flag = false;
		}
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1735));
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(((IPersonalPage)((Control)(object)this).Page).PersonalSiteUrl));
		return "\r\n    var objPersonalSite = null;\r\n    var mailErr = document.forms[0].elements['" + SPHttpUtility.EcmaScriptStringLiteralEncode("errMail") + "'];\r\n    var msgrErr = document.forms[0].elements['" + SPHttpUtility.EcmaScriptStringLiteralEncode("errMsgr") + "'];\r\n    var mailResults = document.forms[0].elements['" + SPHttpUtility.EcmaScriptStringLiteralEncode("fclMail") + "'];\r\n    var msgrResults = document.forms[0].elements['" + SPHttpUtility.EcmaScriptStringLiteralEncode("fclMsgr") + "'];\r\n" + (flag ? ("\r\n    function parseOneSuggestionSource(variant, fldError, fldResult)\r\n    {\r\n        var separator = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(";;") + "';\r\n\r\n        fldResult.value = '';\r\n        if(typeof(variant) == 'number') {\r\n            fldError.value = variant;\r\n        }\r\n        else {\r\n            var vbArr = new VBArray(variant);\r\n            var jsArr = vbArr.toArray(); \r\n            for(var i = vbArr.lbound(); i <= vbArr.ubound(); i++) {\r\n                try { fldResult.value += jsArr[i] + separator; } catch (e) {}\r\n            }\r\n        }    \r\n    }\r\n\r\n    try\r\n    {\r\n        objPersonalSite = new ActiveXObject('PortalConnect12.PersonalSite.1');\r\n    }\r\n    catch (e) {\r\n        mailErr.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("-1") + "';\r\n        msgrErr.value = mailErr.value;\r\n    }\r\n\r\n    try \r\n    {\r\n        if (objPersonalSite != null) {\r\n            var isError = 0;\r\n            var gcArr;\r\n            try {\r\n                var state = objPersonalSite.IsPersonalSite('" + text2 + "');\r\n                if (state == 1 || state == 3) {\r\n                    var click = objPersonalSite.SetPersonalSite('" + text + "', '" + text2 + "');\r\n                }\r\n                try {\r\n                    gcArr = objPersonalSite.GetContacts('" + text2 + "');\r\n                    if(typeof(gcArr) == 'number')\r\n                        isError = 1;\r\n                }\r\n                catch (e) {\r\n                    gcArr = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("-3") + "';\r\n                    isError = 1;\r\n                }\r\n            }\r\n            catch (e) {\r\n                isError = 1;\r\n            }    \r\n        \r\n            if (isError == 1) {\r\n                mailErr.value = gcArr;\r\n                msgrErr.value = mailErr.value;\r\n            }\r\n            else { // load contact arrays\r\n                var vbArrOfArr = new VBArray(gcArr);\r\n                var jsArrOfArr = vbArrOfArr.toArray();\r\n    \r\n                parseOneSuggestionSource(jsArrOfArr[0], msgrErr, msgrResults);\r\n                parseOneSuggestionSource(jsArrOfArr[1], mailErr, mailResults);\r\n            }\r\n\r\n        }\r\n    }\r\n    catch (e) {\r\n        mailErr.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("-2") + "';\r\n        msgrErr.value = mailErr.value;\r\n    }\r\n    ") : "") + "\r\n    document.forms[0].submit();\r\n";
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		PrivacyPolicyManager instance = PrivacyPolicyManager.GetInstance();
		PrivacyPolicyItem privacyPolicyItem = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesOnMySite];
		PrivacyPolicyItem privacyPolicyItem2 = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesRecommendations];
		if (privacyPolicyItem.PrivacyPolicy != PrivacyPolicy.Disabled && privacyPolicyItem2.PrivacyPolicy != PrivacyPolicy.Disabled)
		{
			if (!HttpContext.Current.Request.Browser.ActiveXControls)
			{
				m_bHasOutlookError = true;
				m_bHasIMError = true;
			}
			if (!((Control)(object)this).Page.IsPostBack)
			{
				string initScript = GetInitScript();
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(MySiteWizardColleagueSuggestionsWebPart), "ClientSuggestionActiveX", initScript);
			}
			((WebPart)this).OnPreRender(e);
		}
	}
}
