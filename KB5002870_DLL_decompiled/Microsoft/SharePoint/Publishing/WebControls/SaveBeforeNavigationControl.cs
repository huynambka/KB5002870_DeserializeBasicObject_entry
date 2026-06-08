using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SaveBeforeNavigationControl : WebControl, ICallbackEventHandler
{
	private const string CallbackSuccess = "save succeeded";

	internal const string SaveSucceededField = "SBN_SaveSucceededField";

	internal const string SaveSucceededRequestDigest = "SBN_SaveSucceededRequestDigest";

	private const string FormDigestName = "__REQUESTDIGEST";

	private const string TextFieldType = "Text";

	private const string OnBeforeUnloadHandlerName = "cms_handleOnBeforeUnload";

	private const string CallbackHandler = "var g_recentCallBackResult = \"\";function SBN_CallBackHandler(callBackResult){g_recentCallBackResult = callBackResult;}";

	private const string ShowSavingMessage = "function ShowContentSavingBusyMessage(dspMsg){if(dspMsg){window.status=L_statusSaving;}else{window.status='';}}";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ICallbackEventHandler.RaiseCallbackEvent(string inputEventArgument)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICallbackEventHandler.GetCallbackResult()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_02de: Expected O, but got Unknown
		try
		{
			if ((int)ConsoleUtilities.FormContextMode != 2 || WebPartManager.GetCurrentWebPartManager(Page).Personalization.Scope != PersonalizationScope.Shared)
			{
				ULS.SendTraceTag(913275185u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Client AutoSave: No save because the page was not in edit mode: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				return "save succeeded";
			}
			Page.Validate();
			if (!Page.IsValid)
			{
				ULS.SendTraceTag(913799027u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Client AutoSave: Failed to save due to page validation");
				string resourceName = ((SPUtility.ContextCompatibilityLevel >= 15) ? "SaveBeforeNavigateValidationErrorEncounteredWarning15" : "SaveBeforeNavigateValidationErrorEncounteredWarning");
				return SPHttpUtility.NoEncode(Resources.GetString(resourceName));
			}
			ULS.SendTraceTag(913274996u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Client AutoSave: Page Validation succeeded: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			SPContext context = SPContext.GetContext(HttpContext.Current);
			SPItem item = context.Item;
			SPListItem val = (SPListItem)(object)((item is SPListItem) ? item : null);
			if (val != null)
			{
				if (!(ConsoleContext.AuthoringItemVersion == ConsoleContext.CurrentItemVersion))
				{
					ULS.SendTraceTag(913799026u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Client AutoSave: Current page not saved due to version conflict: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					return SPHttpUtility.NoEncode(Resources.GetString("ErrorFileVersionConflict"));
				}
				string text = ConsoleContext.CurrentItemVersion;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						text = checked(int.Parse(text, CultureInfo.InvariantCulture) + 1).ToString(CultureInfo.InvariantCulture);
						ULS.SendTraceTag(913274997u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Client AutoSave: New current list item version successfully set: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					}
					catch (FormatException)
					{
						text = string.Empty;
						ULS.SendTraceTag(913274998u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Client AutoSave: List item version was not an integer: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					}
					catch (OverflowException)
					{
						text = string.Empty;
						ULS.SendTraceTag(913274999u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Client AutoSave: List item version overflow: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					}
				}
				val.Properties["SBN_SaveSucceededField"] = text;
				val.Properties["SBN_SaveSucceededRequestDigest"] = HttpContext.Current.Request.Form.Get("__REQUESTDIGEST");
				((SPItem)val).Update();
				ULS.SendTraceTag(913275000u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Client AutoSave: Current page saved: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleContext.AuthoringItemVersion = ConsoleContext.CurrentItemVersion;
			}
			else
			{
				ULS.SendTraceTag(913275002u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Client AutoSave: Save failed; List Item is null: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(913799028u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Client AutoSave: Failed to save page: {0}", ((Exception)(object)ex4).Message);
			return SPHttpUtility.NoEncode(Resources.GetFormattedString("ConsoleSaveErrorMessageWithException", ((Exception)(object)ex4).Message));
		}
		return "save succeeded";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!Visible)
		{
			return;
		}
		try
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached != null && !string.IsNullOrEmpty(contextualListItemCached.SaveSucceededField) && !string.IsNullOrEmpty(contextualListItemCached.SaveSucceededRequestDigest) && contextualListItemCached.SaveSucceededRequestDigest.ToString() == HttpContext.Current.Request.Form.Get("__REQUESTDIGEST"))
			{
				ConsoleContext.AuthoringItemVersion = contextualListItemCached.SaveSucceededField.ToString();
				ULS.SendTraceTag(926442347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Client AutoSave: Control loaded in context of a successful previous save: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			else
			{
				ULS.SendTraceTag(926442348u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Client AutoSave: Control loaded outside context of a recent save: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(926442349u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Client AutoSave: Problem occurred loading properties of the current list item: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (!Visible)
		{
			return;
		}
		bool flag = ConsoleUtilities.IsCheckedOutToCurrentUser(ConsoleUtilities.ContextualFile);
		if ((int)ConsoleUtilities.FormContextMode == 2)
		{
			string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "''", "SBN_CallBackHandler", null, useAsync: false);
			string text = "\r\nvar __xmlHttpRequest = window.XMLHttpRequest;\r\nfunction MakeCallbacksSynchronous()\r\n{\r\n    window.XMLHttpRequest = XMLHttpRequest = function() {\r\n        var _xmlHttp = null;\r\n        if (!__xmlHttpRequest) {\r\n            try {\r\n                _xmlHttp = new ActiveXObject('Microsoft.XMLHTTP');\r\n            }\r\n            catch(ex) {}\r\n        }\r\n        else {\r\n            _xmlHttp = new __xmlHttpRequest();\r\n        }\r\n        \r\n        if (!_xmlHttp) return null;\r\n        \r\n        this.abort = function() {return _xmlHttp.abort();}\r\n\r\n        this.getAllResponseHeaders = function() {return _xmlHttp.getAllResponseHeaders();}\r\n        this.getResponseHeader = function(header) {return _xmlHttp.getResponseHeader(header);}\r\n        this.open = function(method, url, async, user, password) {\r\n            return _xmlHttp.open(method, url, false, user, password);\r\n        }\r\n        this.send = function(body) {\r\n            _xmlHttp.timeout = 15000;\r\n            _xmlHttp.send(body);\r\n            this.readyState = _xmlHttp.readyState;\r\n            this.responseBody = _xmlHttp.responseBody;\r\n            this.responseStream = _xmlHttp.responseStream;\r\n            this.responseText = _xmlHttp.responseText;\r\n            this.responseXML = _xmlHttp.responseXML;\r\n            this.status = _xmlHttp.status;\r\n            this.statusText = _xmlHttp.statusText;\r\n            this.onreadystatechange();\r\n        }\r\n        this.setRequestHeader = function(name, value) {return _xmlHttp.setRequestHeader(name, value);}\r\n    }\r\n}\r\nfunction ResetCallbackMode()\r\n{\r\n   if (__xmlHttpRequest != null)\r\n   {\r\n        window.XMLHttpRequest = __xmlHttpRequest;\r\n   }\r\n}\r\n";
			text += "function cms_handleOnBeforeUnload()\n{\n  if (g_bWarnBeforeLeave && browseris.ie6up) {\n";
			if (!flag)
			{
				text = text + "  if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("SaveBeforeNavigateNotCheckedOutWarning")) + "')) {\n";
			}
			string resourceName = (SPUtility.IsCompatibilityLevel15Up ? "SaveBeforeNavigateUnknownErrorEncounteredWarning15" : "SaveBeforeNavigateUnknownErrorEncounteredWarning");
			string text2 = text;
			text = text2 + "    MakeCallbacksSynchronous();\n    g_recentCallBackResult = \"\";\n    ShowContentSavingBusyMessage(true);\n    __theFormPostData = \"\";\n    _spSuppressFormOnSubmitWrapper = true;\n    try {\n        WebForm_OnSubmit();\n        event.returnValue = undefined;\n    }\n    finally {\n        _spSuppressFormOnSubmitWrapper = false;\n    }\n    WebForm_InitCallback();\n    " + callbackEventReference + ";\n    ResetCallbackMode();\n    ShowContentSavingBusyMessage(false);\n    if (g_recentCallBackResult != \"save succeeded\")\n    {\n      g_bWarnBeforeLeave = true;      if (g_recentCallBackResult != \"\") {\n        var validationString = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("SaveBeforeNavigateErrorEncounteredWarning")) + "' + '  ' + g_recentCallBackResult;\n        return validationString;\n      }\n      else\n      {\n        return '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString(resourceName)) + "';\n      }\n    }\n    var saveComplete = document.forms['" + SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name) + "'].MSO_PageAlreadySaved;\n    if (saveComplete != null) {\n      saveComplete.value = \"1\";\n    }\n";
			if (!flag)
			{
				text += "  }\n";
			}
			text += "  }\n  g_bWarnBeforeLeave = false;\n}\n\n";
			string text3 = "\nwindow.onbeforeunload = cms_handleOnBeforeUnload;\n";
			string text4 = SPHttpUtility.NoEncode(text3 + text);
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SaveBeforeNavigationControl), "saveString", "L_statusSaving = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("SaveBeforeNavigateCurrentlySavingStatus")) + "';");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SaveBeforeNavigationControl), "unloadWarningLogic", text4);
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SaveBeforeNavigationControl), "callbackHandler", "var g_recentCallBackResult = \"\";function SBN_CallBackHandler(callBackResult){g_recentCallBackResult = callBackResult;}");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SaveBeforeNavigationControl), "showSavingMessage", "function ShowContentSavingBusyMessage(dspMsg){if(dspMsg){window.status=L_statusSaving;}else{window.status='';}}");
			ScriptLink.Register(Page, "EditingMenu.js", SPUtility.ContextCompatibilityLevel < 15);
			SPPageContentManager.RegisterOnSubmitStatement(Page, typeof(SaveBeforeNavigationControl), "disableUnloadSave", "g_bWarnBeforeLeave = false");
		}
		base.OnPreRender(e);
	}
}
