using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class RTE2PUEditor : UnsecuredLayoutsPageBase, ICallbackEventHandler
{
	protected TextBox storageHtml;

	protected TextBox viewHtml;

	protected TextBox restrictions;

	protected HiddenField validatedHtml;

	protected HiddenField isHtmlValid;

	protected HiddenField onlySaveHtml;

	protected CustomValidator htmlValidator;

	protected override void OnLoad(EventArgs args)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(args);
		RichImageSelector richImageSelector = new RichImageSelector();
		((Control)(object)this).Page.Controls.Add(richImageSelector);
		richImageSelector.RegisterGlobalClientScripts();
		((Control)(object)this).Page.Controls.Remove(richImageSelector);
		ReadHtmlEditorExtensionsConfigFile(((Control)(object)this).Page);
		RegisterCallbackScript();
	}

	protected void OkButtonClick(object sender, EventArgs e)
	{
	}

	protected void HtmlValidatorServerValidate(object source, ServerValidateEventArgs args)
	{
		args.IsValid = ValidateHtml(args.Value);
	}

	protected bool ValidateHtml(string html)
	{
		HtmlValidationContext htmlValidationContext = new HtmlValidationContext(restrictions.Text);
		bool tagsWereDropped;
		bool urlsWereDropped;
		string text = htmlValidationContext.ValidateHtml(html, out tagsWereDropped, out urlsWereDropped);
		bool result;
		if (tagsWereDropped || urlsWereDropped)
		{
			string empty = string.Empty;
			empty = (urlsWereDropped ? (empty + SPHttpUtility.HtmlEncode(HtmlValidationContext.ValidSiteSettingMessage)) : (empty + SPHttpUtility.HtmlEncode(htmlValidationContext.AllowedTagsSettingsMessage)));
			empty += " ";
			empty += string.Format(CultureInfo.InvariantCulture, Resources.GetString("Rte2PUEditorAutoCorrect"), new object[1] { "onclick='AutoCorrect();'" });
			htmlValidator.Text = SPHttpUtility.NoEncode(empty);
			validatedHtml.Value = text;
			isHtmlValid.Value = "false";
			result = false;
			HtmlValidationContext htmlValidationContext2 = new HtmlValidationContext();
			string text2 = htmlValidationContext2.ValidateHtml(html, out tagsWereDropped, out urlsWereDropped);
			storageHtml.Text = text2;
			viewHtml.Text = HtmlEditorInternal.ConvertStorageFormatToViewFormat(text2);
		}
		else if (string.IsNullOrEmpty(text) && htmlValidationContext.IsRequired)
		{
			htmlValidator.Text = SPHttpUtility.HtmlEncode(Resources.GetString("FieldControlsValidationRequiredContent"));
			isHtmlValid.Value = "false";
			result = false;
			storageHtml.Text = string.Empty;
			viewHtml.Text = string.Empty;
		}
		else
		{
			isHtmlValid.Value = "true";
			result = true;
			storageHtml.Text = text;
			viewHtml.Text = HtmlEditorInternal.ConvertStorageFormatToViewFormat(text);
		}
		return result;
	}

	internal static void ReadHtmlEditorExtensionsConfigFile(Page page)
	{
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		List<KeyValuePair<string, string>> list = managerForContextSite.MasterPageGalleryCache["RTE2ToolbarExtension.xml"] as List<KeyValuePair<string, string>>;
		if (list == null)
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPControl.GetContextWeb(HttpContext.Current));
			SPFile val = null;
			val = publishingWeb.Web.Site.RootWeb.GetFile("_catalogs/masterpage/Editing Menu/RTE2ToolbarExtension.xml");
			if (val == null || !val.Exists)
			{
				ULS.SendTraceTag(926248058u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "rte2 toolbar extensions config file not found: {0}", "_catalogs/masterpage/Editing Menu/RTE2ToolbarExtension.xml");
				return;
			}
			Encoding uTF = Encoding.UTF8;
			string xmlFragment = uTF.GetString(val.OpenBinary());
			XmlTextReader xmlTextReader = new XmlTextReader(xmlFragment, XmlNodeType.Document, null);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlTextReader);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("RTE2ToolbarExtraButton");
			string text = null;
			string text2 = null;
			list = new List<KeyValuePair<string, string>>();
			foreach (XmlElement item in elementsByTagName)
			{
				try
				{
					text = item.Attributes.GetNamedItem("id").Value;
					text2 = item.Attributes.GetNamedItem("src").Value;
					list.Add(new KeyValuePair<string, string>(text, text2));
				}
				catch (NullReferenceException)
				{
					ULS.SendTraceTag(913273975u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Expected attribute not found in rte2 toolbar extension config file");
				}
			}
			managerForContextSite.MasterPageGalleryCache["RTE2ToolbarExtension.xml"] = list;
		}
		list.ForEach(delegate(KeyValuePair<string, string> pair)
		{
			ScriptLink.Register(page, pair.Value, true);
		});
	}

	private void RegisterCallbackScript()
	{
		string text = "\r\n            \r\n                function RTE2_Callback()\r\n                {\r\n                    var originalFormAction = theForm.action;\r\n\r\n                    theForm.action = escapeUrlForCallback(originalFormAction);\r\n\r\n                    var callbackNumber = RTE2_GetCurrentCallbackCounter();\r\n\r\n                    " + ((Page)this).ClientScript.GetCallbackEventReference((Control)(object)this, "RTE2_CallbackArguments()", "RTE2_CallbackReturn", "callbackNumber", "RTE2_CallbackError", useAsync: true) + "\r\n\r\n                    theForm.action = originalFormAction;\r\n\r\n                    window.setTimeout('RTE2_CallbackTimeout(' + callbackNumber + ')', 30000);      \r\n                }\r\n                ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(RTE2PUEditor), "RTE2_Callback", text);
	}

	public void RaiseCallbackEvent(string data)
	{
		CommonUtilities.ConfirmNotNull(data, "data");
		int num = data.IndexOf("##", StringComparison.Ordinal);
		checked
		{
			string text = data.Substring(0, num - 1);
			restrictions.Text = text.Replace("#/", "#");
			string html = data.Substring(num + 2);
			ValidateHtml(html);
		}
	}

	public string GetCallbackResult()
	{
		return "\r\n                {\r\n                    var storageHtml = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(storageHtml.ClientID) + "');\r\n                    storageHtml.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(storageHtml.Text) + "';\r\n\r\n                    var viewHtml = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(viewHtml.ClientID) + "');\r\n                    viewHtml.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(viewHtml.Text) + "';\r\n\r\n                    var htmlValidator = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(htmlValidator.ClientID) + "');\r\n                    htmlValidator.innerHTML = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(htmlValidator.Text) + "';\r\n                \r\n                    var isHtmlValidField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(isHtmlValid.ClientID) + "');\r\n                    isHtmlValidField.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(isHtmlValid.Value) + "';\r\n\r\n                    var validHtmlField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(validatedHtml.ClientID) + "');\r\n                    validHtmlField.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(validatedHtml.Value) + "';\r\n                }\r\n            ";
	}
}
