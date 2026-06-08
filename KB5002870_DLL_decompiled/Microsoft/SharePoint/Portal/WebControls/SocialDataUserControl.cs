using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SocialDataUserControl : UserControl, ICallbackEventHandler, INamingContainer, IDesignTimeHtmlProvider
{
	internal sealed class QuickTagRequestInternal
	{
		public string listid { get; set; }

		public string itemids { get; set; }

		public QuickTag id { get; set; }
	}

	private string callbackRequest;

	private bool CheckUserAccess { get; set; }

	private SocialItemType AvailableSocialItemType { get; set; }

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SocialControlHelper.IsDeprecateTagsAndNotesUIOn)
		{
			Visible = false;
			return;
		}
		CheckUserAccess = SocialControlHelper.CheckUserAccess;
		AvailableSocialItemType = SocialControlHelper.AvailableSocialItemType;
		if (!CheckUserAccess || AvailableSocialItemType == SocialItemType.None || !SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		EnsureChildControls();
		ScriptLink.RegisterOnDemand(Page, "SP.UI.SocialRibbon.js", false);
		SetJavascript();
	}

	private void SetJavascript()
	{
		ScriptLink.RegisterOnDemand(Page, "SocialData.js", false);
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		string text = StringResourceManager.GetString((LocStringId)7669);
		string text2 = StringResourceManager.GetString((LocStringId)7579);
		string text3 = StringResourceManager.GetString((LocStringId)7742);
		string format = StringResourceManager.GetString((LocStringId)7582);
		string text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, format, new object[3] { text, text2, text3 }));
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function GetPageNormalizedUrl()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    alert('" + text4 + "');");
		debugStringBuilder.AppendLine("    return document.location.href;");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		string text5 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript("_OpenTagDialogInternal", "SocialData.js", "TagDialogOpener");
		string text6 = SPHttpUtility.EcmaScriptStringLiteralEncode(SocialItemUrlNormalizer.GetPageRawUri(Context).AbsoluteUri);
		debugStringBuilder.AppendLine("var _openTagDialog_DialogUrl = '';");
		debugStringBuilder.AppendLine("var _openTagDialog_PageUrl = '';");
		debugStringBuilder.AppendLine("function OpenTagDialog(dialogUrl)");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    _openTagDialog_DialogUrl = dialogUrl;");
		debugStringBuilder.AppendLine("    _openTagDialog_PageUrl = '" + text6 + "';");
		debugStringBuilder.AppendLine("    " + text5);
		debugStringBuilder.AppendLine("}");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "SocialDataUserUrl", debugStringBuilder.ToString());
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			RegisterRibbonScript();
		}
	}

	private void RegisterRibbonScript()
	{
		string text = ClientID + GetType().Name;
		if (SPPageContentManager.IsStartupScriptRegistered(Page, text))
		{
			return;
		}
		string text2 = bool.FalseString.ToLowerInvariant();
		if ((AvailableSocialItemType & SocialItemType.NoteBoard) != 0)
		{
			text2 = bool.TrueString.ToLowerInvariant();
		}
		string text3 = bool.FalseString.ToLowerInvariant();
		if ((AvailableSocialItemType & SocialItemType.Tag) != 0)
		{
			text3 = bool.TrueString.ToLowerInvariant();
		}
		string text4 = "undefined";
		if (SPContext.Current != null)
		{
			_ = SPContext.Current.ListId;
			Guid listId = SPContext.Current.ListId;
			if (listId != Guid.Empty)
			{
				text4 = listId.ToString("B");
			}
		}
		string value = string.Empty;
		if (Page is ThoughtViewerControl)
		{
			value = "var ribbon = new Object();";
		}
		string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "Sys.Serialization.JavaScriptSerializer.serialize(request)", "Function.createDelegate(ribbonComponent, ribbonComponent._OnSucceededCallback)", "notificationId", "Function.createDelegate(ribbonComponent, ribbonComponent._OnFailedCallback)", useAsync: true);
		string text5 = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7771));
		string text6 = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7772));
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		debugStringBuilder.AppendLine("ExecuteOrDelayUntilScriptLoaded(function() {");
		debugStringBuilder.AppendLine("    InitializeSocialRibbonComponentWrapper('" + ClientID + "', " + text2 + ", " + text3 + ", '" + text4 + "', '" + WCUtil.EcmaText(htmlEncode: true, (LocStringId)7753) + "', '" + WCUtil.EcmaText(htmlEncode: true, (LocStringId)7754) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPAlternateUrl.ContextUri.ToString()) + "', '" + text5 + "', '" + text6 + "', '" + WCUtil.EcmaText(htmlEncode: true, (LocStringId)7753) + "', function() { " + callbackEventReference + " });");
		debugStringBuilder.AppendLine("}, 'socialdata.js');");
		debugStringBuilder.AppendLine(value);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), text, debugStringBuilder.ToString());
	}

	public void RaiseCallbackEvent(string value)
	{
		callbackRequest = value;
	}

	private static void AddQuickTagToListItem(QuickTagRequestInternal req)
	{
		if (string.IsNullOrEmpty(req.itemids) || string.IsNullOrEmpty(req.listid))
		{
			return;
		}
		string[] array = req.itemids.Split(',');
		SocialTagManager socialTagManager = new SocialTagManager();
		CultureInfo culrure = ((SPContext.Current == null || SPContext.Current.Web == null) ? null : new CultureInfo(checked((int)SPContext.Current.Web.RegionalSettings.LocaleId)));
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (long.TryParse(text, out var _))
			{
				SocialListItemHandler socialListItemHandler = new SocialListItemHandler(req.listid, text);
				if (socialListItemHandler.IsItemAvailable)
				{
					Uri itemUrl = socialListItemHandler.ItemUrl;
					string itemName = socialListItemHandler.ItemName;
					socialTagManager.AddQuickTag(req.id, itemUrl, itemName, culrure);
				}
			}
		}
	}

	public string GetCallbackResult()
	{
		string result = null;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		QuickTagRequestInternal req = javaScriptSerializer.Deserialize<QuickTagRequestInternal>(callbackRequest);
		AddQuickTagToListItem(req);
		return result;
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
