using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025CC RID: 9676
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SPMobileWikiPage : WebPartMobileWebPage
	{
		// Token: 0x06017981 RID: 96641 RVA: 0x008FA360 File Offset: 0x008F8560
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.TargetItem != null && this.TargetItem.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
			{
				this.CreateChildControlsForWiki(this.TargetItem);
				return;
			}
			SPMobileUtility.Redirect(base.TargetWebPartPageUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x06017982 RID: 96642 RVA: 0x008FA3AC File Offset: 0x008F85AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			CssRegistration.Register("Themable/corev15.css");
			base.OnPreRender(e);
		}

		// Token: 0x17007149 RID: 29001
		// (get) Token: 0x06017983 RID: 96643 RVA: 0x008FA3BF File Offset: 0x008F85BF
		internal override bool RedirectIfNoWebParts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700714A RID: 29002
		// (get) Token: 0x06017984 RID: 96644 RVA: 0x008FA3C2 File Offset: 0x008F85C2
		internal override bool RenderClosedWebParts
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700714B RID: 29003
		// (get) Token: 0x06017985 RID: 96645 RVA: 0x008FA3C8 File Offset: 0x008F85C8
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

		// Token: 0x06017986 RID: 96646 RVA: 0x008FA430 File Offset: 0x008F8630
		private void CreateChildControlsForWiki(SPListItem item)
		{
			string text = SPMobileUtility.GetWikiFieldValueAsHtml(item);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string webPartMobileContentPanelId = WebPartMobileUtility.WebPartMobileContentPanelId;
			Control control = SPMobileUtility.FindControl(webPartMobileContentPanelId, base.Form);
			WebPartMobileWebPagePanel webPartMobileWebPagePanel = control as WebPartMobileWebPagePanel;
			if (webPartMobileWebPagePanel != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				try
				{
					text = text.Replace("<br>", "<br/>");
					text = text.Replace("<strong></strong>", "");
					text = text.Replace("<em></em>", "");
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
					this.CreateChildControlsFromXmlNode(xmlDocument.DocumentElement, webPartMobileWebPagePanel.Controls);
					return;
				}
				this.CreateChildControlsFromXmlNode(xmlDocument2.DocumentElement, webPartMobileWebPagePanel.Controls);
			}
		}

		// Token: 0x06017987 RID: 96647 RVA: 0x008FA554 File Offset: 0x008F8754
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
							this.CreateLiteralChildControl(node.InnerText, controls);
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

		// Token: 0x06017988 RID: 96648 RVA: 0x008FA6AC File Offset: 0x008F88AC
		private void CreateLiteralChildControl(string literalText, ControlCollection controls)
		{
			SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
			literalText = SPMobileUtility.ReplaceUnsupportedCharacter(literalText);
			literalText = SPHtmlSanitizer.SanitizeHtml(literalText);
			spmobileControlContainer.Controls.Add(new Literal
			{
				Text = SPHttpUtility.NoEncode(literalText)
			});
			controls.Add(spmobileControlContainer);
		}

		// Token: 0x06017989 RID: 96649 RVA: 0x008FA6F4 File Offset: 0x008F88F4
		private static void CreateImageChildControlsFromXmlNode(XmlNode node, ControlCollection controls)
		{
			XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["src"] : null);
			if (xmlAttribute != null)
			{
				XmlAttribute xmlAttribute2 = ((node.Attributes != null) ? node.Attributes["alt"] : null);
				string text = ((xmlAttribute2 != null) ? xmlAttribute2.Value : string.Empty);
				SPMobileUtility.CreateImageChildControlAdv(text, xmlAttribute.Value, controls);
			}
		}

		// Token: 0x0601798A RID: 96650 RVA: 0x008FA75C File Offset: 0x008F895C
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
					SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
					this.CreateStyleChildControl(node, spmobileControlContainer.Controls);
					controls.Add(spmobileControlContainer);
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

		// Token: 0x0601798B RID: 96651 RVA: 0x008FA930 File Offset: 0x008F8B30
		private void CreateStyleChildControl(XmlNode node, ControlCollection controls)
		{
			bool flag = false;
			if (SPUtility.StsCompareStrings(node.Name, "table"))
			{
				flag = true;
				if (((node.Attributes != null) ? node.Attributes["border"] : null) == null)
				{
					XmlAttribute xmlAttribute = node.OwnerDocument.CreateAttribute("border");
					xmlAttribute.Value = "1";
					node.Attributes.Append(xmlAttribute);
				}
			}
			bool flag2 = this.IsOuterLayoutsZoneDivTag(node);
			bool flag3 = this.IsEmptyDivStyle(node);
			string[] array = node.OuterXml.Split(new string[] { node.InnerXml }, StringSplitOptions.RemoveEmptyEntries);
			if (flag)
			{
				controls.Add(new Literal
				{
					Text = "<div class=\"mb-wp-table\">"
				});
			}
			if (!flag2 && !flag3)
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
			if (!flag2 && !flag3)
			{
				controls.Add(new Literal
				{
					Text = SPHttpUtility.NoEncode(array[1])
				});
			}
			if (flag)
			{
				controls.Add(new Literal
				{
					Text = "</div>"
				});
			}
		}

		// Token: 0x0601798C RID: 96652 RVA: 0x008FAAAC File Offset: 0x008F8CAC
		private bool IsOuterLayoutsZoneDivTag(XmlNode node)
		{
			return this.IsTargetDivTag(node, "ms-rte-layoutszone-outer");
		}

		// Token: 0x0601798D RID: 96653 RVA: 0x008FAABA File Offset: 0x008F8CBA
		private bool IsWebPartDivTag(XmlNode node)
		{
			return this.IsTargetDivTag(node, "ms-rte-wpbox");
		}

		// Token: 0x0601798E RID: 96654 RVA: 0x008FAAC8 File Offset: 0x008F8CC8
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

		// Token: 0x0601798F RID: 96655 RVA: 0x008FAB3C File Offset: 0x008F8D3C
		private bool IsEmptyDivStyle(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (SPUtility.StsCompareStrings(node.Name, "div"))
			{
				XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["style"] : null);
				if (xmlAttribute != null && xmlAttribute.Value.Contains("min-height:60px;word-wrap:break-word;margin:0px;border:0px;"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06017990 RID: 96656 RVA: 0x008FABA0 File Offset: 0x008F8DA0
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

		// Token: 0x0400F26B RID: 62059
		private List<string> m_styleTags = new List<string> { "div", "p", "span" };

		// Token: 0x0400F26C RID: 62060
		private List<string> m_tableTags = new List<string> { "table", "tbody", "tr", "td" };
	}
}
