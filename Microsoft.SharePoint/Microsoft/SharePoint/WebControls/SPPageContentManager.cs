using System;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200222C RID: 8748
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public static class SPPageContentManager
	{
		// Token: 0x0601577F RID: 87935 RVA: 0x008405F2 File Offset: 0x0083E7F2
		public static void RegisterStartupScript(Page page, Type type, string key, string script)
		{
			ScriptManager.RegisterStartupScript(page, type, key, script, true);
		}

		// Token: 0x06015780 RID: 87936 RVA: 0x008405FE File Offset: 0x0083E7FE
		public static void RegisterStartupScript(Control ctrl, Type type, string key, string script)
		{
			ScriptManager.RegisterStartupScript(ctrl, type, key, script, true);
		}

		// Token: 0x06015781 RID: 87937 RVA: 0x0084060A File Offset: 0x0083E80A
		public static void RegisterClientScriptBlock(Page page, Type type, string key, string script)
		{
			ScriptManager.RegisterClientScriptBlock(page, type, key, script, true);
		}

		// Token: 0x06015782 RID: 87938 RVA: 0x00840616 File Offset: 0x0083E816
		public static void RegisterClientScriptBlock(Control ctrl, Type type, string key, string script)
		{
			ScriptManager.RegisterClientScriptBlock(ctrl, type, key, script, true);
		}

		// Token: 0x06015783 RID: 87939 RVA: 0x00840622 File Offset: 0x0083E822
		public static void RegisterOnSubmitStatement(Page page, Type type, string key, string script)
		{
			ScriptManager.RegisterOnSubmitStatement(page, type, key, script);
		}

		// Token: 0x06015784 RID: 87940 RVA: 0x0084062D File Offset: 0x0083E82D
		public static void RegisterOnSubmitStatement(Control ctrl, Type type, string key, string script)
		{
			ScriptManager.RegisterOnSubmitStatement(ctrl, type, key, script);
		}

		// Token: 0x06015785 RID: 87941 RVA: 0x00840638 File Offset: 0x0083E838
		public static void RegisterArrayDeclaration(Page page, string arrayName, string arrayValue)
		{
			ScriptManager.RegisterArrayDeclaration(page, arrayName, arrayValue);
		}

		// Token: 0x06015786 RID: 87942 RVA: 0x00840642 File Offset: 0x0083E842
		public static void RegisterArrayDeclaration(Control ctrl, string arrayName, string arrayValue)
		{
			ScriptManager.RegisterArrayDeclaration(ctrl, arrayName, arrayValue);
		}

		// Token: 0x06015787 RID: 87943 RVA: 0x0084064C File Offset: 0x0083E84C
		public static void RegisterInlineStyle(Page page, Style style, string selector)
		{
			if (page != null && page.Header != null)
			{
				page.Header.StyleSheet.CreateStyleRule(style, null, selector);
			}
		}

		// Token: 0x06015788 RID: 87944 RVA: 0x00840688 File Offset: 0x0083E888
		public static bool IsStartupScriptRegistered(Page page, string key)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.GetRegisteredStartupScripts().Any<RegisteredScript>((RegisteredScript rs) => rs.Key == key);
		}

		// Token: 0x06015789 RID: 87945 RVA: 0x008406F8 File Offset: 0x0083E8F8
		public static bool IsStartupScriptRegistered(Page page, Type type, string key)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.GetRegisteredStartupScripts().Any<RegisteredScript>((RegisteredScript rs) => rs.Key == key && rs.Type == type);
		}

		// Token: 0x0601578A RID: 87946 RVA: 0x00840758 File Offset: 0x0083E958
		public static bool IsClientScriptBlockRegistered(Page page, string key)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.GetRegisteredClientScriptBlocks().Any<RegisteredScript>((RegisteredScript rs) => rs.Key == key);
		}

		// Token: 0x0601578B RID: 87947 RVA: 0x008407C8 File Offset: 0x0083E9C8
		public static bool IsClientScriptBlockRegistered(Page page, Type type, string key)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.GetRegisteredClientScriptBlocks().Any<RegisteredScript>((RegisteredScript rs) => rs.Key == key && rs.Type == type);
		}

		// Token: 0x0601578C RID: 87948 RVA: 0x00840828 File Offset: 0x0083EA28
		public static bool IsOnSubmitStatementRegistered(Page page, string key)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.GetRegisteredOnSubmitStatements().Any<RegisteredScript>((RegisteredScript rs) => rs.Key == key);
		}

		// Token: 0x0601578D RID: 87949 RVA: 0x00840898 File Offset: 0x0083EA98
		public static bool IsOnSubmitStatementRegistered(Page page, Type type, string key)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.GetRegisteredOnSubmitStatements().Any<RegisteredScript>((RegisteredScript rs) => rs.Key == key && rs.Type == type);
		}

		// Token: 0x0601578E RID: 87950 RVA: 0x008408DC File Offset: 0x0083EADC
		public static void RegisterHiddenField(Page page, string hiddenFieldName, string hiddenFieldInitialValue)
		{
			ScriptManager.RegisterHiddenField(page, hiddenFieldName, hiddenFieldInitialValue);
		}

		// Token: 0x0601578F RID: 87951 RVA: 0x008408E6 File Offset: 0x0083EAE6
		public static void RegisterHiddenField(Control control, string hiddenFieldName, string hiddenFieldInitialValue)
		{
			ScriptManager.RegisterHiddenField(control, hiddenFieldName, hiddenFieldInitialValue);
		}

		// Token: 0x06015790 RID: 87952 RVA: 0x008408F0 File Offset: 0x0083EAF0
		public static void RegisterScriptFile(Page page, string name, bool localizable)
		{
			ScriptLink.Register(page, name, localizable);
		}

		// Token: 0x06015791 RID: 87953 RVA: 0x008408FA File Offset: 0x0083EAFA
		public static void RegisterScriptFile(Page page, string name, bool localizable, bool defer, string language, string uiVersion)
		{
			ScriptLink.Register(page, name, localizable, defer, language, uiVersion);
		}

		// Token: 0x06015792 RID: 87954 RVA: 0x00840909 File Offset: 0x0083EB09
		public static void RegisterStyleFile(string cssRef)
		{
			CssRegistration.Register(cssRef);
		}

		// Token: 0x06015793 RID: 87955 RVA: 0x00840914 File Offset: 0x0083EB14
		public static void RegisterStyleFile(string cssRef, string conditionalExpression, bool revealToNonIE, string[] after, bool enableTheming, string uiVersion)
		{
			SPPageContentManager.RegisterStyleFile(new CssRegistrationRecord(null, cssRef, conditionalExpression, revealToNonIE, after)
			{
				EnableTheming = new bool?(enableTheming)
			}, uiVersion);
		}

		// Token: 0x06015794 RID: 87956 RVA: 0x00840941 File Offset: 0x0083EB41
		internal static void RegisterStyleFile(CssRegistrationRecord record, string uiVersion)
		{
			CssRegistration.Register(null, record, uiVersion);
		}

		// Token: 0x06015795 RID: 87957 RVA: 0x0084094B File Offset: 0x0083EB4B
		public static void RegisterClientScriptInclude(Control control, Type type, string key, string url)
		{
			ScriptManager.RegisterClientScriptInclude(control, type, key, url);
		}
	}
}
