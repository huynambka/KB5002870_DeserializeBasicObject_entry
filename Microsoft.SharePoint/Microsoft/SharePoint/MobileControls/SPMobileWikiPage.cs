using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026AD RID: 9901
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SPMobileWikiPage : WebPartMobilePage
	{
		// Token: 0x06017E75 RID: 97909 RVA: 0x0090B811 File Offset: 0x00909A11
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.TargetItem != null && this.TargetItem.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
			{
				this.CreateChildControlsForWiki(this.TargetItem);
			}
		}

		// Token: 0x06017E76 RID: 97910 RVA: 0x0090B840 File Offset: 0x00909A40
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreInit(EventArgs e)
		{
			base.OnPreInit(e);
			SPMobileHtmlFormAdapter spmobileHtmlFormAdapter = base.ActiveForm.Adapter as SPMobileHtmlFormAdapter;
			if (spmobileHtmlFormAdapter != null)
			{
				string text = string.Empty;
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					text = CssLink.MakeCssUrl(SPContext.Current.Web, "Themable/mblrte.css", false);
					text = SPHttpUtility.UrlPathEncode(text, true);
					spmobileHtmlFormAdapter.AddHeadElementMarkup("<link rel=\"stylesheet\" type=\"text/css\" href=\"" + text + "\" />");
					return;
				}
				text = CssLink.MakeCssUrl(SPContext.Current.Web, "Themable/corev15.css", false);
				text = SPHttpUtility.UrlPathEncode(text, true);
				spmobileHtmlFormAdapter.AddHeadElementMarkup("<link rel=\"stylesheet\" type=\"text/css\" href=\"" + text + "\" />");
				spmobileHtmlFormAdapter.AddHeadElementMarkup("<style type=\"text/css\">\n<!--\nBody{overflow:auto;margin:8px;}\na, .ms-link:visited{color:-webkit-link;text-decoration:underline;}\nbody, .ms-core-defaultfont, #pagestatusbar{font-size:100%;font-family:auto;}\n-->\n</style>");
			}
		}

		// Token: 0x1700738F RID: 29583
		// (get) Token: 0x06017E77 RID: 97911 RVA: 0x0090B8EC File Offset: 0x00909AEC
		internal override bool RedirectIfNoWebParts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17007390 RID: 29584
		// (get) Token: 0x06017E78 RID: 97912 RVA: 0x0090B8EF File Offset: 0x00909AEF
		internal override bool RenderClosedWebParts
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17007391 RID: 29585
		// (get) Token: 0x06017E79 RID: 97913 RVA: 0x0090B8F4 File Offset: 0x00909AF4
		internal override SPListItem TargetItem
		{
			get
			{
				if (this.m_targetItem == null)
				{
					try
					{
						this.m_targetItem = base.CurrentWeb.GetListItemFields(base.TargetWebPartPageUrl, new string[] { "ID", "FileRef", "WikiField" });
					}
					catch (FileNotFoundException)
					{
					}
				}
				return this.m_targetItem;
			}
		}

		// Token: 0x06017E7A RID: 97914 RVA: 0x0090B95C File Offset: 0x00909B5C
		private void CreateChildControlsForWiki(SPListItem item)
		{
			string text = SPMobileUtility.GetWikiFieldValueAsHtml(item);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string webPartMobileContentPanelId = WebPartMobileUtility.WebPartMobileContentPanelId;
			Control control = SPMobileUtility.FindControl(webPartMobileContentPanelId, base.ActiveForm);
			WebPartMobileContentPanel webPartMobileContentPanel = control as WebPartMobileContentPanel;
			if (webPartMobileContentPanel != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				try
				{
					text = text.Replace("<br>", "<br/>");
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
				}
				catch (XmlException)
				{
					string mobileUrlForTextOnlyWiki = SPMobileUtility.GetMobileUrlForTextOnlyWiki(item);
					SPMobileUtility.Redirect(mobileUrlForTextOnlyWiki, SPRedirectFlags.DoNotEncodeUrl, this.Context);
				}
				XmlDocument xmlDocument2 = new XmlDocument();
				this.CopyLayoutTableChildNodes(xmlDocument.DocumentElement, false, ref xmlDocument2);
				if (xmlDocument2.DocumentElement == null)
				{
					this.CreateChildControlsFromXmlNode(xmlDocument.DocumentElement, webPartMobileContentPanel.Controls);
					return;
				}
				this.CreateChildControlsFromXmlNode(xmlDocument2.DocumentElement, webPartMobileContentPanel.Controls);
			}
		}

		// Token: 0x06017E7B RID: 97915 RVA: 0x0090BA60 File Offset: 0x00909C60
		private void CreateLinkChildControlsFromXmlNode(XmlNode node, ControlCollection controls)
		{
			XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["href"] : null);
			string text = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				this.CreateLiteralChildControl(node.OuterXml, controls);
				return;
			}
			string text2 = SPHttpUtility.UrlPathDecode(text, true);
			XmlAttribute xmlAttribute2 = ((node.Attributes != null) ? node.Attributes["class"] : null);
			if (xmlAttribute2 != null && SPMobileUtility.WikiLinkClasses.Contains(xmlAttribute2.Value))
			{
				XmlAttribute xmlAttribute3 = ((node.Attributes != null) ? node.Attributes["id"] : null);
				string text3 = ((xmlAttribute3 != null) ? xmlAttribute3.Value : string.Empty);
				if (!string.IsNullOrEmpty(text3))
				{
					string text4 = SPMobileUtility.ExtractWikiRedirectKeyword(text3);
					if (string.IsNullOrEmpty(text4))
					{
						bool flag = SPUtility.StsCompareStrings(xmlAttribute2.Value, "ms-missinglink");
						if (flag)
						{
							this.CreateLiteralChildControl(SPHttpUtility.HtmlEncode(node.InnerText), controls);
							return;
						}
					}
					else if (!SPUtility.StsCompareStrings(text4, "File"))
					{
						text2 = SPMobileUtility.CreateWikiPageLink(base.TargetWebPartManager.Web.Url, text4, text);
					}
				}
			}
			text2 = SPHttpUtility.UrlPathEncode(text2, true, true);
			text2 = SPMobileUtility.TryAppendMobileQueryString(text2, true);
			string text5 = SPHttpUtility.HtmlEncode(text2);
			string text6 = SPMobileUtility.TryReplaceHrefValue(node.OuterXml, text5);
			this.CreateLiteralChildControl(text6, controls);
		}

		// Token: 0x06017E7C RID: 97916 RVA: 0x0090BBBC File Offset: 0x00909DBC
		private void CreateLiteralChildControl(string literalText, ControlCollection controls)
		{
			SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
			literalText = SPMobileUtility.ReplaceUnsupportedCharacter(literalText);
			spmobileControlContainer.Controls.Add(new Literal
			{
				Text = SPHttpUtility.NoEncode(literalText)
			});
			controls.Add(spmobileControlContainer);
		}

		// Token: 0x06017E7D RID: 97917 RVA: 0x0090BBFC File Offset: 0x00909DFC
		private static void CreateImageChildControlsFromXmlNode(XmlNode node, ControlCollection controls)
		{
			XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["src"] : null);
			if (xmlAttribute != null)
			{
				XmlAttribute xmlAttribute2 = ((node.Attributes != null) ? node.Attributes["alt"] : null);
				string text = ((xmlAttribute2 != null) ? xmlAttribute2.Value : string.Empty);
				SPMobileUtility.CreateImageChildControl(text, xmlAttribute.Value, Alignment.NotSet, controls);
			}
		}

		// Token: 0x06017E7E RID: 97918 RVA: 0x0090BC64 File Offset: 0x00909E64
		private void CreateChildControlsFromXmlNode(XmlNode node, ControlCollection controls)
		{
			if (node == null || controls == null)
			{
				return;
			}
			XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["style"] : null);
			if (xmlAttribute != null && xmlAttribute.Value.Contains("display:none"))
			{
				return;
			}
			if (xmlAttribute != null && xmlAttribute.Value.Contains("overflow:hidden"))
			{
				return;
			}
			bool flag = this.m_tableTags.Contains(node.Name);
			bool flag2 = this.m_styleTags.Contains(node.Name);
			if (!flag2 && !flag)
			{
				if (SPUtility.StsCompareStrings(node.Name, "a"))
				{
					this.CreateLinkChildControlsFromXmlNode(node, controls);
					return;
				}
				if (SPUtility.StsCompareStrings(node.Name, "img"))
				{
					SPMobileWikiPage.CreateImageChildControlsFromXmlNode(node, controls);
					return;
				}
				this.CreateLiteralChildControl(node.OuterXml, controls);
				return;
			}
			else
			{
				string text = ((node.InnerXml != null) ? node.InnerXml.Trim() : string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				if (this.IsWebPartDivTag(node))
				{
					XmlNode firstChild = node.FirstChild;
					if (firstChild != null)
					{
						XmlAttribute xmlAttribute2 = firstChild.Attributes["id"];
						if (xmlAttribute2 != null)
						{
							string text2 = xmlAttribute2.Value.Replace("-", "_");
							controls.Add(new SPMobileControlContainer
							{
								ID = text2
							});
							return;
						}
						controls.Add(new SPMobileControlContainer());
					}
					return;
				}
				if (flag2 || flag)
				{
					global::System.Web.UI.MobileControls.Panel panel = new global::System.Web.UI.MobileControls.Panel
					{
						Paginate = true
					};
					this.CreateStyleChildControl(node, panel.Controls);
					controls.Add(panel);
					return;
				}
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					this.CreateChildControlsFromXmlNode(xmlNode, controls);
				}
				return;
			}
		}

		// Token: 0x06017E7F RID: 97919 RVA: 0x0090BE44 File Offset: 0x0090A044
		private void CreateStyleChildControl(XmlNode node, ControlCollection controls)
		{
			if (SPUtility.StsCompareStrings(node.Name, "table") && ((node.Attributes != null) ? node.Attributes["border"] : null) == null)
			{
				XmlAttribute xmlAttribute = node.OwnerDocument.CreateAttribute("border");
				xmlAttribute.Value = "1";
				node.Attributes.Append(xmlAttribute);
			}
			bool flag = this.IsOuterLayoutsZoneDivTag(node);
			string[] array = node.OuterXml.Split(new string[] { node.InnerXml }, StringSplitOptions.RemoveEmptyEntries);
			if (!flag)
			{
				controls.Add(new Literal
				{
					Text = SPHttpUtility.NoEncode(array[0])
				});
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				this.CreateChildControlsFromXmlNode(xmlNode, controls);
			}
			if (!flag)
			{
				controls.Add(new Literal
				{
					Text = SPHttpUtility.NoEncode(array[1])
				});
			}
		}

		// Token: 0x06017E80 RID: 97920 RVA: 0x0090BF6C File Offset: 0x0090A16C
		private bool IsOuterLayoutsZoneDivTag(XmlNode node)
		{
			return this.IsTargetDivTag(node, "ms-rte-layoutszone-outer");
		}

		// Token: 0x06017E81 RID: 97921 RVA: 0x0090BF7A File Offset: 0x0090A17A
		private bool IsWebPartDivTag(XmlNode node)
		{
			return this.IsTargetDivTag(node, "ms-rte-wpbox");
		}

		// Token: 0x06017E82 RID: 97922 RVA: 0x0090BF88 File Offset: 0x0090A188
		private bool IsTargetDivTag(XmlNode node, string className)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (string.IsNullOrEmpty("className"))
			{
				throw new ArgumentNullException("className");
			}
			if (SPUtility.StsCompareStrings(node.Name, "div"))
			{
				XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["class"] : null);
				if (xmlAttribute != null && xmlAttribute.Value.Contains(className))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06017E83 RID: 97923 RVA: 0x0090BFFC File Offset: 0x0090A1FC
		private void CopyLayoutTableChildNodes(XmlNode node, bool foundLayoutTag, ref XmlDocument targetDoc)
		{
			if (foundLayoutTag && !this.m_tableTags.Contains(node.Name))
			{
				if (targetDoc.DocumentElement == null)
				{
					targetDoc.AppendChild(targetDoc.CreateElement("div"));
				}
				targetDoc.DocumentElement.AppendChild(targetDoc.ImportNode(node, true));
				return;
			}
			if (node.HasChildNodes)
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag = foundLayoutTag;
					if (!flag && SPUtility.StsCompareStrings(xmlNode.Name, "table"))
					{
						XmlAttribute xmlAttribute = xmlNode.Attributes["id"];
						if (xmlAttribute != null && SPUtility.StsCompareStrings(xmlAttribute.Value, "layoutsTable"))
						{
							flag = true;
						}
					}
					this.CopyLayoutTableChildNodes(xmlNode, flag, ref targetDoc);
				}
			}
		}

		// Token: 0x0400F357 RID: 62295
		private List<string> m_styleTags = new List<string> { "div", "p", "span" };

		// Token: 0x0400F358 RID: 62296
		private List<string> m_tableTags = new List<string> { "table", "tbody", "tr", "td" };
	}
}
