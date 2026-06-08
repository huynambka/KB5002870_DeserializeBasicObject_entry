using System;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class FrameworkClassesToolPart : ToolPart
{
	private const string qualifier = "MsoFrameworkToolpart";

	private const string previewButtonEventHandler = "MsoFrameworkToolpartPreview";

	private const string helpButtonEventHandler = "javascript:MsoFrameworkToolpartHelp('{0}')";

	protected const string httpPrefix = "http://";

	private static string _errorTemplate = "<div class=\"ms-ToolPaneError\">{0}</div>";

	protected bool _downLevel;

	private static XmlDocument xdoc = new XmlDocument();

	public FrameworkClassesToolPart()
	{
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		_downLevel = Utility.GetBrowserTier(base.Context) > 1;
	}

	internal static bool ShouldCreateDefaultMessage(WebPart webpart)
	{
		try
		{
			bool result = false;
			if (webpart.WebPartZone != null && webpart.WebPartManager != null && webpart.RenderMode == RenderMode.Browse && webpart.ID != null && Guid.Empty != webpart.StorageKey && BrowserType.Type3 != webpart.BrowserType)
			{
				return ShouldCreateDefaultMessageCore(webpart, webpart.WebPartManager, webpart.WebPartZone);
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	internal static bool ShouldCreateDefaultMessageCore(System.Web.UI.WebControls.WebParts.WebPart webpart, SPWebPartManager webPartManager, WebPartZone webPartZone)
	{
		try
		{
			bool result = false;
			if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(webpart))
			{
				bool canPersonalizeWebParts = webPartManager.CanPersonalizeWebParts;
				if (webPartZone.AllowPersonalization && canPersonalizeWebParts)
				{
					result = true;
				}
			}
			else
			{
				bool canCustomizePages = webPartManager.CanCustomizePages;
				if (webPartZone.AllowCustomization && canCustomizePages)
				{
					result = true;
				}
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	internal bool ShouldHideProperty(Type type, string propertyName)
	{
		PropertyInfo property = type.GetProperty(propertyName);
		if (property != null)
		{
			SPWeb web = base.Web;
			if (web == null && SPContext.Current != null)
			{
				web = SPContext.Current.Web;
			}
			bool flag = false;
			if (web != null)
			{
				flag = !SPWebPartManager.CanUserScript(base.Web);
			}
			if (flag)
			{
				flag &= ExtendedPropertyInfo.IsRequiresDesignerPermissions(property);
			}
			return flag;
		}
		return false;
	}

	internal static string CreateDefaultMessage(System.Web.UI.WebControls.WebParts.WebPart webpart, SPWebPartManager webPartManager, string message)
	{
		try
		{
			string name;
			string valueToEncode;
			if (webPartManager != null && webPartManager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(webpart) != WebPartType.OnlyForMe)
			{
				if (message.EndsWith("DL", StringComparison.InvariantCulture))
				{
					message = message.Substring(0, message.Length - 2);
				}
				message += "Personal";
				name = "PersonalizationDefaultMessageLink";
				valueToEncode = "MSOTlPn_ShowAllUsersToolPane";
			}
			else
			{
				name = "CustomizationDefaultMessageLink";
				valueToEncode = "ShowToolPane2Wrapper";
			}
			return string.Format(CultureInfo.InvariantCulture, "<p /><div class=\"UserGeneric\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(message)) + "</div>", new object[1] { string.Format(CultureInfo.InvariantCulture, "<a id='{0}Defmsg_{1}' href=\"javascript:{2}('{3}','{4}','{1}');\">{5}</a>", SPHttpUtility.NoEncode("MsoFrameworkToolpart"), SPHttpUtility.NoEncode(webpart.ID), SPHttpUtility.NoEncode(valueToEncode), SPHttpUtility.NoEncode(WebPartManager.EditDisplayMode.Name), SPHttpUtility.NoEncode(PostbackSource.WebPartDefault.ToString("D")), SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(name))) });
		}
		catch
		{
		}
		return string.Empty;
	}

	internal static string CreateDefaultMessage(WebPart webpart, string message)
	{
		return CreateDefaultMessage(webpart, webpart.WebPartManager, message);
	}

	protected virtual string CreateBrowseButton(string buttonText, string clientID, string browseButtonID, string filePickerID, string statusID)
	{
		return "<input type=\"button\" id=\"" + browseButtonID + "\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" style=\"right:0;width:80;\"  onclick=\"javascript:document.forms[MSOWebPartPageFormName]." + filePickerID + ".click();event.returnValue=false;if(document.forms[MSOWebPartPageFormName]." + filePickerID + ".value!='') {document.forms[MSOWebPartPageFormName]." + clientID + ".value=document.forms[MSOWebPartPageFormName]." + filePickerID + ".value;document.forms[MSOWebPartPageFormName].all." + statusID + ".innerText='Uploaded File';} document.forms[MSOWebPartPageFormName]." + clientID + ".focus();\" />";
	}

	protected string CreatePreviewButton(string buttonText, string clientID, string errorMessage, string validPatterns, string buttonID)
	{
		return "<div><a id=\"" + buttonID + "\" href=\"#\" title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLinkNewWindow")) + "\" onclick=\"javascript:" + SPHttpUtility.NoEncode("MsoFrameworkToolpartPreview") + "(document.forms[MSOWebPartPageFormName]." + clientID + ".value,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage) + "'," + SPHttpUtility.EcmaScriptStringLiteralEncode(validPatterns) + ");\" >" + SPHttpUtility.HtmlEncode(buttonText) + "</a></div>";
	}

	protected string CreateHelpButton(string helpFile)
	{
		return "<a id=\"MsoFrameworkToolpartHelpButton\" href=\"#\" tabindex=\"-1\" style=\"font-size:24\"><img alt=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Help")) + "\" border=\"0\" tabindex=\"0\" onkeydown=\"javascript:if(event.keyCode==32 || event.keyCode==13) {ClkElmt(this); event.returnValue=false; event.cancelBubble=true;}\" onclick=\"" + $"javascript:MsoFrameworkToolpartHelp('{Utility.MakeHelpLangRootServerRelative(helpFile)}')" + "\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/tphelp.gif")) + "\" /></a>";
	}

	internal static Literal CreateErrorMessage(string message)
	{
		Literal literal = new Literal();
		literal.Text = string.Format(_errorTemplate, message);
		return literal;
	}

	private void CreateTextBoxAndBuilderCore(TextBox editor, HtmlTextWriter output, string builderType)
	{
		if (_downLevel)
		{
			editor.RenderControl(output);
			return;
		}
		output.RenderBeginTag(HtmlTextWriterTag.Nobr);
		editor.RenderControl(output);
		output.WriteLine("&#160;<input type=\"button\" value=\"...\" id=\"" + editor.ClientID + "Builder\" title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip")) + "\" class=\"ms-PropGridBuilderButton ms-hideinsnippetgallery\" style=\"display:inline\" onclick=\"javascript:" + SPHttpUtility.NoEncode(Utility.CheckForCustomToolpane(Page) ? BuilderButton.GetFPBuilderFunctionCall(builderType, string.Empty, editor.ClientID) : BuilderButton.GetBuilderFunctionCall(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true), editor.ClientID, GetConstantDialogFeatures())) + ";\" />");
		output.RenderEndTag();
	}

	private static string GetConstantDialogFeatures()
	{
		return "dialogHeight:340px;dialogWidth:430px;help:no;status:no;resizable:yes";
	}

	protected void CreateStringTextBoxAndBuilder(TextBox editor, HtmlTextWriter output)
	{
		CreateTextBoxAndBuilderCore(editor, output, "string");
	}

	protected void CreateLinkTextBoxAndBuilder(TextBox editor, HtmlTextWriter output)
	{
		CreateTextBoxAndBuilderCore(editor, output, "file");
	}

	protected bool IsLinkValueEmpty(string linkValue)
	{
		if (linkValue == null)
		{
			return true;
		}
		string str = linkValue.Trim();
		if (SPUtility.StsCompareStrings(str, "http://") || SPUtility.StsCompareStrings(str, "https://"))
		{
			return true;
		}
		return false;
	}

	protected void RenderSeperator(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserDottedLine", fEncode: false);
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.RenderEndTag();
		output.WriteLine("<br/>");
	}

	internal static XmlElement GetDataAsXmlElement(string name, string ns, string data)
	{
		XmlElement xmlElement = xdoc.CreateElement(name, ns);
		if (data != null && data.Length > 0)
		{
			if (data.IndexOf("]]>") == -1)
			{
				xmlElement.InnerXml = "<![CDATA[" + data + "]]>";
			}
			else
			{
				xmlElement.InnerText = data;
			}
		}
		return xmlElement;
	}

	internal static bool HasInvalidContent(string content)
	{
		if (content == null)
		{
			return false;
		}
		try
		{
			int num = content.Length - 7;
			for (int i = 0; i <= num; i++)
			{
				if (content[i] != '<' || content[i + 1] != '/')
				{
					continue;
				}
				char c = content[i + 2];
				if (c != 'F' && c != 'f')
				{
					continue;
				}
				c = content[i + 3];
				if (c != 'O' && c != 'o')
				{
					continue;
				}
				c = content[i + 4];
				if (c != 'R' && c != 'r')
				{
					continue;
				}
				c = content[i + 5];
				if (c == 'M' || c == 'm')
				{
					c = content[i + 6];
					if (c == ' ' || c == '>' || char.IsWhiteSpace(c))
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
