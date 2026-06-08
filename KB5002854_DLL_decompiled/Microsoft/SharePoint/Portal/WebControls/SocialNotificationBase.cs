using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class SocialNotificationBase : UserControl, INamingContainer, IDesignTimeHtmlProvider
{
	private bool CheckUserAccess { get; set; }

	internal SocialItemType AvailableSocialItemType { get; set; }

	protected string NotificationMessageFormat { get; set; }

	protected string TagsAndNotesHasClusteredImgStyle { get; set; }

	internal string ILikeItAttr => " href=\"javascript:;\" onclick=\"" + AddQuickTagFunction + "();\" title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7770)) + "\" ";

	internal string TagsAndNotesAttr => " href=\"javascript:;\" onclick=\"" + BuildOpenTRCScript() + "\" onmouseover=\"" + GetSocialNotificationFunction + "();\" title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7768)) + "\" ";

	private string AddQuickTagFunction => ClientID + "_AddQuickTag";

	private string GetSocialNotificationFunction => ClientID + "_GetSocialNotification";

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SocialControlHelper.IsLegacyUIVersion || SocialControlHelper.IsDeprecateTagsAndNotesUIOn)
		{
			Visible = false;
			return;
		}
		CheckUserAccess = SocialControlHelper.CheckUserAccess;
		AvailableSocialItemType = SocialControlHelper.AvailableSocialItemType;
		if (!CheckUserAccess || AvailableSocialItemType == SocialItemType.None)
		{
			Visible = false;
		}
	}

	private string BuildOpenTRCScript()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SocialItemUrlNormalizer.GetPageRawUri(Context).AbsoluteUri);
		string function = "function() { TagDialogOpener.Open('" + text + "', document.title, '0'); }";
		string scriptFile = "SocialData.js";
		string type = "TagDialogOpener";
		string result = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(function, scriptFile, type);
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		return result;
	}

	private void BuildAddQuickTagScript()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SocialItemUrlNormalizer.GetPageRawUri(Context).AbsoluteUri);
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, NotificationMessageFormat, new object[1] { StringResourceManager.GetString((LocStringId)7771) }));
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, NotificationMessageFormat, new object[1] { StringResourceManager.GetString((LocStringId)7772) }));
		string text4 = "SocialData.js";
		string text5 = "SocialQuickTag";
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		debugStringBuilder.AppendLine("function " + AddQuickTagFunction + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("SafeRunFunction(function () {");
		debugStringBuilder.AppendLine("    var o = new SocialQuickTag('" + ClientID + "');");
		debugStringBuilder.AppendLine("    o.url = '" + text + "';");
		debugStringBuilder.AppendLine("    o.title = document.title;");
		debugStringBuilder.AppendLine("    o.tagged_text = '" + text2 + "';");
		debugStringBuilder.AppendLine("    o.failure_text = '" + text3 + "';");
		if (!string.IsNullOrEmpty(TagsAndNotesHasClusteredImgStyle))
		{
			debugStringBuilder.AppendLine("    o.replaceImg_style = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(TagsAndNotesHasClusteredImgStyle) + "';");
		}
		debugStringBuilder.AppendLine("    o.AddQuickTag(0);}, '" + text4 + "', '" + text5 + "');");
		debugStringBuilder.AppendLine("}");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), AddQuickTagFunction, debugStringBuilder.ToString());
	}

	private void BuildGetSocialNotificationScript()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SocialItemUrlNormalizer.GetPageRawUri(Context).AbsoluteUri);
		string text2 = "SocialData.js";
		string text3 = "SocialTagsAndNotes";
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		debugStringBuilder.AppendLine("function " + GetSocialNotificationFunction + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("SafeRunFunction(function () {");
		debugStringBuilder.AppendLine("    var o = new SocialTagsAndNotes('" + ClientID + "');");
		debugStringBuilder.AppendLine("    o.url = '" + text + "';");
		debugStringBuilder.AppendLine("    o.tooltip = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7768)) + "';");
		debugStringBuilder.AppendLine("    o.notify_text = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7767)) + "';");
		if (!string.IsNullOrEmpty(TagsAndNotesHasClusteredImgStyle))
		{
			debugStringBuilder.AppendLine("    o.replaceImg_style = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(TagsAndNotesHasClusteredImgStyle) + "';");
		}
		debugStringBuilder.AppendLine("    o.GetSocialNotification();}, '" + text2 + "', '" + text3 + "');");
		debugStringBuilder.AppendLine("}");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), GetSocialNotificationFunction, debugStringBuilder.ToString());
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible)
		{
			ScriptLink.RegisterOnDemand(Page, "SocialData.js", false);
			EnsureChildControls();
			BuildAddQuickTagScript();
			BuildGetSocialNotificationScript();
		}
	}

	public string GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		Render(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}
}
