using System;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPPageContentManager
{
	public static void RegisterStartupScript(Page page, Type type, string key, string script)
	{
		ScriptManager.RegisterStartupScript(page, type, key, script, addScriptTags: true);
	}

	public static void RegisterStartupScript(Control ctrl, Type type, string key, string script)
	{
		ScriptManager.RegisterStartupScript(ctrl, type, key, script, addScriptTags: true);
	}

	public static void RegisterClientScriptBlock(Page page, Type type, string key, string script)
	{
		ScriptManager.RegisterClientScriptBlock(page, type, key, script, addScriptTags: true);
	}

	public static void RegisterClientScriptBlock(Control ctrl, Type type, string key, string script)
	{
		ScriptManager.RegisterClientScriptBlock(ctrl, type, key, script, addScriptTags: true);
	}

	public static void RegisterOnSubmitStatement(Page page, Type type, string key, string script)
	{
		ScriptManager.RegisterOnSubmitStatement(page, type, key, script);
	}

	public static void RegisterOnSubmitStatement(Control ctrl, Type type, string key, string script)
	{
		ScriptManager.RegisterOnSubmitStatement(ctrl, type, key, script);
	}

	public static void RegisterArrayDeclaration(Page page, string arrayName, string arrayValue)
	{
		ScriptManager.RegisterArrayDeclaration(page, arrayName, arrayValue);
	}

	public static void RegisterArrayDeclaration(Control ctrl, string arrayName, string arrayValue)
	{
		ScriptManager.RegisterArrayDeclaration(ctrl, arrayName, arrayValue);
	}

	public static void RegisterInlineStyle(Page page, Style style, string selector)
	{
		if (page != null && page.Header != null)
		{
			page.Header.StyleSheet.CreateStyleRule(style, null, selector);
		}
	}

	public static bool IsStartupScriptRegistered(Page page, string key)
	{
		return ScriptManager.GetCurrent(page)?.GetRegisteredStartupScripts().Any((RegisteredScript rs) => rs.Key == key) ?? false;
	}

	public static bool IsStartupScriptRegistered(Page page, Type type, string key)
	{
		return ScriptManager.GetCurrent(page)?.GetRegisteredStartupScripts().Any((RegisteredScript rs) => rs.Key == key && rs.Type == type) ?? false;
	}

	public static bool IsClientScriptBlockRegistered(Page page, string key)
	{
		return ScriptManager.GetCurrent(page)?.GetRegisteredClientScriptBlocks().Any((RegisteredScript rs) => rs.Key == key) ?? false;
	}

	public static bool IsClientScriptBlockRegistered(Page page, Type type, string key)
	{
		return ScriptManager.GetCurrent(page)?.GetRegisteredClientScriptBlocks().Any((RegisteredScript rs) => rs.Key == key && rs.Type == type) ?? false;
	}

	public static bool IsOnSubmitStatementRegistered(Page page, string key)
	{
		return ScriptManager.GetCurrent(page)?.GetRegisteredOnSubmitStatements().Any((RegisteredScript rs) => rs.Key == key) ?? false;
	}

	public static bool IsOnSubmitStatementRegistered(Page page, Type type, string key)
	{
		return ScriptManager.GetCurrent(page)?.GetRegisteredOnSubmitStatements().Any((RegisteredScript rs) => rs.Key == key && rs.Type == type) ?? false;
	}

	public static void RegisterHiddenField(Page page, string hiddenFieldName, string hiddenFieldInitialValue)
	{
		ScriptManager.RegisterHiddenField(page, hiddenFieldName, hiddenFieldInitialValue);
	}

	public static void RegisterHiddenField(Control control, string hiddenFieldName, string hiddenFieldInitialValue)
	{
		ScriptManager.RegisterHiddenField(control, hiddenFieldName, hiddenFieldInitialValue);
	}

	public static void RegisterScriptFile(Page page, string name, bool localizable)
	{
		ScriptLink.Register(page, name, localizable);
	}

	public static void RegisterScriptFile(Page page, string name, bool localizable, bool defer, string language, string uiVersion)
	{
		ScriptLink.Register(page, name, localizable, defer, language, uiVersion);
	}

	public static void RegisterStyleFile(string cssRef)
	{
		CssRegistration.Register(cssRef);
	}

	public static void RegisterStyleFile(string cssRef, string conditionalExpression, bool revealToNonIE, string[] after, bool enableTheming, string uiVersion)
	{
		CssRegistrationRecord cssRegistrationRecord = new CssRegistrationRecord(null, cssRef, conditionalExpression, revealToNonIE, after);
		cssRegistrationRecord.EnableTheming = enableTheming;
		RegisterStyleFile(cssRegistrationRecord, uiVersion);
	}

	internal static void RegisterStyleFile(CssRegistrationRecord record, string uiVersion)
	{
		CssRegistration.Register(null, record, uiVersion);
	}

	public static void RegisterClientScriptInclude(Control control, Type type, string key, string url)
	{
		ScriptManager.RegisterClientScriptInclude(control, type, key, url);
	}
}
