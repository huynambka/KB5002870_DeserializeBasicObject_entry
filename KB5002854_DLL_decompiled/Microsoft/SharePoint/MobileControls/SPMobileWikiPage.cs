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

namespace Microsoft.SharePoint.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileWikiPage : WebPartMobilePage
{
	private List<string> m_styleTags = new List<string> { "div", "p", "span" };

	private List<string> m_tableTags = new List<string> { "table", "tbody", "tr", "td" };

	internal override bool RedirectIfNoWebParts => false;

	internal override bool RenderClosedWebParts => true;

	internal override SPListItem TargetItem
	{
		get
		{
			if (m_targetItem == null)
			{
				try
				{
					m_targetItem = base.CurrentWeb.GetListItemFields(base.TargetWebPartPageUrl, "ID", "FileRef", "WikiField");
				}
				catch (FileNotFoundException)
				{
				}
			}
			return m_targetItem;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (TargetItem != null && TargetItem.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
		{
			CreateChildControlsForWiki(TargetItem);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		if (base.ActiveForm.Adapter is SPMobileHtmlFormAdapter sPMobileHtmlFormAdapter)
		{
			string empty = string.Empty;
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				empty = CssLink.MakeCssUrl(SPContext.Current.Web, "Themable/mblrte.css", bInDesign: false);
				empty = SPHttpUtility.UrlPathEncode(empty, allowHashParameter: true);
				sPMobileHtmlFormAdapter.AddHeadElementMarkup("<link rel=\"stylesheet\" type=\"text/css\" href=\"" + empty + "\" />");
			}
			else
			{
				empty = CssLink.MakeCssUrl(SPContext.Current.Web, "Themable/corev15.css", bInDesign: false);
				empty = SPHttpUtility.UrlPathEncode(empty, allowHashParameter: true);
				sPMobileHtmlFormAdapter.AddHeadElementMarkup("<link rel=\"stylesheet\" type=\"text/css\" href=\"" + empty + "\" />");
				sPMobileHtmlFormAdapter.AddHeadElementMarkup("<style type=\"text/css\">\n<!--\nBody{overflow:auto;margin:8px;}\na, .ms-link:visited{color:-webkit-link;text-decoration:underline;}\nbody, .ms-core-defaultfont, #pagestatusbar{font-size:100%;font-family:auto;}\n-->\n</style>");
			}
		}
	}

	private void CreateChildControlsForWiki(SPListItem item)
	{
		string wikiFieldValueAsHtml = SPMobileUtility.GetWikiFieldValueAsHtml(item);
		if (string.IsNullOrEmpty(wikiFieldValueAsHtml))
		{
			return;
		}
		string webPartMobileContentPanelId = WebPartMobileUtility.WebPartMobileContentPanelId;
		Control control = SPMobileUtility.FindControl(webPartMobileContentPanelId, base.ActiveForm);
		if (!(control is WebPartMobileContentPanel webPartMobileContentPanel))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			wikiFieldValueAsHtml = wikiFieldValueAsHtml.Replace("<br>", "<br/>");
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(wikiFieldValueAsHtml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (XmlException)
		{
			string mobileUrlForTextOnlyWiki = SPMobileUtility.GetMobileUrlForTextOnlyWiki(item);
			SPMobileUtility.Redirect(mobileUrlForTextOnlyWiki, SPRedirectFlags.DoNotEncodeUrl, Context);
		}
		XmlDocument targetDoc = new XmlDocument();
		CopyLayoutTableChildNodes(xmlDocument.DocumentElement, foundLayoutTag: false, ref targetDoc);
		if (targetDoc.DocumentElement == null)
		{
			CreateChildControlsFromXmlNode(xmlDocument.DocumentElement, webPartMobileContentPanel.Controls);
		}
		else
		{
			CreateChildControlsFromXmlNode(targetDoc.DocumentElement, webPartMobileContentPanel.Controls);
		}
	}

	private void CreateLinkChildControlsFromXmlNode(XmlNode node, ControlCollection controls)
	{
		XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["href"] : null);
		string text = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			CreateLiteralChildControl(node.OuterXml, controls);
			return;
		}
		string urlToEncode = SPHttpUtility.UrlPathDecode(text, allowHashParameter: true);
		XmlAttribute xmlAttribute2 = ((node.Attributes != null) ? node.Attributes["class"] : null);
		if (xmlAttribute2 != null && SPMobileUtility.WikiLinkClasses.Contains(xmlAttribute2.Value))
		{
			XmlAttribute xmlAttribute3 = ((node.Attributes != null) ? node.Attributes["id"] : null);
			string text2 = ((xmlAttribute3 != null) ? xmlAttribute3.Value : string.Empty);
			if (!string.IsNullOrEmpty(text2))
			{
				string text3 = SPMobileUtility.ExtractWikiRedirectKeyword(text2);
				if (string.IsNullOrEmpty(text3))
				{
					if (SPUtility.StsCompareStrings(xmlAttribute2.Value, "ms-missinglink"))
					{
						CreateLiteralChildControl(SPHttpUtility.HtmlEncode(node.InnerText), controls);
						return;
					}
				}
				else if (!SPUtility.StsCompareStrings(text3, "File"))
				{
					urlToEncode = SPMobileUtility.CreateWikiPageLink(base.TargetWebPartManager.Web.Url, text3, text);
				}
			}
		}
		urlToEncode = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
		urlToEncode = SPMobileUtility.TryAppendMobileQueryString(urlToEncode, redirectToMobilePage: true);
		string newHrefValue = SPHttpUtility.HtmlEncode(urlToEncode);
		string literalText = SPMobileUtility.TryReplaceHrefValue(node.OuterXml, newHrefValue);
		CreateLiteralChildControl(literalText, controls);
	}

	private void CreateLiteralChildControl(string literalText, ControlCollection controls)
	{
		SPMobileControlContainer sPMobileControlContainer = new SPMobileControlContainer();
		literalText = SPMobileUtility.ReplaceUnsupportedCharacter(literalText);
		sPMobileControlContainer.Controls.Add(new Literal
		{
			Text = SPHttpUtility.NoEncode(literalText)
		});
		controls.Add(sPMobileControlContainer);
	}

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

	private void CreateChildControlsFromXmlNode(XmlNode node, ControlCollection controls)
	{
		if (node == null || controls == null)
		{
			return;
		}
		XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["style"] : null);
		if ((xmlAttribute != null && xmlAttribute.Value.Contains("display:none")) || (xmlAttribute != null && xmlAttribute.Value.Contains("overflow:hidden")))
		{
			return;
		}
		bool flag = m_tableTags.Contains(node.Name);
		bool flag2 = m_styleTags.Contains(node.Name);
		if (!flag2 && !flag)
		{
			if (SPUtility.StsCompareStrings(node.Name, "a"))
			{
				CreateLinkChildControlsFromXmlNode(node, controls);
			}
			else if (SPUtility.StsCompareStrings(node.Name, "img"))
			{
				CreateImageChildControlsFromXmlNode(node, controls);
			}
			else
			{
				CreateLiteralChildControl(node.OuterXml, controls);
			}
			return;
		}
		string innerXml = node.InnerXml;
		string value = ((innerXml != null) ? node.InnerXml.Trim() : string.Empty);
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		if (IsWebPartDivTag(node))
		{
			XmlNode firstChild = node.FirstChild;
			if (firstChild != null)
			{
				XmlAttribute xmlAttribute2 = firstChild.Attributes["id"];
				if (xmlAttribute2 != null)
				{
					string iD = xmlAttribute2.Value.Replace("-", "_");
					controls.Add(new SPMobileControlContainer
					{
						ID = iD
					});
				}
				else
				{
					controls.Add(new SPMobileControlContainer());
				}
			}
			return;
		}
		if (flag2 || flag)
		{
			System.Web.UI.MobileControls.Panel panel = new System.Web.UI.MobileControls.Panel();
			panel.Paginate = true;
			System.Web.UI.MobileControls.Panel panel2 = panel;
			CreateStyleChildControl(node, panel2.Controls);
			controls.Add(panel2);
			return;
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			CreateChildControlsFromXmlNode(childNode, controls);
		}
	}

	private void CreateStyleChildControl(XmlNode node, ControlCollection controls)
	{
		if (SPUtility.StsCompareStrings(node.Name, "table"))
		{
			XmlAttribute xmlAttribute = ((node.Attributes != null) ? node.Attributes["border"] : null);
			if (xmlAttribute == null)
			{
				XmlAttribute xmlAttribute2 = node.OwnerDocument.CreateAttribute("border");
				xmlAttribute2.Value = "1";
				node.Attributes.Append(xmlAttribute2);
			}
		}
		bool flag = IsOuterLayoutsZoneDivTag(node);
		string[] array = node.OuterXml.Split(new string[1] { node.InnerXml }, StringSplitOptions.RemoveEmptyEntries);
		if (!flag)
		{
			controls.Add(new Literal
			{
				Text = SPHttpUtility.NoEncode(array[0])
			});
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			CreateChildControlsFromXmlNode(childNode, controls);
		}
		if (!flag)
		{
			controls.Add(new Literal
			{
				Text = SPHttpUtility.NoEncode(array[1])
			});
		}
	}

	private bool IsOuterLayoutsZoneDivTag(XmlNode node)
	{
		return IsTargetDivTag(node, "ms-rte-layoutszone-outer");
	}

	private bool IsWebPartDivTag(XmlNode node)
	{
		return IsTargetDivTag(node, "ms-rte-wpbox");
	}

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

	private void CopyLayoutTableChildNodes(XmlNode node, bool foundLayoutTag, ref XmlDocument targetDoc)
	{
		if (foundLayoutTag && !m_tableTags.Contains(node.Name))
		{
			if (targetDoc.DocumentElement == null)
			{
				targetDoc.AppendChild(targetDoc.CreateElement("div"));
			}
			targetDoc.DocumentElement.AppendChild(targetDoc.ImportNode(node, deep: true));
		}
		else
		{
			if (!node.HasChildNodes)
			{
				return;
			}
			foreach (XmlNode childNode in node.ChildNodes)
			{
				bool flag = foundLayoutTag;
				if (!flag && SPUtility.StsCompareStrings(childNode.Name, "table"))
				{
					XmlAttribute xmlAttribute = childNode.Attributes["id"];
					if (xmlAttribute != null && SPUtility.StsCompareStrings(xmlAttribute.Value, "layoutsTable"))
					{
						flag = true;
					}
				}
				CopyLayoutTableChildNodes(childNode, flag, ref targetDoc);
			}
		}
	}
}
