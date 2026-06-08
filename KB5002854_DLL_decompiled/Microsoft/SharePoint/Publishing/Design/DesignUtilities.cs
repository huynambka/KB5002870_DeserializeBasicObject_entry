using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

internal class DesignUtilities
{
	internal delegate bool IsDesignFileNeedDelete(UpgradeFileData designFile);

	internal const string MessageClass = "ms-design-message";

	internal const string OverrideMasterPageUrlQueryStringKey = "OverrideMasterPageUrl";

	internal const string InDesignPreviewQueryStringKey = "InDesignPreview";

	internal const string HtmlDesignFilesViewId = "HtmlDesignViewNameHtmlDesignFiles";

	internal const string HtmlDesignsAndRelatedFilesViewId = "HtmlDesignViewNameHtmlDesignsAndRelatedFiles";

	internal const string HtmlMasterPagesViewId = "HtmlDesignViewNameHtmlMasterPages";

	internal const string HtmlPageLayoutsViewId = "HtmlDesignViewNameHtmlPageLayouts";

	internal const string DisplayTemplatesViewId = "HtmlDesignViewNameDesignTemplates";

	internal const string AllDeviceChannelsSimpleListingViewId = "HtmlDesignViewNameAllDeviceChannelsSimpleListing";

	internal const string ThemableFolderLocation = "~sitecollection/_catalogs/masterpage/Themable";

	internal const string FeatureParameterNameFileNames = "FileNames";

	internal const char FeatureParameterSeparator = '|';

	internal const string DesignSnippetGalleryUrl = "ComponentHome.aspx";

	private const string HtmlDesignLockedFile = "HtmlDesignLockedFile";

	private const string HtmlDesignNoConversion = "HtmlDesignNoConversion";

	internal const string HtmlDesignConversionSucceeded = "HtmlDesignConversionSucceeded";

	internal const string XmlnsOutputUrl = "XmlnsOutput";

	internal const string AspNameSpaceUrl = "NET";

	internal const string RootMarkupStandardEndTag = "</markup>";

	internal const string MarkupCommentId = "SPM:";

	internal const string MarkupStartCommentId = "MS:";

	internal const string MarkupEndCommentId = "ME:";

	internal const string StartPreviewCommentId = "PS:";

	internal const string EndPreviewCommentId = "PE:";

	internal const string WebPartPreviewCommentId = "WBP: WEBPART PREVIEW PLACEHOLDER";

	internal const string StartSnippetCommentId = "CS:";

	internal const string EndSnippetCommentId = "CE:";

	internal const string SnippetGalleryCommentId = "SPG:";

	internal const string TextCommentId = "DC:";

	internal const string KnownSnippetCommentId = "SID:";

	internal const string DefaultInternalNamespanceName = "url";

	internal const string InvalidConversionToken = "&Invalid=True";

	[ThreadStatic]
	private static bool isDesignLockerDisabled;

	private static Regex xmlDeclarationRegex = new Regex("<\\?.*\\?>", RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex startSnippetComment = new Regex("CS:(.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex markupComment = new Regex("(SPM:|MS:|ME:)(?'markup'.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex cphStartDirective = new Regex("(<asp:ContentPlaceHolder.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex markupPageDirective = new Regex("<%\\s*@\\s*Register\\s*Tagprefix=\"([^\"]*)\"\\s*(.*)%>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex markupStartDirective = new Regex("^[\\s\\t\\v\\n]*<(([^/][\\S]*):|)([^:/ \\f\\n\\r\\t\\v!]+)(.*[^/]|)(/>|>)", RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex markupCloseDirective = new Regex("</((\\S*):|)([^:]+)>", RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex startPreviewComment = new Regex("PS:(.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex endPreviewComment = new Regex("PE:(.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex endSnippetComment = new Regex("CE:(.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex snippetGalleryComment = new Regex("SPG:(.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex textComment = new Regex("DC:(.*)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static Regex knownSnippetComment = new Regex("SID:( *)(?'id'[\\S]*)( .*|)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	private static readonly Regex rawResourceStringRegex = new Regex("^\\$Resources:\\s*[\\w\\.]+\\s*,\\s*\\w+\\s*;?$", RegexOptions.Compiled | RegexOptions.Singleline);

	internal static bool IsDesignLockerEnabled => !isDesignLockerDisabled;

	internal static List<UpgradeFileData> GetUpgradeFileList(SPWeb web, IDictionary<string, string> parameters)
	{
		List<UpgradeFileData> list = new List<UpgradeFileData>();
		if (parameters == null || !parameters.ContainsKey("FileNames") || string.IsNullOrWhiteSpace(parameters["FileNames"]))
		{
			return list;
		}
		string[] array = parameters["FileNames"].Split('|');
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(new UpgradeFileData(web, text.Trim()));
			}
		}
		return list;
	}

	internal static List<UpgradeFileData> GetMasterPageUpgradeFileList(SPWeb web)
	{
		List<UpgradeFileData> list = new List<UpgradeFileData>();
		list.Add(new UpgradeFileData(web, "seattle.master", "seattle_old.master"));
		list.Add(new UpgradeFileData(web, "seattle.html", "seattle_old.html"));
		list.Add(new UpgradeFileData(web, "oslo.master", "oslo_old.master"));
		list.Add(new UpgradeFileData(web, "oslo.html", "oslo_old.html"));
		return list;
	}

	internal static void DeleteDesignFilesIfTrue(List<UpgradeFileData> fileList, IsDesignFileNeedDelete deleteCheck)
	{
		if (fileList.Count <= 0)
		{
			return;
		}
		SPEventReceiverDefinition val = null;
		SPWeb web = fileList[0].web;
		SPList catalog = web.GetCatalog((SPListTemplateType)116);
		if (catalog == null)
		{
			return;
		}
		try
		{
			val = FeatureUtility.EnsureRemoved(typeof(BlockDeletionOfInUseItemsEventReceiver), (SPEventReceiverType)3, catalog.EventReceivers);
			foreach (UpgradeFileData file in fileList)
			{
				if (deleteCheck(file))
				{
					file.Delete();
				}
			}
		}
		finally
		{
			if (val != null)
			{
				FeatureUtility.EnsureAdded(val, catalog.EventReceivers);
			}
		}
	}

	internal static void EnableDesignLocker()
	{
		isDesignLockerDisabled = false;
	}

	internal static void DisableDesignLocker()
	{
		isDesignLockerDisabled = true;
	}

	internal static string GetEventKey(SPItemEventProperties properties)
	{
		if (properties.BeforeUrl != null)
		{
			return GetEventKey(properties.BeforeUrl);
		}
		if (properties.AfterUrl != null)
		{
			return GetEventKey(properties.AfterUrl);
		}
		return null;
	}

	internal static string GetEventKey(string editableUrl)
	{
		if (editableUrl.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
		{
			return editableUrl;
		}
		if (editableUrl.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
		{
			return editableUrl + "l";
		}
		return AssociatedFile.GetEditableHtmlFullUrl(editableUrl);
	}

	internal static FileWithStatus GetFileWithStatus(SPWeb web, SPListItem item)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		string name = item.Name;
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DisplayTemplateContentTypeId.DisplayBase) && (name.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".htm", StringComparison.OrdinalIgnoreCase)))
		{
			return new DisplayTemplateDesignFile(web, item);
		}
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DisplayTemplateContentTypeId.Code) && name.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
		{
			SPListItem editableListItem = AssociatedFile.GetEditableListItem(web, CommonUtilities.ConcatUrls(web.ServerRelativeUrl, item.Url));
			return new DisplayTemplateDesignFile(web, editableListItem);
		}
		if (IsHtmlMasterDesign(name, contentTypeId))
		{
			return new DesignFile(web, item, DesignFile.DesignFileType.Master);
		}
		if (IsHtmlPageLayoutDesign(name, contentTypeId))
		{
			return new DesignFile(web, item, DesignFile.DesignFileType.PageLayout);
		}
		return new FileWithStatus(web, item);
	}

	internal static bool IsHtmlMasterDesign(string fileName, SPContentTypeId itemContentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (((SPContentTypeId)(ref itemContentType)).IsChildOf(ContentTypeId.HtmlMasterPage))
		{
			if (!fileName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
			{
				return fileName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal static bool IsHtmlPageLayoutDesign(string fileName, SPContentTypeId itemContentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (((SPContentTypeId)(ref itemContentType)).IsChildOf(ContentTypeId.HtmlPageLayout))
		{
			if (!fileName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
			{
				return fileName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal static bool IsSharePointMaster(string fileName, SPContentTypeId itemContentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (((SPContentTypeId)(ref itemContentType)).IsChildOf(ContentTypeId.MasterPage))
		{
			return fileName.EndsWith(".master", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsSharePointPageLayout(string fileName, SPContentTypeId itemContentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (((SPContentTypeId)(ref itemContentType)).IsChildOf(ContentTypeId.PageLayout))
		{
			return fileName.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsFileLocked(SPListItem item)
	{
		object obj = item.Properties["HtmlDesignLockedFile"];
		return obj != null;
	}

	internal static bool IsNoConversionEnabled(SPListItem item)
	{
		object obj = item.Properties["HtmlDesignNoConversion"];
		return obj != null;
	}

	internal static void RemoveNoConversionEnabled(SPListItem item)
	{
		item.Properties["HtmlDesignNoConversion"] = null;
	}

	internal static void SetNoConversionEnabled(SPListItem item)
	{
		item.Properties["HtmlDesignNoConversion"] = 1;
	}

	internal static bool IsFileUnghosted(SPFile file)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)file.CustomizedPageStatus == 2;
	}

	internal static void LockFile(SPListItem item)
	{
		item.Properties["HtmlDesignLockedFile"] = true;
	}

	internal static bool IsRemovingLockProperty(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			return false;
		}
		if (properties.BeforeProperties["HtmlDesignLockedFile"] != null && properties.AfterProperties["HtmlDesignLockedFile"] == null)
		{
			return true;
		}
		return false;
	}

	internal static void UnLockFile(SPListItem item)
	{
		item.Properties["HtmlDesignLockedFile"] = null;
	}

	internal static bool IsConversionSucceeded(SPListItem item)
	{
		return Convert.ToBoolean(item.Properties["HtmlDesignConversionSucceeded"], CultureInfo.InvariantCulture);
	}

	internal static SPFolder GetListItemFolder(SPList list, SPListItem listItem)
	{
		if (listItem.Folder != null)
		{
			return listItem.Folder;
		}
		return list.RootFolder;
	}

	internal static SPListItem GetFileAtUrlIfExist(SPWeb web, string url)
	{
		try
		{
			return web.GetListItem(url);
		}
		catch (FileNotFoundException)
		{
		}
		return null;
	}

	internal static string GetImageUrl(string imageName)
	{
		return CommonUtilities.ConcatUrls("/", CommonUtilities.ConcatUrls(SPUtility.ContextLayoutsFolder, CommonUtilities.ConcatUrls("Images", imageName)));
	}

	internal static void SetAttributeIfNotSet(XElement element, string name, string value)
	{
		XAttribute xAttribute = element.Attribute(name);
		if (xAttribute == null)
		{
			element.SetAttributeValue(name, value);
		}
	}

	internal static void MoveAllChildToNewElement(XElement from, XElement to)
	{
		foreach (XNode item in from.Nodes().ToList())
		{
			if (item != to)
			{
				item.Remove();
				to.Add(item);
			}
		}
	}

	internal static XElement GetFirstChildElementWithNodeName(XElement parent, string nodeName)
	{
		IEnumerable<XElement> source = from item in parent.Elements().AsParallel()
			where item.Name.LocalName.Equals(nodeName, StringComparison.OrdinalIgnoreCase)
			select item;
		int num = source.Count();
		if (num == 1)
		{
			return source.First();
		}
		return null;
	}

	internal static bool GetSingleElementOrCreate(XElement parent, string nodeName, XNamespace nameSpace, out XElement element)
	{
		IEnumerable<XElement> source = from item in parent.Descendants().AsParallel()
			where item.Name.LocalName.Equals(nodeName, StringComparison.OrdinalIgnoreCase)
			select item;
		switch (source.Count())
		{
		case 1:
			element = source.First();
			return false;
		case 0:
			if (nameSpace != null)
			{
				element = new XElement(nameSpace + nodeName);
			}
			else
			{
				element = new XElement(nodeName);
			}
			parent.AddFirst(element);
			return true;
		default:
			ThrowDesignExceptionWithLineNumber("ErrorHtmlConversionMultipleTagFound", source.Last(), null, "<" + nodeName + ">");
			element = null;
			return false;
		}
	}

	internal static void ThrowDesignExceptionWithLineNumber(string id, XNode node, Exception innerException, object val)
	{
		throw new DesignException(Resources.GetFormattedString(id, GetXmlLineNumber(node), val), innerException);
	}

	internal static int GetXmlLineNumber(XNode node)
	{
		return ((IXmlLineInfo)node)?.LineNumber ?? (-1);
	}

	internal static bool IsNotChildOfContentPlaceHolderNode(XNode node)
	{
		for (XElement parent = node.Parent; parent != null; parent = parent.Parent)
		{
			if (parent.Name != null && parent.Name.LocalName != null && parent.Name.LocalName.Equals("contentplaceholder", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		return true;
	}

	internal static bool IsNodeInContainer(XNode container, XNode node)
	{
		for (XElement parent = node.Parent; parent != null; parent = parent.Parent)
		{
			if (parent == container)
			{
				return true;
			}
		}
		return false;
	}

	internal static void AddPageDirective(XElement root, string tagPrefix, string dllInfo)
	{
		XNamespace namespaceOfPrefix = root.GetNamespaceOfPrefix(tagPrefix);
		if (namespaceOfPrefix == null)
		{
			root.Add(new XAttribute(XNamespace.Xmlns + tagPrefix, dllInfo));
		}
	}

	internal static IEnumerable<XElement> GetContentPlaceHoldersDescendants(XElement node, bool includingHidden)
	{
		return from item in node.Descendants().AsParallel()
			where item.Name.LocalName.Equals("contentplaceholder", StringComparison.OrdinalIgnoreCase) && (includingHidden || item.Attribute("Visible") == null || item.Attribute("Visible").Value.Equals("True", StringComparison.OrdinalIgnoreCase))
			select item;
	}

	internal static string GetElementAttributeIgnoreCase(XElement node, string name)
	{
		string result = null;
		if (node == null || name == null)
		{
			return result;
		}
		IEnumerable<XAttribute> source = from item in node.Attributes().AsParallel()
			where item.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase)
			select item;
		XAttribute xAttribute = source.FirstOrDefault();
		if (xAttribute != null)
		{
			result = xAttribute.Value;
		}
		return result;
	}

	internal static bool TryCopyNodeChildren(XElement fromNode, XElement toNode)
	{
		if (fromNode == null || toNode == null)
		{
			return false;
		}
		foreach (XNode item in fromNode.Nodes())
		{
			toNode.Add(item);
		}
		return true;
	}

	internal static void RemoveChildContentPlaceHolders(XElement cph)
	{
		IEnumerable<XElement> contentPlaceHoldersDescendants = GetContentPlaceHoldersDescendants(cph, includingHidden: true);
		foreach (XElement item in contentPlaceHoldersDescendants.ToList())
		{
			RemoveNodeAndKeepChildren(item);
		}
	}

	internal static void RemoveChromeElements(XElement node)
	{
		foreach (XNode item in node.Nodes().ToList())
		{
			if (!(item is XElement xElement))
			{
				item.Remove();
				continue;
			}
			string localName = xElement.Name.LocalName;
			if (string.Equals(localName, "contentplaceholder", StringComparison.OrdinalIgnoreCase))
			{
				string elementAttributeIgnoreCase = GetElementAttributeIgnoreCase(xElement, "Visible");
				if (string.IsNullOrEmpty(elementAttributeIgnoreCase) || !string.Equals(elementAttributeIgnoreCase, "false", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
			}
			else
			{
				if (string.Equals(localName, "script", StringComparison.OrdinalIgnoreCase) || string.Equals(localName, "style", StringComparison.OrdinalIgnoreCase) || string.Equals(localName, "link", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (string.Equals(localName, "head", StringComparison.OrdinalIgnoreCase) || string.Equals(localName, "body", StringComparison.OrdinalIgnoreCase))
				{
					RemoveChromeElements(xElement);
					continue;
				}
			}
			RemoveChromeElements(xElement);
			RemoveNodeAndKeepChildren(xElement);
		}
	}

	internal static void RemoveNodeAndKeepChildren(XElement node)
	{
		XElement parent = node.Parent;
		foreach (XNode item in node.Nodes())
		{
			node.AddBeforeSelf(item);
		}
		node.Remove();
		if (!parent.HasElements)
		{
			parent.Add(new XText(""));
		}
	}

	internal static void GenerateRegisterTagOnNode(XElement element, TextWriter writer)
	{
		foreach (XAttribute item in (from a in element.Attributes()
			where a.IsNamespaceDeclaration
			select a).ToList())
		{
			string value = item.Value;
			if (IsRegisterNamespace(value))
			{
				writer.WriteLine("<%@Register TagPrefix=\"" + item.Name.LocalName + "\" " + value + "%>");
			}
		}
	}

	internal static void GenerateWebServiceRegisterElementOnNode(XElement markupTree, XElement registerParent)
	{
		foreach (XAttribute item in (from a in markupTree.Attributes()
			where a.IsNamespaceDeclaration
			select a).ToList())
		{
			string value = item.Value;
			if (IsRegisterNamespace(value))
			{
				registerParent.Add(XElement.Parse("<Register TagPrefix=\"" + item.Name.LocalName + "\" " + value + "/>"));
			}
		}
	}

	internal static string GetHashCodeForNode(XNode node)
	{
		return node.GetHashCode().ToString(CultureInfo.InvariantCulture);
	}

	internal static bool IsRegisterNamespace(string namespaceValue)
	{
		if (namespaceValue != null)
		{
			if (namespaceValue.IndexOf("Namespace", StringComparison.OrdinalIgnoreCase) == -1)
			{
				return namespaceValue.IndexOf("TagName", StringComparison.OrdinalIgnoreCase) != -1;
			}
			return true;
		}
		return false;
	}

	internal static XNode CreateSharePointMarkupLine(string markup, bool useLiteral, string markupIdentifier, XElement snippetRoot)
	{
		if (useLiteral)
		{
			XNamespace namespaceOfPrefix = snippetRoot.GetNamespaceOfPrefix("asp");
			return new XElement(namespaceOfPrefix + "Literal", new XAttribute("text", "<!--" + markupIdentifier + markup + "-->"), new XAttribute("runat", "server"));
		}
		return new XComment(markupIdentifier + markup);
	}

	internal static void AddSPMRegisterTagNode(XElement markupRoot, XElement snippetRoot, bool useLiteral)
	{
		foreach (XAttribute item in (from a in markupRoot.Attributes()
			where a.IsNamespaceDeclaration
			select a).ToList())
		{
			string value = item.Value;
			if (IsRegisterNamespace(value))
			{
				snippetRoot.Add(CreateSharePointMarkupLine("<%@Register Tagprefix=\"" + item.Name.LocalName + "\" " + value + "%>", useLiteral, "SPM:", snippetRoot));
			}
		}
	}

	internal static void TransferNamespaces(XElement from, XElement to)
	{
		foreach (XAttribute item in (from a in @from.Attributes()
			where a.IsNamespaceDeclaration
			select a).ToList())
		{
			to.Add(item);
		}
	}

	internal static XElement SetMarkupTree(XElement markupNode, string markup)
	{
		string text = markupNode.ToString();
		markup = xmlDeclarationRegex.Replace(markup, string.Empty);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(text.Replace("/>", ">").Replace("</" + markupNode.Name.LocalName + ">", ""));
		stringBuilder.Append(markup);
		stringBuilder.Append("</markup>");
		return XElement.Parse(stringBuilder.ToString());
	}

	internal static XElement CloneNode(XElement node, XElement targetNode)
	{
		XNamespace xNamespace = node.Name.Namespace;
		string text = string.Empty;
		XElement xElement;
		if (xNamespace == XNamespace.None)
		{
			xElement = new XElement(node.Name.LocalName);
		}
		else
		{
			text = node.GetPrefixOfNamespace(xNamespace);
			if (string.IsNullOrEmpty(text))
			{
				xElement = new XElement(xNamespace + node.Name.LocalName, new XAttribute("xmlns", xNamespace));
			}
			else
			{
				XNamespace namespaceOfPrefix = targetNode.GetNamespaceOfPrefix(text);
				xElement = ((!(namespaceOfPrefix != null)) ? new XElement(xNamespace + node.Name.LocalName, new XAttribute(XNamespace.Xmlns + text, xNamespace)) : new XElement(namespaceOfPrefix + node.Name.LocalName));
			}
		}
		if (!node.IsEmpty)
		{
			xElement.Value = "";
		}
		foreach (XAttribute item in node.Attributes())
		{
			xNamespace = item.Name.Namespace;
			if (xNamespace == XNamespace.None)
			{
				xElement.SetAttributeValue(item.Name, item.Value);
				continue;
			}
			string prefixOfNamespace = node.GetPrefixOfNamespace(xNamespace);
			XNamespace xNamespace2 = null;
			if (string.IsNullOrEmpty(prefixOfNamespace))
			{
				xNamespace2 = targetNode.GetNamespaceOfPrefix(prefixOfNamespace);
			}
			if (prefixOfNamespace != "xmlns" && xNamespace2 == null && xElement.Attribute(XNamespace.Xmlns + prefixOfNamespace) == null)
			{
				xElement.Add(new XAttribute(XNamespace.Xmlns + prefixOfNamespace, xNamespace));
			}
			if (prefixOfNamespace != "xmlns" || string.CompareOrdinal(item.Name.LocalName, text) != 0)
			{
				if (xNamespace2 != null)
				{
					xElement.Add(new XAttribute(xNamespace2 + item.Name.LocalName, item.Value));
				}
				else
				{
					xElement.Add(new XAttribute(xNamespace + item.Name.LocalName, item.Value));
				}
			}
		}
		return xElement;
	}

	internal static void AddChildrenToNode(XElement node, XElement parent)
	{
		foreach (XNode item in parent.Nodes())
		{
			node.Add(item);
		}
	}

	internal static void AddChildrenToStartOfNode(XElement node, XElement parent)
	{
		foreach (XNode item in parent.Nodes().Reverse())
		{
			node.AddFirst(item);
		}
	}

	internal static void AddChildrenBeforeNode(XNode node, XElement parent)
	{
		foreach (XNode item in parent.Nodes())
		{
			node.AddBeforeSelf(item);
		}
	}

	internal static string GenerateMarkupStringFromTree(XElement tree, bool shouldIndent, Action<TextWriter> preHandler)
	{
		return GenerateMarkupString(shouldIndent, shouldEmitNamespace: false, delegate(TextWriter writer, XmlWriter xmlWriter)
		{
			preHandler(writer);
			foreach (XNode item in tree.Nodes())
			{
				item.WriteTo(xmlWriter);
			}
		});
	}

	internal static string GenerateMarkupStringForNode(XElement node, bool shouldIndent)
	{
		return GenerateMarkupString(shouldIndent, shouldEmitNamespace: true, delegate(TextWriter writer, XmlWriter xmlWriter)
		{
			node.WriteTo(xmlWriter);
			xmlWriter.Flush();
		});
	}

	private static string GenerateMarkupString(bool shouldIndent, bool shouldEmitNamespace, Action<TextWriter, XmlWriter> writerHandler)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			using MarkupXmlWriter arg = new MarkupXmlWriter(stringWriter, shouldIndent, shouldEmitNamespace);
			writerHandler(stringWriter, arg);
		}
		return stringBuilder.ToString().Trim();
	}

	internal static void ReplaceNodeWithContainerNodes(XElement node, XElement container)
	{
		if (container == null || node == null)
		{
			return;
		}
		foreach (XNode item in container.Nodes())
		{
			node.AddBeforeSelf(item);
		}
		node.Remove();
	}

	internal static string FixupCustomMarkupSnippet(string customMarkup, string componentName)
	{
		if (string.IsNullOrWhiteSpace(customMarkup))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<!--CS: " + string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignStartSnippetComment"), new object[1] { componentName }) + "-->\n");
		int num = 0;
		int num2 = 0;
		string[] array = customMarkup.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
		checked
		{
			foreach (string text in array)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (num == num2)
					{
						stringBuilder.Append("<!--");
						stringBuilder.Append("SPM:");
					}
					num += text.Split(new string[1] { "<" }, StringSplitOptions.None).Length - 1;
					num2 += text.Split(new string[1] { ">" }, StringSplitOptions.None).Length - 1;
					stringBuilder.Append(text.Replace("\r", string.Empty));
					if (num == num2)
					{
						stringBuilder.Append("-->");
					}
					stringBuilder.Append("\n");
				}
				else
				{
					stringBuilder.Append(text);
					stringBuilder.Append("\n");
				}
			}
			stringBuilder.Append("<!--CE: " + string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignEndSnippetComment"), new object[1] { componentName }) + "-->");
			if (num != num2)
			{
				ULS.SendTraceTag(1148235u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Custom snippet contain unevent number of open av close brackets:{0}, {1}", num, num2);
				return Resources.GetString("HtmlDesignCustomSnippetError");
			}
			return stringBuilder.ToString();
		}
	}

	internal static bool IsMarkupComment(XComment commentNode, out string markupLine)
	{
		Match match = markupComment.Match(commentNode.Value);
		markupLine = match.Groups["markup"].Value;
		return match.Success;
	}

	internal static bool IsMarkupPageDirectiveComment(string markup, out Match markupPageDirectiveMatch)
	{
		markupPageDirectiveMatch = markupPageDirective.Match(markup);
		return markupPageDirectiveMatch.Success;
	}

	internal static bool IsContentPlaceHolderStartComment(string markup, out Match markupStartMatch)
	{
		Match match = cphStartDirective.Match(markup);
		markupStartMatch = markupStartDirective.Match(markup);
		if (match.Success)
		{
			return markupStartMatch.Success;
		}
		return false;
	}

	internal static bool IsMarkupStartComment(string markup, out Match markupStartMatch)
	{
		markupStartMatch = markupStartDirective.Match(markup);
		return markupStartMatch.Success;
	}

	internal static bool IsMarkupStartComment(string markup, string xmlNameSpace, string directiveName)
	{
		if (IsMarkupStartComment(markup, out var markupStartMatch) && string.Compare(markupStartMatch.Groups[2].Value, xmlNameSpace, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return string.Compare(markupStartMatch.Groups[3].Value, directiveName, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	internal static bool IsMarkupCloseComment(string markup, out Match markupCloseMatch)
	{
		markupCloseMatch = markupCloseDirective.Match(markup);
		return markupCloseMatch.Success;
	}

	internal static bool IsMarkupCloseComment(string markup, string xmlNameSpace, string directiveName)
	{
		if (IsMarkupCloseComment(markup, out var markupCloseMatch) && markupCloseMatch.Groups[2].Value == xmlNameSpace)
		{
			return markupCloseMatch.Groups[3].Value == directiveName;
		}
		return false;
	}

	internal static bool IsStartPreviewComment(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		Match match = startPreviewComment.Match(node.Value);
		return match.Success;
	}

	internal static bool IsEndPreviewComment(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		Match match = endPreviewComment.Match(node.Value);
		return match.Success;
	}

	internal static bool IsTextComment(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		Match match = textComment.Match(node.Value);
		return match.Success;
	}

	internal static bool IsKnownSnippetComment(XComment node, out Match knownSnippetMatch)
	{
		knownSnippetMatch = null;
		if (node == null || node.Value == null)
		{
			return false;
		}
		knownSnippetMatch = knownSnippetComment.Match(node.Value);
		return knownSnippetMatch.Success;
	}

	internal static bool IsSnippetGalleryComment(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		Match match = snippetGalleryComment.Match(node.Value);
		return match.Success;
	}

	internal static bool IsStartSnippetComment(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		Match match = startSnippetComment.Match(node.Value);
		return match.Success;
	}

	internal static bool IsEndSnippetComment(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		Match match = endSnippetComment.Match(node.Value);
		return match.Success;
	}

	internal static bool IsPropertyDemotion(XComment node)
	{
		if (node == null || node.Value == null)
		{
			return false;
		}
		return node.Value.IndexOf("mso:CustomDocumentProperties", StringComparison.OrdinalIgnoreCase) != -1;
	}

	internal static bool IsWebPart(XElement node)
	{
		XAttribute xAttribute = node.Attribute("WebPart");
		if (xAttribute == null)
		{
			xAttribute = node.Attribute("webpart");
		}
		if (xAttribute != null)
		{
			return string.Compare(xAttribute.Value, "true", StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	internal static bool IsControlContainsType(Control webPartControlObject, Type t)
	{
		bool flag = webPartControlObject.GetType().IsSubclassOf(t);
		if (!flag)
		{
			foreach (Control control in webPartControlObject.Controls)
			{
				if (control.GetType().IsSubclassOf(t))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	internal static bool IsRawResourcesString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		value = value.Trim();
		if (value.StartsWith("$Resources", StringComparison.OrdinalIgnoreCase) && rawResourceStringRegex.IsMatch(value))
		{
			return true;
		}
		return false;
	}

	internal static void AddAngleBracketsForResourceString(XElement node)
	{
		if (node == null || node.IsEmpty)
		{
			return;
		}
		IEnumerable<XAttribute> enumerable = from item in node.DescendantsAndSelf().Attributes().AsParallel()
			where IsRawResourcesString(item.Value)
			select item;
		foreach (XAttribute item in enumerable)
		{
			item.Value = "<%" + item.Value.Trim() + "%>";
		}
		IEnumerable<XText> enumerable2 = from item in node.DescendantNodesAndSelf().AsParallel().OfType<XText>()
				.ToList()
			where IsRawResourcesString(item.Value)
			select item;
		foreach (XText item2 in enumerable2)
		{
			item2.Value = "<%" + item2.Value.Trim() + "%>";
		}
	}

	internal static void RemoveAngleBracketsForResourceString(XElement node)
	{
		if (node == null || node.IsEmpty)
		{
			return;
		}
		IEnumerable<XAttribute> enumerable = from item in node.DescendantsAndSelf().Attributes().AsParallel()
			where !string.IsNullOrEmpty(item.Value) && item.Value.StartsWith("<%", StringComparison.OrdinalIgnoreCase) && item.Value.EndsWith("%>", StringComparison.OrdinalIgnoreCase)
			select item;
		foreach (XAttribute item in enumerable)
		{
			string value = item.Value;
			int length = value.Length;
			value = value.Substring(2, checked(length - 4)).Trim();
			if (!string.IsNullOrEmpty(value) && IsRawResourcesString(value))
			{
				item.Value = value;
			}
		}
	}

	internal static bool HandleIfPropertyDemotion(XComment comment)
	{
		if (IsPropertyDemotion(comment))
		{
			comment.Remove();
			return true;
		}
		return false;
	}

	internal static bool HandleIfStartSnippet(XComment comment)
	{
		if (IsStartSnippetComment(comment))
		{
			comment.Remove();
			return true;
		}
		return false;
	}

	internal static bool HandleIfCloseSnippet(XComment comment)
	{
		if (IsEndSnippetComment(comment))
		{
			comment.Remove();
			return true;
		}
		return false;
	}

	internal static bool HandleIfMarkupComment(XComment commentNode, bool thowOnCloseTags, bool convertToPageLayout, out XNode markupNode)
	{
		string markupLine = null;
		if (IsMarkupComment(commentNode, out markupLine))
		{
			if (IsContentPlaceHolderStartComment(markupLine, out var markupStartMatch))
			{
				markupNode = HandleMarkupComment(commentNode, markupStartMatch, convertToPageLayout);
				return true;
			}
			if (convertToPageLayout)
			{
				markupNode = null;
				return false;
			}
			if (IsMarkupPageDirectiveComment(markupLine, out markupStartMatch))
			{
				HandlePageDirectiveComment(commentNode, markupStartMatch);
			}
			else if (thowOnCloseTags && IsMarkupCloseComment(markupLine, out markupStartMatch))
			{
				ThrowDesignExceptionWithLineNumber("ErrorHtmlConversionFoundEndTagButNotStartTag", commentNode, null, commentNode.Value);
			}
			else
			{
				if (IsMarkupStartComment(markupLine, out markupStartMatch))
				{
					markupNode = HandleMarkupComment(commentNode, markupStartMatch, convertToPageLayout);
					return true;
				}
				if (!string.IsNullOrEmpty(markupLine))
				{
					markupNode = new XText(markupLine);
					commentNode.ReplaceWith(markupNode);
					return true;
				}
			}
		}
		markupNode = null;
		return false;
	}

	internal static bool HandleIfMarkupCloseComment(XComment comment, string xmlNameSpace, string directiveName)
	{
		if (IsMarkupCloseComment(comment.Value, xmlNameSpace, directiveName))
		{
			comment.Remove();
			return true;
		}
		return false;
	}

	internal static bool HandleIfTextComment(XComment comment)
	{
		if (IsTextComment(comment))
		{
			comment.Remove();
			return true;
		}
		return false;
	}

	internal static bool HandleIfKnownSnippet(XComment comment)
	{
		if (IsKnownSnippetComment(comment, out var knownSnippetMatch))
		{
			if (Enum.TryParse<KnownSnippetType>(knownSnippetMatch.Groups["id"].Value, out var result))
			{
				string text = null;
				KnownSnippetType knownSnippetType = result;
				if (knownSnippetType == KnownSnippetType.SmallRibbon)
				{
					text = "<PublishingRibbon:PublishingRibbon runat=\"server\" />";
				}
				if (text != null)
				{
					CreateMarkupTreeAndAddBeforeComment(text, comment);
				}
			}
			comment.Remove();
			return true;
		}
		return false;
	}

	private static void CreateMarkupTreeAndAddBeforeComment(string markup, XComment comment)
	{
		XElement markupNode = new XElement("markup");
		ComponentMarkup.AddPageDirectives(markupNode, ComponentMarkup.PageDirectives.WebControlsNameSpace | ComponentMarkup.PageDirectives.WebPartPagesNameSpace | ComponentMarkup.PageDirectives.MUISelectorControl | ComponentMarkup.PageDirectives.WelcomeControl | ComponentMarkup.PageDirectives.PublishingRibbonControl);
		markupNode = SetMarkupTree(markupNode, markup);
		ComponentMarkup.AddPageDirectives(comment.Document.Root, ComponentMarkup.PageDirectives.WebControlsNameSpace | ComponentMarkup.PageDirectives.WebPartPagesNameSpace | ComponentMarkup.PageDirectives.MUISelectorControl | ComponentMarkup.PageDirectives.WelcomeControl | ComponentMarkup.PageDirectives.PublishingRibbonControl);
		AddChildrenBeforeNode(comment, markupNode);
	}

	internal static bool HandleIfPreviewComment(XComment commentNode, out XNode nextNode)
	{
		if (IsStartPreviewComment(commentNode))
		{
			HandlePreview(commentNode, out nextNode);
			return true;
		}
		if (IsEndPreviewComment(commentNode))
		{
			ThrowDesignExceptionWithLineNumber("ErrorHtmlConversionFoundEndPreviewButNotStartPreview", commentNode, null, null);
		}
		nextNode = null;
		return false;
	}

	internal static void HandlePageDirectiveComment(XComment node, Match pageDirectiveMatch)
	{
		string value = pageDirectiveMatch.Groups[1].Value;
		string value2 = pageDirectiveMatch.Groups[2].Value;
		AddPageDirective(node.Document.Root, value, value2);
		node.Remove();
	}

	internal static string GetNameSpaceFromRoot(XNode node, string nameSpace)
	{
		if (node == null || node.Document == null || node.Document.Root == null || string.IsNullOrEmpty(nameSpace))
		{
			return null;
		}
		XNamespace namespaceOfPrefix = node.Document.Root.GetNamespaceOfPrefix(nameSpace);
		if (namespaceOfPrefix == null)
		{
			return "url";
		}
		return namespaceOfPrefix.NamespaceName;
	}

	internal static XElement GenerateMarkupNode(XComment node, string xmlNameSpace, string directiveName, string parameters)
	{
		string text;
		if (string.IsNullOrEmpty(xmlNameSpace))
		{
			text = "<" + directiveName + parameters + "/>";
		}
		else
		{
			bool flag = false;
			string[] array = parameters.Split();
			foreach (string text2 in array)
			{
				if (text2.StartsWith("xmlns:" + xmlNameSpace + "=", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			string text3 = " ";
			if (!flag)
			{
				string nameSpaceFromRoot = GetNameSpaceFromRoot(node, xmlNameSpace);
				text3 = " xmlns:" + xmlNameSpace + "='" + nameSpaceFromRoot + "' ";
			}
			text = "<" + xmlNameSpace + ":" + directiveName + text3 + parameters + "/>";
		}
		XElement result = null;
		try
		{
			result = XElement.Parse(text);
		}
		catch (XmlException innerException)
		{
			ThrowDesignExceptionWithLineNumber("ErrorHtmlConversionInvalidSharePointMarkup", node, innerException, null);
		}
		return result;
	}

	internal static XNode HandleMarkupComment(XComment node, Match startMatch, bool convertToPageLayout)
	{
		string value = startMatch.Groups[2].Value;
		string value2 = startMatch.Groups[3].Value;
		string value3 = startMatch.Groups[4].Value;
		bool flag = startMatch.Groups[5].Value == "/>";
		XElement xElement = GenerateMarkupNode(node, value, value2, value3);
		node.ReplaceWith(xElement);
		if (!flag)
		{
			FindClosingTag(node, xElement, value, value2, convertToPageLayout);
		}
		return xElement;
	}

	internal static void FindClosingTag(XComment node, XElement markupElement, string xmlNameSpace, string directiveName, bool convertToPageLayout)
	{
		bool flag = false;
		XNode xNode = markupElement.NextNode;
		while (!flag && xNode != null)
		{
			XNode xNode2 = xNode.NextNode;
			if (xNode is XComment xComment)
			{
				XNode markupNode;
				if (HandleIfMarkupCloseComment(xComment, xmlNameSpace, directiveName))
				{
					flag = true;
				}
				else if (HandleIfMarkupComment(xComment, thowOnCloseTags: false, convertToPageLayout, out markupNode))
				{
					xNode = markupNode;
					xNode2 = markupNode.NextNode;
				}
				else if (!convertToPageLayout && HandleIfPreviewComment(xComment, out markupNode))
				{
					xNode2 = markupNode;
				}
			}
			if (xNode.Parent != null)
			{
				xNode.Remove();
				markupElement.Add(xNode);
			}
			xNode = xNode2;
		}
		if (!flag)
		{
			ThrowDesignExceptionWithLineNumber("ErrorHtmlConversionMissingCloseTag", node, null, markupElement.Name.LocalName.ToString());
		}
	}

	internal static void HandlePreview(XComment node, out XNode nextNode)
	{
		nextNode = null;
		bool flag = false;
		XNode xNode = node;
		while (!flag && xNode != null)
		{
			nextNode = null;
			if (xNode.NodeType == XmlNodeType.Comment && IsEndPreviewComment((XComment)xNode))
			{
				flag = true;
			}
			else if (xNode.NodeType == XmlNodeType.Element)
			{
				XElement xElement = (XElement)xNode;
				nextNode = xElement.FirstNode;
				foreach (XNode item in xElement.Nodes().ToList())
				{
					item.Remove();
					xNode.AddBeforeSelf(item);
				}
			}
			if (nextNode == null)
			{
				nextNode = xNode.NextNode;
			}
			xNode.Remove();
			xNode = nextNode;
		}
	}

	internal static void GenerateTypeTag(StreamWriter writer, DesignFile.DesignFileType designType, bool parseError)
	{
		if (designType == DesignFile.DesignFileType.Master)
		{
			if (parseError)
			{
				Type typeFromHandle = typeof(ConversionErrorMasterPage);
				writer.WriteLine("<%@Master language=\"C#\" Inherits=\"" + typeFromHandle.AssemblyQualifiedName + "\"%>");
			}
			else
			{
				writer.WriteLine("<%@Master language=\"C#\"%>");
			}
		}
		else if (parseError)
		{
			Type typeFromHandle2 = typeof(ConversionErrorPageLayout);
			writer.WriteLine("<%@Page language=\"C#\" Inherits=\"" + typeFromHandle2.AssemblyQualifiedName + "\"%>");
		}
		else
		{
			Type typeFromHandle3 = typeof(PublishingLayoutPage);
			writer.WriteLine("<%@Page language=\"C#\" Inherits=\"" + typeFromHandle3.AssemblyQualifiedName + "\" %>");
		}
	}

	internal static void GenerateJSComment(StreamWriter writer, string commentText)
	{
		string text = commentText.Replace("*/", "_*_/");
		writer.WriteLine("/* " + text + " */");
	}

	internal static void ShowPreviewWithMaster(string masterUrl)
	{
		SPUtility.Redirect(GetPreviewWithMaster(masterUrl), (SPRedirectFlags)0, HttpContext.Current);
	}

	internal static string GetPreviewWithMaster(string masterUrl)
	{
		SPContext current = SPContext.Current;
		SPWeb web = current.Web;
		return SPUtility.GetWebLayoutsFolder(web) + "preview.aspx?OverrideMasterPageUrl=" + SPHttpUtility.UrlKeyValueEncode(masterUrl) + "&PagePreview=true";
	}

	internal static string GetPreviewWithStatusUrl(SPWeb web, string masterUrl, bool valid)
	{
		string text = SPUtility.GetWebLayoutsFolder(web) + "previewwithstatus.aspx?Url=" + SPHttpUtility.UrlKeyValueEncode(masterUrl);
		if (!valid)
		{
			return text + "&Invalid=True";
		}
		return text;
	}

	internal static string GetMasterPageGalleryRelativeUrl(string webRelativeUrl)
	{
		string text = SPUtility.ConcatUrls("", webRelativeUrl);
		string text2 = "/_catalogs/masterpage/";
		if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
		{
			return text.Substring(text2.Length);
		}
		return webRelativeUrl;
	}

	internal static void ShowPreviewWithStatus(string masterUrl)
	{
		SPContext current = SPContext.Current;
		SPWeb web = current.Web;
		SPUtility.Redirect(GetPreviewWithStatusUrl(web, masterUrl, valid: true), (SPRedirectFlags)0, HttpContext.Current);
	}

	internal static string FetchReqiredParamFromQueryString(HttpRequest request, string keyName, string callerClass)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		string text = request.QueryString[keyName];
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(894793u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0}: No {1} was specified for the invocation of the ComponentConfigureControls page.", callerClass, keyName);
			throw new SPException(Resources.GetFormattedString("HtmlDesignRequiredUrlParameterMissingError", keyName));
		}
		return text;
	}

	internal static bool IsSameValue(object currentValue, object newValue)
	{
		if (currentValue == null && newValue == null)
		{
			return true;
		}
		if (currentValue != null && newValue != null && currentValue.Equals(newValue))
		{
			return true;
		}
		string text = currentValue as string;
		string text2 = newValue as string;
		if (text != null && text2 != null && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static SPListItem RefetchItemIfStale(ref bool isStale, SPListItem item, SPFile file)
	{
		if (isStale)
		{
			item = file.Item;
			isStale = false;
		}
		return item;
	}

	internal static void ParseTypeName(string typeName, out string nameSpace, out string className, out string tagPrefix)
	{
		int num = typeName.LastIndexOf('.');
		nameSpace = typeName.Substring(0, num);
		checked
		{
			className = typeName.Substring(num + 1);
			num = nameSpace.LastIndexOf('.');
			if (num >= 0)
			{
				tagPrefix = nameSpace.Substring(num + 1);
			}
			else
			{
				tagPrefix = nameSpace;
			}
		}
	}

	internal static List<DropDownListWithDetails.ItemInfo> GetMasterPagesDataList(SPSite site, bool useAspNetMasterPageUrl)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		SPListItemCollection htmlMasterPages = GetHtmlMasterPages(site.RootWeb);
		if (((SPBaseCollection)htmlMasterPages).Count <= 0)
		{
			return new List<DropDownListWithDetails.ItemInfo>();
		}
		List<DropDownListWithDetails.ItemInfo> list = new List<DropDownListWithDetails.ItemInfo>(((SPBaseCollection)htmlMasterPages).Count);
		int num = 0;
		foreach (SPListItem item2 in (SPBaseCollection)htmlMasterPages)
		{
			SPListItem val = item2;
			DropDownListWithDetails.ItemInfo item = default(DropDownListWithDetails.ItemInfo);
			num = checked(num + 1);
			item.Name = PageLayout.GetMasterPageUIDisplayName(val);
			string descriptionHtml = string.Empty;
			if (val[FieldId.StatusAndPreview] is string text)
			{
				SPFieldUrlValue val2 = new SPFieldUrlValue(text);
				if (!IsConversionSucceeded(val))
				{
					descriptionHtml = GetMasterPageErrorDescription(val2.Url);
				}
			}
			item.DescriptionHtml = descriptionHtml;
			item.PreviewImageUrl = CommonUtilities.GetDefaultPageLayoutPreviewImageUrl(site);
			item.Value = CommonUtilities.ConcatUrls(site.RootWeb.ServerRelativeUrl, val.Url);
			if (useAspNetMasterPageUrl)
			{
				item.Value = item.Value.Replace(".html", ".master");
			}
			list.Add(item);
		}
		return list;
	}

	internal static SPListItemCollection GetHtmlMasterPages(SPWeb web)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		SPList catalog = web.GetCatalog((SPListTemplateType)116);
		Guid guid = new Guid(((StringDictionary)(object)web.Properties)["HtmlDesignViewNameHtmlMasterPages"]);
		SPView val = catalog.Views[guid];
		SPQuery val2 = new SPQuery(val);
		val2.RowLimit = 0u;
		return catalog.GetItems(val2);
	}

	internal static void RunOnlyIfFirstEvent(string key, Action action)
	{
		if (!HtmlDesignEventReceiver.ShouldProcessCurrentEventAndAcquireLock(key))
		{
			return;
		}
		try
		{
			action();
		}
		finally
		{
			HtmlDesignEventReceiver.ReleaseDesignHtmlEventLock(key);
		}
	}

	internal static bool CheckAndRemoveConversionAttribute(XElement element, string designConversionAttributeName, bool defaultReturn = false)
	{
		bool flag = defaultReturn;
		XAttribute xAttribute = element.Attribute(designConversionAttributeName);
		if (xAttribute != null)
		{
			flag = string.Compare(xAttribute.Value, "no", StringComparison.OrdinalIgnoreCase) == 0;
			if (flag)
			{
				ULS.SendTraceTag(2184080u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Skipping conversion for element: {0}, {1} tag is present", element.Name, designConversionAttributeName);
			}
			xAttribute.Remove();
		}
		return flag;
	}

	internal static string ValidateMasterPageFile(string masterPageUrl, SPListItem editableMasterPageItem)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		string empty = string.Empty;
		if (editableMasterPageItem == null)
		{
			return "ErrorCreateNewHtmlCannotFindMaster";
		}
		string text = editableMasterPageItem[FieldId.StatusAndPreview] as string;
		if (text == null && (masterPageUrl.EndsWith("seattle.html", StringComparison.OrdinalIgnoreCase) || masterPageUrl.EndsWith("oslo.html", StringComparison.OrdinalIgnoreCase)))
		{
			editableMasterPageItem[FieldId.Associated] = true.ToString();
			((SPItem)editableMasterPageItem).Update();
			text = editableMasterPageItem[FieldId.StatusAndPreview] as string;
		}
		SPFieldUrlValue val = null;
		if (text != null)
		{
			val = new SPFieldUrlValue(text);
		}
		if (val == null || (val.Url != null && val.Url.Contains("&Invalid=True")))
		{
			return "ErrorCreateNewHtmlMasterNotConverted";
		}
		return empty;
	}

	private static string GetMasterPageErrorDescription(string masterPageUrl)
	{
		return "<span style='color: red'>" + Resources.GetFormattedString("HtmlDesignCreateNewHtmlHtmlMasterPageContainsErrors", masterPageUrl) + "</span>";
	}
}
