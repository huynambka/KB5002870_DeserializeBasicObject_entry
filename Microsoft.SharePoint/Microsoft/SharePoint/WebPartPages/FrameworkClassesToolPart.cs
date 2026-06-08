using System;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DA1 RID: 11681
	internal abstract class FrameworkClassesToolPart : ToolPart
	{
		// Token: 0x0601C547 RID: 116039 RVA: 0x009A7C8E File Offset: 0x009A5E8E
		public FrameworkClassesToolPart()
		{
		}

		// Token: 0x0601C548 RID: 116040 RVA: 0x009A7C96 File Offset: 0x009A5E96
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this._downLevel = Utility.GetBrowserTier(base.Context) > 1;
		}

		// Token: 0x0601C549 RID: 116041 RVA: 0x009A7CB4 File Offset: 0x009A5EB4
		internal static bool ShouldCreateDefaultMessage(WebPart webpart)
		{
			bool flag2;
			try
			{
				bool flag = false;
				if (webpart.WebPartZone != null && webpart.WebPartManager != null && webpart.RenderMode == RenderMode.Browse && webpart.ID != null && Guid.Empty != webpart.StorageKey && BrowserType.Type3 != webpart.BrowserType)
				{
					flag2 = FrameworkClassesToolPart.ShouldCreateDefaultMessageCore(webpart, webpart.WebPartManager, webpart.WebPartZone);
				}
				else
				{
					flag2 = flag;
				}
			}
			catch
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0601C54A RID: 116042 RVA: 0x009A7D30 File Offset: 0x009A5F30
		internal static bool ShouldCreateDefaultMessageCore(WebPart webpart, SPWebPartManager webPartManager, WebPartZone webPartZone)
		{
			bool flag2;
			try
			{
				bool flag = false;
				if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(webpart))
				{
					bool canPersonalizeWebParts = webPartManager.CanPersonalizeWebParts;
					if (webPartZone.AllowPersonalization && canPersonalizeWebParts)
					{
						flag = true;
					}
				}
				else
				{
					bool canCustomizePages = webPartManager.CanCustomizePages;
					if (webPartZone.AllowCustomization && canCustomizePages)
					{
						flag = true;
					}
				}
				flag2 = flag;
			}
			catch
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0601C54B RID: 116043 RVA: 0x009A7D8C File Offset: 0x009A5F8C
		internal bool ShouldHideProperty(Type type, string propertyName)
		{
			PropertyInfo property = type.GetProperty(propertyName);
			if (property != null)
			{
				SPWeb spweb = base.Web;
				if (spweb == null && SPContext.Current != null)
				{
					spweb = SPContext.Current.Web;
				}
				bool flag = false;
				if (spweb != null)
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

		// Token: 0x0601C54C RID: 116044 RVA: 0x009A7DEC File Offset: 0x009A5FEC
		internal static string CreateDefaultMessage(WebPart webpart, SPWebPartManager webPartManager, string message)
		{
			try
			{
				bool flag = webPartManager != null && webPartManager.PersonalizationMode;
				string text;
				string text2;
				if (flag && SPWebPartManager.GetSPWebPartType(webpart) != WebPartType.OnlyForMe)
				{
					if (message.EndsWith("DL", StringComparison.InvariantCulture))
					{
						message = message.Substring(0, message.Length - 2);
					}
					message += "Personal";
					text = "PersonalizationDefaultMessageLink";
					text2 = "MSOTlPn_ShowAllUsersToolPane";
				}
				else
				{
					text = "CustomizationDefaultMessageLink";
					text2 = "ShowToolPane2Wrapper";
				}
				return string.Format(CultureInfo.InvariantCulture, "<p /><div class=\"UserGeneric\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(message)) + "</div>", new object[] { string.Format(CultureInfo.InvariantCulture, "<a id='{0}Defmsg_{1}' href=\"javascript:{2}('{3}','{4}','{1}');\">{5}</a>", new object[]
				{
					SPHttpUtility.NoEncode("MsoFrameworkToolpart"),
					SPHttpUtility.NoEncode(webpart.ID),
					SPHttpUtility.NoEncode(text2),
					SPHttpUtility.NoEncode(WebPartManager.EditDisplayMode.Name),
					SPHttpUtility.NoEncode(PostbackSource.WebPartDefault.ToString("D")),
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(text))
				}) });
			}
			catch
			{
			}
			return string.Empty;
		}

		// Token: 0x0601C54D RID: 116045 RVA: 0x009A7F34 File Offset: 0x009A6134
		internal static string CreateDefaultMessage(WebPart webpart, string message)
		{
			return FrameworkClassesToolPart.CreateDefaultMessage(webpart, webpart.WebPartManager, message);
		}

		// Token: 0x0601C54E RID: 116046 RVA: 0x009A7F44 File Offset: 0x009A6144
		protected virtual string CreateBrowseButton(string buttonText, string clientID, string browseButtonID, string filePickerID, string statusID)
		{
			return string.Concat(new string[]
			{
				"<input type=\"button\" id=\"",
				browseButtonID,
				"\" value=\"",
				SPHttpUtility.HtmlEncode(buttonText),
				"\" style=\"right:0;width:80;\"  onclick=\"javascript:document.forms[MSOWebPartPageFormName].",
				filePickerID,
				".click();event.returnValue=false;if(document.forms[MSOWebPartPageFormName].",
				filePickerID,
				".value!='') {document.forms[MSOWebPartPageFormName].",
				clientID,
				".value=document.forms[MSOWebPartPageFormName].",
				filePickerID,
				".value;document.forms[MSOWebPartPageFormName].all.",
				statusID,
				".innerText='Uploaded File';} document.forms[MSOWebPartPageFormName].",
				clientID,
				".focus();\" />"
			});
		}

		// Token: 0x0601C54F RID: 116047 RVA: 0x009A7FDC File Offset: 0x009A61DC
		protected string CreatePreviewButton(string buttonText, string clientID, string errorMessage, string validPatterns, string buttonID)
		{
			return string.Concat(new string[]
			{
				"<div><a id=\"",
				buttonID,
				"\" href=\"#\" title=\"",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLinkNewWindow")),
				"\" onclick=\"javascript:",
				SPHttpUtility.NoEncode("MsoFrameworkToolpartPreview"),
				"(document.forms[MSOWebPartPageFormName].",
				clientID,
				".value,'",
				SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage),
				"',",
				SPHttpUtility.EcmaScriptStringLiteralEncode(validPatterns),
				");\" >",
				SPHttpUtility.HtmlEncode(buttonText),
				"</a></div>"
			});
		}

		// Token: 0x0601C550 RID: 116048 RVA: 0x009A8084 File Offset: 0x009A6284
		protected string CreateHelpButton(string helpFile)
		{
			return string.Concat(new string[]
			{
				"<a id=\"MsoFrameworkToolpartHelpButton\" href=\"#\" tabindex=\"-1\" style=\"font-size:24\"><img alt=\"",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Help")),
				"\" border=\"0\" tabindex=\"0\" onkeydown=\"javascript:if(event.keyCode==32 || event.keyCode==13) {ClkElmt(this); event.returnValue=false; event.cancelBubble=true;}\" onclick=\"",
				string.Format("javascript:MsoFrameworkToolpartHelp('{0}')", Utility.MakeHelpLangRootServerRelative(helpFile)),
				"\" src=\"",
				SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/tphelp.gif")),
				"\" /></a>"
			});
		}

		// Token: 0x0601C551 RID: 116049 RVA: 0x009A80F8 File Offset: 0x009A62F8
		internal static Literal CreateErrorMessage(string message)
		{
			return new Literal
			{
				Text = string.Format(FrameworkClassesToolPart._errorTemplate, message)
			};
		}

		// Token: 0x0601C552 RID: 116050 RVA: 0x009A8120 File Offset: 0x009A6320
		private void CreateTextBoxAndBuilderCore(TextBox editor, HtmlTextWriter output, string builderType)
		{
			if (this._downLevel)
			{
				editor.RenderControl(output);
				return;
			}
			output.RenderBeginTag(HtmlTextWriterTag.Nobr);
			editor.RenderControl(output);
			output.WriteLine(string.Concat(new string[]
			{
				"&#160;<input type=\"button\" value=\"...\" id=\"",
				editor.ClientID,
				"Builder\" title=\"",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip")),
				"\" class=\"ms-PropGridBuilderButton ms-hideinsnippetgallery\" style=\"display:inline\" onclick=\"javascript:",
				SPHttpUtility.NoEncode(Utility.CheckForCustomToolpane(this.Page) ? BuilderButton.GetFPBuilderFunctionCall(builderType, string.Empty, editor.ClientID) : BuilderButton.GetBuilderFunctionCall(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true), editor.ClientID, FrameworkClassesToolPart.GetConstantDialogFeatures())),
				";\" />"
			}));
			output.RenderEndTag();
		}

		// Token: 0x0601C553 RID: 116051 RVA: 0x009A81E8 File Offset: 0x009A63E8
		private static string GetConstantDialogFeatures()
		{
			return "dialogHeight:340px;dialogWidth:430px;help:no;status:no;resizable:yes";
		}

		// Token: 0x0601C554 RID: 116052 RVA: 0x009A81EF File Offset: 0x009A63EF
		protected void CreateStringTextBoxAndBuilder(TextBox editor, HtmlTextWriter output)
		{
			this.CreateTextBoxAndBuilderCore(editor, output, "string");
		}

		// Token: 0x0601C555 RID: 116053 RVA: 0x009A81FE File Offset: 0x009A63FE
		protected void CreateLinkTextBoxAndBuilder(TextBox editor, HtmlTextWriter output)
		{
			this.CreateTextBoxAndBuilderCore(editor, output, "file");
		}

		// Token: 0x0601C556 RID: 116054 RVA: 0x009A8210 File Offset: 0x009A6410
		protected bool IsLinkValueEmpty(string linkValue)
		{
			if (linkValue == null)
			{
				return true;
			}
			string text = linkValue.Trim();
			return SPUtility.StsCompareStrings(text, "http://") || SPUtility.StsCompareStrings(text, "https://");
		}

		// Token: 0x0601C557 RID: 116055 RVA: 0x009A8246 File Offset: 0x009A6446
		protected void RenderSeperator(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserDottedLine", false);
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.RenderEndTag();
			output.WriteLine("<br/>");
		}

		// Token: 0x0601C558 RID: 116056 RVA: 0x009A827C File Offset: 0x009A647C
		internal static XmlElement GetDataAsXmlElement(string name, string ns, string data)
		{
			XmlElement xmlElement = FrameworkClassesToolPart.xdoc.CreateElement(name, ns);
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

		// Token: 0x0601C559 RID: 116057 RVA: 0x009A82D0 File Offset: 0x009A64D0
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
					if (content[i] == '<' && content[i + 1] == '/')
					{
						char c = content[i + 2];
						if (c == 'F' || c == 'f')
						{
							c = content[i + 3];
							if (c == 'O' || c == 'o')
							{
								c = content[i + 4];
								if (c == 'R' || c == 'r')
								{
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
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x04017915 RID: 96533
		private const string qualifier = "MsoFrameworkToolpart";

		// Token: 0x04017916 RID: 96534
		private const string previewButtonEventHandler = "MsoFrameworkToolpartPreview";

		// Token: 0x04017917 RID: 96535
		private const string helpButtonEventHandler = "javascript:MsoFrameworkToolpartHelp('{0}')";

		// Token: 0x04017918 RID: 96536
		protected const string httpPrefix = "http://";

		// Token: 0x04017919 RID: 96537
		private static string _errorTemplate = "<div class=\"ms-ToolPaneError\">{0}</div>";

		// Token: 0x0401791A RID: 96538
		protected bool _downLevel;

		// Token: 0x0401791B RID: 96539
		private static XmlDocument xdoc = new XmlDocument();
	}
}
