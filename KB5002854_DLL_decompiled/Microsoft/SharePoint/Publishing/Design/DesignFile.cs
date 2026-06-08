using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebServices;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Design;

internal class DesignFile : AssociatedFile
{
	internal enum DesignFileType
	{
		Master = 1,
		PageLayout
	}

	private const string DerivedFromStarterMasterPropertyBagKey = "DerivedFromStarterMaster";

	private const string ContentPlaceHolderHashPropertyBagKey = "ContentPlaceHolderHash";

	private const string ContentPlaceHolderChangedPropertyBagKey = "ContentPlaceHolderChanged";

	private const string MasterHashPropertyBagKey = "MasterHash";

	private const string FormDigestContentPlaceHolderName = "PlaceHolderFormDigest";

	private const string PlaceHolderMainPlaceHolderName = "PlaceHolderMain";

	private const string ContentPlaceHolderMainName = "PlaceHolderMain";

	private const string ContentPlaceHolderAdditionalPageHeadName = "PlaceHolderAdditionalPageHead";

	private const string PageTitleInTitleAreaContentPlaceHolderName = "PlaceHolderPageTitleInTitleArea";

	private const string PageTitleContentPlaceHolderName = "PlaceHolderPageTitle";

	private const string PlaceHolderUtilityContentName = "PlaceHolderUtilityContent";

	private const string SharePointMasterExtension = ".master";

	private const string SharePointPageLayoutExtension = ".aspx";

	private DesignFileType designType;

	private static readonly string[] InvalidHiddenFields = new string[27]
	{
		"__EVENTTARGET", "__EVENTARGUMENT", "__VIEWSTATE", "__EVENTVALIDATION", "_wpcmWpid", "wpcmVal", "MSOWebPartPage_PostbackSource", "MSOTlPn_SelectedWpId", "MSOTlPn_View", "MSOTlPn_ShowSettings",
		"MSOGallery_SelectedLibrary", "MSOGallery_FilterString", "MSOTlPn_Button", "__REQUESTDIGEST", "MSOSPWebPartManager_DisplayModeName", "MSOSPWebPartManager_ExitingDesignMode", "MSOWebPartPage_Shared", "MSOLayout_LayoutChanges", "MSOLayout_InDesignMode", "_wpSelected",
		"_wzSelected", "MSOSPWebPartManager_OldDisplayModeName", "MSOSPWebPartManager_StartWebPartEditingName", "MSOSPWebPartManager_EndWebPartEditing", "_maintainWorkspaceScrollPosition", "__SCROLLPOSITIONX", "__SCROLLPOSITIONY"
	};

	private static readonly string[] AutoInjectContentPlaceHolders = new string[33]
	{
		"PlaceHolderPageTitle", "PlaceHolderAdditionalPageHead", "PlaceHolderBodyAreaClass", "PlaceHolderTitleAreaClass", "PlaceHolderTitleBreadcrumb", "PlaceHolderGlobalNavigationSiteMap", "PlaceHolderGlobalNavigation", "PlaceHolderSearchArea", "PlaceHolderLeftNavBar", "PlaceHolderHorizontalNav",
		"PlaceHolderTopNavBar", "PlaceHolderLeftNavBarDataSource", "PlaceHolderCalendarNavigator", "PlaceHolderLeftActions", "PlaceHolderLeftNavBarTop", "PlaceHolderMain", "PlaceHolderSiteName", "PlaceHolderPageTitleInTitleArea", "PlaceHolderPageDescription", "PlaceHolderUtilityContent",
		"PlaceHolderPageImage", "PlaceHolderTitleLeftBorder", "PlaceHolderMiniConsole", "PlaceHolderTitleRightMargin", "PlaceHolderTitleAreaSeparator", "PlaceHolderNavSpacer", "PlaceHolderLeftNavBarBorder", "PlaceHolderBodyLeftBorder", "PlaceHolderBodyRightMargin", "WSSDesignConsole",
		"SPNavigation", "PlaceHolderQuickLaunchTop", "PlaceHolderQuickLaunchBottom"
	};

	private static readonly string[] RequiredContentPlaceHolders = new string[1] { "PlaceHolderMain" };

	private Dictionary<string, XElement> designContentPlaceHolder = new Dictionary<string, XElement>();

	private string newPageLayoutPath;

	private string newPageLayoutName;

	private SPContentType newPageLayoutAssociatedContentType;

	private CatalogConnectionSettings catalogInfo;

	private bool isCategoryLayout;

	private List<string> autoChangedContentPlaceHolders = new List<string>();

	internal XComment propertyDemotionComment;

	private XNodeEqualityComparer equalityComparer = new XNodeEqualityComparer();

	private List<FileMessage> messages;

	internal DesignFileType DesignType => designType;

	internal string FromMasterPath
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			string text = base.EditableListItem[FieldId.FromMaster] as string;
			SPFieldUrlValue val = new SPFieldUrlValue(text);
			return val.Url;
		}
	}

	internal DesignFile MasterDesign
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return GetMasterDesignForPath(FromMasterPath);
		}
	}

	private string newNonEditablePageLayoutPath
	{
		get
		{
			if (string.IsNullOrEmpty(newPageLayoutPath))
			{
				return newPageLayoutPath;
			}
			string fileNameWithoutExtension = null;
			if (CommonUtilities.GetFileNameWithOutExtension(newPageLayoutPath, new string[2] { ".html", ".htm" }, out fileNameWithoutExtension))
			{
				return fileNameWithoutExtension + ".aspx";
			}
			return null;
		}
	}

	internal int? MasterHashCode
	{
		get
		{
			if (designType == DesignFileType.Master)
			{
				if (!base.NonEditableExist)
				{
					return null;
				}
				return (int?)base.NonEditableListItem.Properties["MasterHash"];
			}
			if (designType == DesignFileType.PageLayout)
			{
				if (base.EditableListItem == null)
				{
					return null;
				}
				return (int?)base.EditableListItem.Properties["MasterHash"];
			}
			return null;
		}
	}

	internal DesignFile(SPWeb web, SPListItem editableItem, DesignFileType type)
		: base(web, editableItem)
	{
		designType = type;
	}

	internal override void OnItemFileMoving(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemFileMoving, delegate
		{
			UpdateSnippetGalleryCommentAndSave();
		});
	}

	internal bool DeletePageLayoutWebParts()
	{
		if (base.NonEditableListItem == null || base.NonEditableListItem.File == null || designType != DesignFileType.PageLayout)
		{
			return false;
		}
		SPLimitedWebPartManager limitedWebPartManager = base.NonEditableListItem.File.GetLimitedWebPartManager(PersonalizationScope.Shared);
		checked
		{
			for (int num = ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count - 1; num >= 0; num--)
			{
				limitedWebPartManager.DeleteWebPart(limitedWebPartManager.WebParts[num]);
			}
			return true;
		}
	}

	internal override void ConvertEditableFileToNonEditableFile()
	{
		UpdateFromMaster();
		UpdateHtmlDesign();
		if (shouldConvert)
		{
			ConvertDocumentXmlDesignComment();
			if (!base.ParseError)
			{
				DeletePageLayoutWebParts();
				ConvertPageLayoutWebPartResourceStrings();
			}
			GenerateStreamAndSaveToNonEditableFile();
		}
	}

	private bool ConvertElementUrlReferences(XElement element)
	{
		if (element == null)
		{
			return false;
		}
		IEnumerable<XAttribute> attributes = from item in element.Attributes()
			where item.Name.LocalName.Equals("href", StringComparison.OrdinalIgnoreCase) || item.Name.LocalName.Equals("src", StringComparison.OrdinalIgnoreCase)
			select item;
		return ConvertPathReferencesOnAttributes(attributes, shouldProcessRelativeRef: false, shouldProcessAbsoluteRef: true);
	}

	private bool ConvertUrlReferencesInPreview(XNode currentNode, ref bool inPreview)
	{
		bool flag = false;
		if (currentNode == null)
		{
			return false;
		}
		XElement xElement = currentNode as XElement;
		XComment xComment = currentNode as XComment;
		if (inPreview)
		{
			flag = ConvertElementUrlReferences(xElement);
		}
		if (xComment != null)
		{
			if (xComment.Value.StartsWith("PS:", StringComparison.Ordinal))
			{
				inPreview = true;
			}
			else if (xComment.Value.StartsWith("PE:", StringComparison.Ordinal))
			{
				inPreview = false;
			}
		}
		else if (xElement != null)
		{
			foreach (XNode item in xElement.Nodes())
			{
				flag |= ConvertUrlReferencesInPreview(item, ref inPreview);
			}
		}
		return flag;
	}

	internal bool ConvertPageLayoutWebPartResourceStrings()
	{
		if (base.DocumentXml == null || designType != DesignFileType.PageLayout)
		{
			return false;
		}
		IEnumerable<XElement> enumerable = from item in base.DocumentXml.Root.Descendants()
			where item.Name.LocalName.Equals("ZoneTemplate", StringComparison.OrdinalIgnoreCase)
			select item;
		foreach (XElement item in enumerable)
		{
			DesignUtilities.RemoveAngleBracketsForResourceString(item);
		}
		return true;
	}

	private void UpdateHtmlDesign()
	{
		bool flag = false;
		if (base.DocumentXml != null && designType == DesignFileType.Master)
		{
			flag |= InjectHeadSnippet();
			flag |= InjectMainContentPlaceHolder();
			flag |= InjectRibbon();
			flag |= InjectDocType();
			flag |= InjectInternetExplorerCompatibleMode();
			flag |= CommentTitleTagIfExists();
			flag |= DeleteAspNetHiddenFieldsIfExists();
			bool inPreview = false;
			flag |= ConvertUrlReferencesInPreview(base.DocumentXml.Root, ref inPreview);
		}
		if (flag | UpdateSnippetGalleryComment(GetNonEditablePath()))
		{
			SaveDocumentXmlToEditableFile();
		}
	}

	private void InjectSnippet(XElement nodeToAddSnippet, string snippetName, bool addSnippetAsFirstChild = true)
	{
		Component component = new Component();
		component.SiteCollectionForPreview = base.Web.Site;
		component.PreviewPageContext = EditablePathFromEditableListItem;
		ComponentMarkup.PopulateComponentSpecificValues(snippetName, null, null, component);
		if (component.SnippetTree == null)
		{
			component.ConvertMarkupTreeToSnippetTree();
		}
		if (addSnippetAsFirstChild)
		{
			DesignUtilities.AddChildrenToStartOfNode(nodeToAddSnippet, component.SnippetTree);
		}
		else
		{
			DesignUtilities.AddChildrenToNode(nodeToAddSnippet, component.SnippetTree);
		}
	}

	private void InjectSnippet(XElement parent, string elementNameToAddSnippet, XNamespace elementNameSpaceToAddSnippet, string snippetName, bool addSnippetAsFirstChild = true)
	{
		GetChildElementOrCreateUsingLookup(parent, elementNameToAddSnippet, elementNameSpaceToAddSnippet, out var element);
		InjectSnippet(element, snippetName, addSnippetAsFirstChild);
	}

	private bool InjectHeadSnippet()
	{
		XComment knownSnippet = GetKnownSnippet(KnownSnippetType.PageHead);
		if (knownSnippet == null)
		{
			InjectSnippet(base.DocumentXml.Root, "head", null, "PageHeadContents");
			return true;
		}
		return false;
	}

	private bool InjectMainContentPlaceHolder()
	{
		IEnumerable<XNode> source = from item in base.DocumentXml.DescendantNodes().AsParallel().OfType<XComment>()
			where item.Value.IndexOf("PlaceHolderMain", StringComparison.OrdinalIgnoreCase) != -1 && item.Value.IndexOf("asp:ContentPlaceHolder", StringComparison.OrdinalIgnoreCase) != -1
			select item;
		if (source.Count() == 0)
		{
			InjectSnippet(base.DocumentXml.Root, "body", null, "ContentPlaceHolderMain", addSnippetAsFirstChild: false);
			return true;
		}
		return false;
	}

	private XComment GetKnownSnippet(KnownSnippetType type)
	{
		IEnumerable<XComment> enumerable = from item in base.DocumentXml.DescendantNodes().AsParallel().OfType<XComment>()
			where item.Value.StartsWith("SID:", StringComparison.OrdinalIgnoreCase)
			select item;
		if (enumerable == null)
		{
			return null;
		}
		foreach (XComment item in enumerable)
		{
			if (DesignUtilities.IsKnownSnippetComment(item, out var knownSnippetMatch) && Enum.TryParse<KnownSnippetType>(knownSnippetMatch.Groups["id"].Value, out var result) && result == type)
			{
				return item;
			}
		}
		return null;
	}

	private bool InjectRibbon()
	{
		XComment knownSnippet = GetKnownSnippet(KnownSnippetType.Ribbon);
		XComment knownSnippet2 = GetKnownSnippet(KnownSnippetType.SmallRibbon);
		if (knownSnippet == null && knownSnippet2 == null)
		{
			XElement xElement = new XElement("div", new XAttribute("id", "s4-bodyContainer"));
			XElement content = new XElement("div", new XAttribute("id", "s4-workspace"), xElement);
			GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "body", null, out var element);
			DesignUtilities.MoveAllChildToNewElement(element, xElement);
			InjectSnippet(base.DocumentXml.Root, "body", null, "Ribbon");
			element.Add(content);
			return true;
		}
		return false;
	}

	private bool InjectDocType()
	{
		if (base.DocumentXml.DocumentType == null)
		{
			XDocumentType content = new XDocumentType("html", null, null, null);
			base.DocumentXml.AddFirst(content);
			return true;
		}
		return false;
	}

	private bool InjectInternetExplorerCompatibleMode()
	{
		IEnumerable<XElement> source = from item in base.DocumentXml.DescendantNodes().AsParallel().OfType<XElement>()
			where item.Name.LocalName.Equals("meta", StringComparison.OrdinalIgnoreCase) && item.Attribute("http-equiv") != null && item.Attribute("http-equiv").Value.Equals("X-UA-Compatible", StringComparison.OrdinalIgnoreCase)
			select item;
		GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "head", null, out var element);
		if (source.Count() == 0)
		{
			XElement content = new XElement("meta", new XAttribute("http-equiv", "X-UA-Compatible"), new XAttribute("content", "IE=10"));
			element.AddFirst(content);
			element.AddFirst(new XText("\n        "));
			return true;
		}
		XElement xElement = source.First();
		IEnumerable<XElement> source2 = xElement.ElementsBeforeSelf();
		if (source2.Count() > 0)
		{
			xElement.Remove();
			element.AddFirst(xElement);
			element.AddFirst(new XText("\n        "));
			return true;
		}
		return false;
	}

	private bool CommentTitleTagIfExists()
	{
		IEnumerable<XElement> enumerable = from item in base.DocumentXml.DescendantNodes().AsParallel().OfType<XElement>()
				.ToList()
			where item.Name.LocalName.Equals("title", StringComparison.OrdinalIgnoreCase)
			select item;
		if (enumerable.Count() > 0)
		{
			GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "head", null, out var _);
			foreach (XElement item in enumerable)
			{
				IEnumerable<XComment> source = from item in item.DescendantNodes().OfType<XComment>()
					where item.Value.StartsWith("PE:", StringComparison.Ordinal)
					select item;
				if (source.Count() == 0)
				{
					XComment content = new XComment("DC:" + item.Value.ToString());
					item.AddBeforeSelf(content);
					item.Remove();
				}
			}
			return true;
		}
		return false;
	}

	private bool DeleteAspNetHiddenFieldsIfExists()
	{
		bool result = false;
		string[] invalidHiddenFields = InvalidHiddenFields;
		foreach (string invalidHiddenField in invalidHiddenFields)
		{
			List<XElement> source = base.DocumentXml.DescendantNodes().AsParallel().OfType<XElement>()
				.ToList();
			Func<XElement, bool> predicate = (XElement item) => item.Name.LocalName.Equals("input", StringComparison.OrdinalIgnoreCase) && item.Attribute("name") != null && item.Attribute("name").Value.Equals(invalidHiddenField, StringComparison.OrdinalIgnoreCase);
			IEnumerable<XElement> enumerable = source.Where(predicate);
			if (enumerable.Count() <= 0)
			{
				continue;
			}
			foreach (XElement item in enumerable)
			{
				item.Remove();
			}
			result = true;
		}
		return result;
	}

	internal string GetGalleryPath(string filePath)
	{
		return SPUtility.GetWebLayoutsFolder(base.Web) + "ComponentHome.aspx?Url=" + SPHttpUtility.UrlKeyValueEncode(filePath);
	}

	internal void UpdateFromMaster()
	{
		if (designType == DesignFileType.Master)
		{
			SPFieldUrlValue fromMasterValue = GetFromMasterValue();
			base.EditableListItem[FieldId.FromMaster] = fromMasterValue;
			base.EditableListItem.SystemUpdate();
		}
	}

	private SPFieldUrlValue GetFromMasterValue()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		string fromMasterPath = FromMasterPath;
		if (string.IsNullOrEmpty(fromMasterPath) || fromMasterPath != EditablePathFromEditableListItem)
		{
			SPFieldUrlValue val = new SPFieldUrlValue();
			val.Url = EditablePathFromEditableListItem;
			return val;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemAdding(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemAdding, delegate(SPItemEventProperties properties)
		{
			if (designType == DesignFileType.Master)
			{
				properties.AfterProperties["HtmlDesignFromMaster"] = GetFromMasterValue();
			}
		});
	}

	internal override string GetExpectedSnippedGalleryComment(string newUrl)
	{
		string galleryPath = GetGalleryPath(newUrl);
		if (designType == DesignFileType.Master)
		{
			return "SPG:\n\n" + Resources.GetFormattedString("SnippetGalleryCommentMasterPage", galleryPath) + "\n\n";
		}
		return "SPG:\n\n" + Resources.GetFormattedString("SnippetGalleryCommentPageLayout", galleryPath) + "\n\n";
	}

	private bool ConvertCssToCssRegistration()
	{
		bool result = false;
		if (base.DocumentXml == null)
		{
			return result;
		}
		IEnumerable<XElement> enumerable = from item in base.DocumentXml.Descendants().AsParallel()
			where item.Name.LocalName.Equals("link", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(DesignUtilities.GetElementAttributeIgnoreCase(item, "href")) && string.Compare(DesignUtilities.GetElementAttributeIgnoreCase(item, "type"), "text/css", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(DesignUtilities.GetElementAttributeIgnoreCase(item, "rel"), "stylesheet", StringComparison.OrdinalIgnoreCase) == 0
			select item;
		List<XElement> list = new List<XElement>();
		foreach (XElement item in enumerable)
		{
			if (DesignUtilities.CheckAndRemoveConversionAttribute(item, "ms-design-css-conversion"))
			{
				continue;
			}
			XNamespace namespaceOfPrefix = base.DocumentXml.Root.GetNamespaceOfPrefix("SharePoint");
			XElement xElement = new XElement(namespaceOfPrefix + "CssRegistration");
			string text = DesignUtilities.GetElementAttributeIgnoreCase(item, "href");
			if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase) && !DesignUtilities.CheckAndRemoveConversionAttribute(item, "ms-design-conversion"))
			{
				string text2 = ConvertReferenceRelativeToAbsolute(text, useSiteCollectionToken: true);
				if (text2 != null)
				{
					text = text2;
				}
			}
			xElement.SetAttributeValue("name", text);
			xElement.SetAttributeValue("runat", "server");
			xElement.SetAttributeValue("after", "SharepointCssFile");
			item.AddBeforeSelf(xElement);
			list.Add(item);
			result = true;
		}
		foreach (XElement item2 in list)
		{
			item2.Remove();
		}
		return result;
	}

	private void ConvertDocumentXmlDesignComment()
	{
		if (base.DocumentXml != null)
		{
			try
			{
				RemoveSnippetGalleryComment();
				ComponentMarkup.AddPageDirectives(base.DocumentXml.Root, ComponentMarkup.PageDirectives.WebControlsNameSpace);
				HandleComments(convertToPageLayout: false);
				ConvertCssToCssRegistration();
				ConvertUrlReferences(shouldProcessRelativeRef: true, shouldProcessAbsoluteRef: false);
				ValidateDesign();
				AddRequiredSharePointDirective();
			}
			catch (XmlException ex)
			{
				base.ParseError = true;
				AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignNotXmlCompliant", ex.Message.ToString()));
			}
			catch (DesignException ex2)
			{
				base.ParseError = true;
				AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignInvalidCommentTag", ex2.Message.ToString()));
			}
		}
	}

	internal void HandleComments(bool convertToPageLayout)
	{
		IEnumerable<XNode> source = from item in base.DocumentXml.DescendantNodes()
			where item.NodeType == XmlNodeType.Comment
			select item;
		foreach (XComment item in source.ToList())
		{
			if (item.Parent == null || DesignUtilities.HandleIfMarkupComment(item, thowOnCloseTags: true, convertToPageLayout, out var nextNode))
			{
				continue;
			}
			if (convertToPageLayout)
			{
				if (DesignUtilities.IsPropertyDemotion(item))
				{
					propertyDemotionComment = item;
				}
				if ((DesignUtilities.IsStartPreviewComment(item) || DesignUtilities.IsEndPreviewComment(item) || DesignUtilities.IsTextComment(item) || DesignUtilities.IsStartSnippetComment(item) || DesignUtilities.IsEndSnippetComment(item) || DesignUtilities.IsMarkupComment(item, out var _)) && DesignUtilities.IsNotChildOfContentPlaceHolderNode(item))
				{
					item.Remove();
				}
			}
			else if (!DesignUtilities.HandleIfPreviewComment(item, out nextNode) && !DesignUtilities.HandleIfStartSnippet(item) && !DesignUtilities.HandleIfCloseSnippet(item) && !DesignUtilities.HandleIfPropertyDemotion(item) && !DesignUtilities.HandleIfTextComment(item))
			{
				DesignUtilities.HandleIfKnownSnippet(item);
			}
		}
	}

	private void AddRequiredSharePointDirective()
	{
		if (base.DocumentXml == null)
		{
			return;
		}
		ComponentMarkup.AddPageDirectives(base.DocumentXml.Root, ComponentMarkup.PageDirectives.WebControlsNameSpace);
		XNamespace namespaceOfPrefix = base.DocumentXml.Root.GetNamespaceOfPrefix("SharePoint");
		XNamespace namespaceOfPrefix2 = base.DocumentXml.Root.GetNamespaceOfPrefix("asp");
		if (designType == DesignFileType.Master)
		{
			base.DocumentXml.Root.Name = namespaceOfPrefix.GetName("SPHtmlTag");
			DesignUtilities.SetAttributeIfNotSet(base.DocumentXml.Root, "runat", "server");
			DesignUtilities.SetAttributeIfNotSet(base.DocumentXml.Root, "id", "SPHtmlTag");
			DesignUtilities.SetAttributeIfNotSet(base.DocumentXml.Root, "dir", "<%$Resources:wss,multipages_direction_dir_value%>");
			GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "head", null, out var element);
			DesignUtilities.SetAttributeIfNotSet(element, "runat", "server");
			GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "body", null, out var element2);
			DesignUtilities.SetAttributeIfNotSet(element2, "onhashchange", "if (typeof(_spBodyOnHashChange) != 'undefined') _spBodyOnHashChange();");
			if (GetChildElementOrCreateUsingLookup(element2, "SharePointForm", namespaceOfPrefix, out var element3))
			{
				DesignUtilities.MoveAllChildToNewElement(element2, element3);
			}
			DesignUtilities.SetAttributeIfNotSet(element3, "onsubmit", "if (typeof(_spFormOnSubmitWrapper) != 'undefined') {return _spFormOnSubmitWrapper();} else {return true;}");
			DesignUtilities.SetAttributeIfNotSet(element3, "runat", "server");
			GetChildElementOrCreateUsingLookup(element2, "ImageLink", namespaceOfPrefix, out var element4);
			DesignUtilities.SetAttributeIfNotSet(element4, "runat", "server");
			if (GetChildElementOrCreateUsingLookup(element2, "SPClientIDGenerator", namespaceOfPrefix, out var element5))
			{
				DesignUtilities.SetAttributeIfNotSet(element5, "runat", "server");
			}
			DesignUtilities.SetAttributeIfNotSet(element5, "ServerControlID", "DeltaPlaceHolderMain;DeltaPlaceHolderPageTitleInTitleArea;DeltaPlaceHolderUtilityContent");
			if (!designContentPlaceHolder.Keys.Contains("PlaceHolderFormDigest"))
			{
				XElement xElement = new XElement(namespaceOfPrefix + "AjaxDelta");
				xElement.SetAttributeValue("id", "DeltaFormDigest");
				xElement.SetAttributeValue("BlockElement", "true");
				xElement.SetAttributeValue("runat", "server");
				element3.Add(xElement);
				XElement xElement2 = new XElement(namespaceOfPrefix2 + "ContentPlaceHolder");
				xElement2.SetAttributeValue("id", "PlaceHolderFormDigest");
				xElement2.SetAttributeValue("runat", "server");
				xElement.Add(xElement2);
				if (GetChildElementOrCreateUsingLookup(xElement2, "formdigest", namespaceOfPrefix, out var element6))
				{
					element6.SetAttributeValue("runat", "server");
				}
			}
			if (GetChildElementOrCreateUsingLookup(element3, "ScriptManager", namespaceOfPrefix2, out var element7))
			{
				element7.SetAttributeValue("id", "ScriptManager");
				element7.SetAttributeValue("runat", "server");
				element7.SetAttributeValue("EnablePageMethods", "false");
				element7.SetAttributeValue("EnablePartialRendering", "true");
				element7.SetAttributeValue("EnableScriptGlobalization", "false");
				element7.SetAttributeValue("EnableScriptLocalization", "true");
			}
			if (!designContentPlaceHolder.Keys.Contains("PlaceHolderUtilityContent"))
			{
				XElement xElement3 = new XElement(namespaceOfPrefix + "AjaxDelta");
				xElement3.SetAttributeValue("id", "DeltaPlaceHolderUtilityContent");
				xElement3.SetAttributeValue("runat", "server");
				element2.Add(xElement3);
				XElement xElement4 = new XElement(namespaceOfPrefix2 + "ContentPlaceHolder");
				xElement4.SetAttributeValue("id", "PlaceHolderUtilityContent");
				xElement4.SetAttributeValue("runat", "server");
				xElement3.Add(xElement4);
				designContentPlaceHolder.Add("PlaceHolderUtilityContent", xElement4);
			}
			string[] autoInjectContentPlaceHolders = AutoInjectContentPlaceHolders;
			foreach (string value in autoInjectContentPlaceHolders)
			{
				if (!designContentPlaceHolder.Keys.Contains(value))
				{
					XElement xElement5 = new XElement(namespaceOfPrefix2 + "ContentPlaceHolder");
					xElement5.SetAttributeValue("id", value);
					xElement5.SetAttributeValue("Visible", "False");
					xElement5.SetAttributeValue("runat", "server");
					element2.Add(xElement5);
				}
			}
		}
		else
		{
			GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "body", null, out var _);
			if (!designContentPlaceHolder.Keys.Contains("PlaceHolderPageTitleInTitleArea"))
			{
				XElement xElement6 = new XElement(namespaceOfPrefix2 + "ContentPlaceHolder");
				xElement6.SetAttributeValue("id", "PlaceHolderPageTitleInTitleArea");
				xElement6.SetAttributeValue("runat", "server");
				XElement xElement7 = new XElement(namespaceOfPrefix + "FieldValue");
				xElement7.SetAttributeValue("runat", "server");
				xElement7.SetAttributeValue("FieldName", "Title");
				xElement6.Add(xElement7);
			}
		}
	}

	private void ValidateDesign()
	{
		RetrieveContentPlaceHolder(includeHidden: true);
		if (designType != DesignFileType.Master)
		{
			return;
		}
		List<string> list = new List<string>();
		string[] requiredContentPlaceHolders = RequiredContentPlaceHolders;
		foreach (string text in requiredContentPlaceHolders)
		{
			if (!designContentPlaceHolder.ContainsKey(text))
			{
				list.Add(text);
			}
		}
		if (list.Count != 0)
		{
			AddConversionMessage(new MissingContentPlaceHolder(FileMessageType.Warning, "HtmlDesignMissingContentPlaceHolder", list));
		}
		IEnumerable<XElement> source = from item in base.DocumentXml.Descendants().AsParallel()
			where item.Name.LocalName.Equals("PublishingRibbon", StringComparison.OrdinalIgnoreCase)
			select item;
		if (source.Count() == 0)
		{
			IEnumerable<XElement> source2 = from item in base.DocumentXml.Descendants().AsParallel()
				where item.Name.LocalName.Equals("SPRibbon", StringComparison.OrdinalIgnoreCase)
				select item;
			if (source2.Count() == 0)
			{
				AddConversionMessage(new FileMessage(FileMessageType.Error, "HtmlDesignMissingRibbon"));
			}
		}
		IEnumerable<XElement> source3 = from item in base.DocumentXml.Descendants().AsParallel()
			where item.Name.LocalName.Equals("form", StringComparison.OrdinalIgnoreCase)
			select item;
		if (source3.Count() > 0)
		{
			AddConversionMessage(new FileMessage(FileMessageType.Error, "HtmlDesignHasFormTags"));
		}
	}

	internal void RetrieveContentPlaceHolder(bool includeHidden)
	{
		IEnumerable<XElement> contentPlaceHoldersDescendants = DesignUtilities.GetContentPlaceHoldersDescendants(base.DocumentXml.Root, includeHidden);
		foreach (XElement item in contentPlaceHoldersDescendants)
		{
			foreach (XAttribute item2 in item.Attributes())
			{
				if (item2.Name != null && item2.Name.LocalName != null && item2.Name.LocalName.Equals("id", StringComparison.OrdinalIgnoreCase))
				{
					designContentPlaceHolder[item2.Value] = item;
				}
			}
		}
	}

	private void GenerateStreamAndSaveToNonEditableFile()
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.NamespaceHandling = NamespaceHandling.OmitDuplicates;
		xmlWriterSettings.OmitXmlDeclaration = true;
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream);
		using MarkupXmlWriter output = new MarkupXmlWriter(streamWriter, shouldIndent: false, shouldEmitNamespaces: false);
		using XmlWriter xmlWriter = XmlWriter.Create(output, xmlWriterSettings);
		streamWriter.WriteLine("<%-- " + GetExpectedSnippedGalleryComment(GetNonEditablePath()) + " --%>");
		DesignUtilities.GenerateTypeTag(streamWriter, designType, base.ParseError);
		if (!base.ParseError && base.DocumentXml != null)
		{
			DesignUtilities.GenerateRegisterTagOnNode(base.DocumentXml.Root, streamWriter);
			if (designType == DesignFileType.Master)
			{
				if (base.DocumentXml.DocumentType != null)
				{
					string text = base.DocumentXml.DocumentType.ToString(SaveOptions.OmitDuplicateNamespaces);
					text = text.Replace("[]>", ">");
					xmlWriter.WriteRaw(text);
					xmlWriter.WriteRaw("\n");
				}
				base.DocumentXml.Root.WriteTo(xmlWriter);
			}
			else if (!SaveContentPlaceHolders(xmlWriter))
			{
				xmlWriter.WriteRaw("<asp:Content runat=\"server\" ContentPlaceHolderID=\"PlaceHolderLeftNavBarBorder\"/>");
			}
		}
		xmlWriter.Flush();
		SaveBinaryToNonEditableFile(memoryStream);
	}

	internal override void SyncListItemProperties()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = (SPContentTypeId)base.NonEditableListItem[SPBuiltInFieldId.ContentTypeId];
		SPContentTypeId val2 = ((designType != DesignFileType.Master) ? ContentTypeId.PageLayout : ContentTypeId.MasterPage);
		if (val == SPContentTypeId.Empty || !((SPContentTypeId)(ref val)).IsChildOf(val2) || ((SPContentTypeId)(ref val)).IsChildOf(ContentTypeId.HtmlMasterPage) || ((SPContentTypeId)(ref val)).IsChildOf(ContentTypeId.HtmlPageLayout))
		{
			UpdateListItemField(SPBuiltInFieldId.ContentTypeId, val2);
		}
		if (designType == DesignFileType.Master)
		{
			UpdateHashCodes();
		}
		base.SyncListItemProperties();
	}

	private DesignFile GetMasterDesignForPath(string masterPath)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(masterPath))
		{
			return null;
		}
		SPListItem editableListItem = AssociatedFile.GetEditableListItem(base.Web, masterPath);
		if (editableListItem == null && base.Web.ServerRelativeUrl.Equals("/", StringComparison.Ordinal))
		{
			int num = masterPath.IndexOf(CommonUtilities.ConcatUrls("/", "_catalogs/masterpage"), StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				masterPath = masterPath.Substring(num);
				editableListItem = AssociatedFile.GetEditableListItem(base.Web, masterPath);
			}
		}
		if (editableListItem == null)
		{
			return null;
		}
		string name = editableListItem.Name;
		SPContentTypeId contentTypeId = editableListItem.ContentTypeId;
		if (!DesignUtilities.IsHtmlMasterDesign(name, contentTypeId))
		{
			throw new InvalidOperationException("This operation is only valid on an html master design");
		}
		return new DesignFile(base.Web, editableListItem, DesignFileType.Master);
	}

	internal void RefreshMaster()
	{
		RefreshMaster(null);
	}

	internal void ChangeMaster(string newMasterPath)
	{
		RefreshMaster(newMasterPath);
	}

	internal void CreatePageLayout(string newPageLayoutEditablePath, string newName, SPContentTypeId associatedContentTypeId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		CreatePageLayout(newPageLayoutEditablePath, newName, associatedContentTypeId, null);
	}

	internal void CreatePageLayout(string newPageLayoutEditablePath, string newName, SPContentTypeId associatedContentTypeId, CatalogConnectionSettings associatedCatalog, bool isCategory = false)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		string text = DesignUtilities.ValidateMasterPageFile(base.EditableListItem.Url, base.EditableListItem);
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1955605u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The masterpage you picked to create page layout does not exist or is not converted successfully");
			throw new InvalidOperationException(Resources.GetString(text));
		}
		base.PreserveWhitespace = false;
		CommonUtility.ConfirmNotNull(associatedContentTypeId, "associatedContentTypeId");
		SPContentType val = base.Web.ContentTypes[associatedContentTypeId];
		CommonUtility.ConfirmNotNull(val, "associatedContentType");
		if (associatedCatalog != null)
		{
			catalogInfo = associatedCatalog;
			isCategoryLayout = isCategory;
		}
		newPageLayoutPath = newPageLayoutEditablePath;
		newPageLayoutAssociatedContentType = val;
		newPageLayoutName = newName;
		CreateBlankPageLayout(val);
		ConvertToPageLayout(val);
		ProcessDocumentXmlStream(shouldIndent: true, shouldEmitNamespaces: true, SaveBinaryToNewPageLayout);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void SaveBinaryToNewPageLayout(MemoryStream documentXmlFileStream)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		string key = newPageLayoutPath.Substring(1);
		SPFile newPageLayoutFile = null;
		DesignUtilities.RunOnlyIfFirstEvent(key, delegate
		{
			newPageLayoutFile = base.Web.Files.Add(newPageLayoutPath, (Stream)documentXmlFileStream);
		});
		if (newPageLayoutFile != null)
		{
			SPListItem item = newPageLayoutFile.Item;
			item[SPBuiltInFieldId.ContentTypeId] = ContentTypeId.HtmlPageLayout;
			ContentTypeIdFieldValue contentTypeIdFieldValue = new ContentTypeIdFieldValue(newPageLayoutAssociatedContentType);
			item[FieldId.AssociatedContentType] = contentTypeIdFieldValue;
			item[FieldId.FromMaster] = EditablePathFromEditableListItem;
			item[FieldId.Title] = newPageLayoutName;
			item[FieldId.StatusAndPreview] = GetStatusColumnValue(newPageLayoutPath);
			item[FieldId.Associated] = true.ToString();
			SyncHashCodesKeyToListItem(base.NonEditableListItem, item);
			AddChangedContentPlaceHolderHashCode(item, autoChangedContentPlaceHolders);
			item.SystemUpdate();
		}
	}

	internal void InjectCatalogSnippets()
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(catalogInfo, "catalogInfo");
		XElement xElement = (designContentPlaceHolder.ContainsKey("PlaceHolderMain") ? designContentPlaceHolder["PlaceHolderMain"] : null);
		if (xElement != null)
		{
			if (isCategoryLayout)
			{
				string categoryWebPartSnippet = CatalogDefaultSnippets.GetCategoryWebPartSnippet(catalogInfo);
				XDocument nodeToAdd = XDocument.Parse(categoryWebPartSnippet, LoadOptions.PreserveWhitespace);
				AddNodeToPlaceHolder(xElement, nodeToAdd);
			}
			else
			{
				List<ManagedPropertyInfo> list = (List<ManagedPropertyInfo>)CatalogDefaultSnippets.GetCatalogManagedProperties(base.Web.Site, catalogInfo);
				if (list == null || list.Count <= 0)
				{
					return;
				}
				bool isShared = false;
				foreach (ManagedPropertyInfo item in list)
				{
					string propertySnippet = CatalogDefaultSnippets.GetPropertySnippet(item, catalogInfo, isShared);
					XDocument nodeToAdd2 = XDocument.Parse(propertySnippet, LoadOptions.PreserveWhitespace);
					AddNodeToPlaceHolder(xElement, nodeToAdd2);
					isShared = true;
				}
			}
		}
		XDocument xDocument = null;
		XDocument xDocument2 = null;
		if (isCategoryLayout)
		{
			xDocument = XDocument.Parse(CatalogDefaultSnippets.CategoryTitleSnippet, LoadOptions.PreserveWhitespace);
			xDocument2 = XDocument.Parse(CatalogDefaultSnippets.CategorySiteMapSnippet, LoadOptions.PreserveWhitespace);
		}
		else
		{
			ManagedPropertyInfo val = new ManagedPropertyInfo();
			((BaseInfo)val).Name = "Title";
			xDocument = XDocument.Parse(CatalogDefaultSnippets.GetPropertySnippet(val, catalogInfo, isShared: true));
			xDocument2 = xDocument;
		}
		if (xDocument == null)
		{
			return;
		}
		XElement xElement2 = (designContentPlaceHolder.ContainsKey("PlaceHolderPageTitle") ? designContentPlaceHolder["PlaceHolderPageTitle"] : null);
		XElement xElement3 = (designContentPlaceHolder.ContainsKey("PlaceHolderPageTitleInTitleArea") ? designContentPlaceHolder["PlaceHolderPageTitleInTitleArea"] : null);
		if (xElement2 != null)
		{
			foreach (XNode item2 in xElement2.Nodes().ToList())
			{
				item2.Remove();
			}
			XElement xElement4 = xDocument.Root;
			XElement xElement5 = xElement4.Element("div");
			if (xElement5 != null)
			{
				xElement4 = xElement5;
			}
			DesignUtilities.AddChildrenToNode(xElement2, xElement4);
			autoChangedContentPlaceHolders.Add("PlaceHolderPageTitle");
		}
		if (xElement3 == null)
		{
			return;
		}
		foreach (XNode item3 in xElement3.Nodes().ToList())
		{
			item3.Remove();
		}
		AddNodeToPlaceHolder(xElement3, xDocument2);
		autoChangedContentPlaceHolders.Add("PlaceHolderPageTitleInTitleArea");
	}

	internal void ConvertToPageLayout(SPContentType associatedContentType)
	{
		HandleComments(convertToPageLayout: true);
		RetrieveContentPlaceHolder(includeHidden: false);
		DeleteContentPlaceHolderMainContent();
		InjectTitleInTitleAndTitleAreaPlaceHolders(associatedContentType);
		InjectEditModePanelCSS();
		ReplaceDefaultContentPlaceHolderTextWithPageLayoutText();
		InjectPageFieldsForContentType(associatedContentType, isCategoryLayout);
		if (catalogInfo != null)
		{
			InjectCatalogSnippets();
		}
		DesignUtilities.RemoveChromeElements(base.DocumentXml.Root);
		ConvertContentPlaceHoldersIntoSharePointMarkupLines();
	}

	private static void AddNodeToPlaceHolder(XElement placeHolder, XDocument nodeToAdd)
	{
		if (placeHolder != null && nodeToAdd != null)
		{
			XNode firstNode = placeHolder.FirstNode;
			if (firstNode != null && firstNode.NodeType == XmlNodeType.Comment)
			{
				DesignUtilities.AddChildrenBeforeNode(firstNode, nodeToAdd.Root);
			}
			else
			{
				DesignUtilities.AddChildrenToNode(placeHolder, nodeToAdd.Root);
			}
		}
	}

	private void DeleteContentPlaceHolderMainContent()
	{
		XElement xElement = designContentPlaceHolder["PlaceHolderMain"];
		foreach (XNode item in xElement.Nodes().ToList())
		{
			item.Remove();
		}
	}

	private void ReplaceDefaultContentPlaceHolderTextWithPageLayoutText()
	{
		OperateOnAllContentPlaceHolders(ReplaceContentPlaceHolderText);
	}

	private static void ReplaceContentPlaceHolderText(XElement element)
	{
		IEnumerable<XText> enumerable = from item in element.DescendantNodes().OfType<XText>()
			where item.Value.Contains("HtmlDesignMasterContainerContent")
			select item;
		foreach (XText item in enumerable)
		{
			item.Value = item.Value.Replace("HtmlDesignMasterContainerContent", "HtmlDesignPageLayoutContainerContent");
		}
	}

	internal void CreateBlankPageLayout(SPContentType contentType)
	{
		byte[] array = new byte[0];
		SPFile val = base.Web.Files.Add(newNonEditablePageLayoutPath, array);
		ContentTypeIdFieldValue contentTypeIdFieldValue = new ContentTypeIdFieldValue(contentType);
		val.Item[FieldId.AssociatedContentType] = contentTypeIdFieldValue;
		val.Item.SystemUpdate();
	}

	internal void InjectTitleInTitleAndTitleAreaPlaceHolders(SPContentType contentType)
	{
		XElement xElement = null;
		if (designContentPlaceHolder.ContainsKey("PlaceHolderPageTitleInTitleArea"))
		{
			xElement = designContentPlaceHolder["PlaceHolderPageTitleInTitleArea"];
		}
		else
		{
			XElement xElement2 = designContentPlaceHolder["PlaceHolderMain"];
			xElement = new XElement(xElement2);
			xElement.SetAttributeValue("ID", "PlaceHolderPageTitleInTitleArea");
			designContentPlaceHolder.Add("PlaceHolderPageTitleInTitleArea", xElement);
			xElement2.AddBeforeSelf(xElement);
		}
		XElement xElement3 = null;
		if (designContentPlaceHolder.ContainsKey("PlaceHolderPageTitle"))
		{
			xElement3 = designContentPlaceHolder["PlaceHolderPageTitle"];
		}
		else
		{
			XElement xElement4 = designContentPlaceHolder["PlaceHolderMain"];
			xElement3 = new XElement(xElement4);
			xElement3.SetAttributeValue("ID", "PlaceHolderPageTitleInTitleArea");
			designContentPlaceHolder.Add("PlaceHolderPageTitleInTitleArea", xElement3);
			xElement4.AddBeforeSelf(xElement3);
		}
		SPField val = null;
		try
		{
			val = contentType.Fields[FieldId.Title];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(2175892u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Can not find the title field in the content type");
		}
		if (val != null)
		{
			Component component = new Component();
			component.HasDivAround = false;
			ComponentMarkup.SetComponentForPageFields(component, val, shouldBeValueField: true);
			component.ConvertMarkupTreeToSnippetTree();
			DesignUtilities.AddChildrenToNode(xElement, component.SnippetTree);
			autoChangedContentPlaceHolders.Add("PlaceHolderPageTitleInTitleArea");
			Component component2 = new Component();
			component2.HasDivAround = false;
			ComponentMarkup.SetComponentForPageFields(component2, val, shouldBeValueField: true);
			component2.ConvertMarkupTreeToSnippetTree();
			DesignUtilities.AddChildrenToNode(xElement3, component2.SnippetTree);
			autoChangedContentPlaceHolders.Add("PlaceHolderPageTitle");
		}
	}

	internal void InjectEditModePanelCSS()
	{
		XElement xElement = null;
		if (designContentPlaceHolder.ContainsKey("PlaceHolderAdditionalPageHead"))
		{
			xElement = designContentPlaceHolder["PlaceHolderAdditionalPageHead"];
			InjectSnippet(xElement, "EditModePanelCss", addSnippetAsFirstChild: false);
			autoChangedContentPlaceHolders.Add("PlaceHolderAdditionalPageHead");
		}
	}

	internal void InjectPageFieldsForContentType(SPContentType contentType, bool excludeCatalogField)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		XElement xElement = designContentPlaceHolder["PlaceHolderMain"];
		SPContentTypeCollection contentTypes = base.Web.ContentTypes;
		bool flag = false;
		if (xElement == null || contentType == null)
		{
			return;
		}
		ArrayList arrayList = SharepointPublishingToolboxService.FilterOutPageFields(contentType, contentTypes);
		SPField val = null;
		try
		{
			val = contentType.Fields[FieldId.Title];
			arrayList.Insert(0, val);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(2175893u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Can not find the title field in the content type");
		}
		foreach (SPField item in arrayList)
		{
			SPField val2 = item;
			if (!val2.Hidden && (!excludeCatalogField || !(val2.Id == FieldId.ProductCatalogSource)))
			{
				xElement.Add(new XText(Environment.NewLine));
				Component component = new Component();
				component.SiteCollectionForPreview = base.Web.Site;
				component.PreviewPageContext = newNonEditablePageLayoutPath;
				if (val2.Id == FieldId.Title)
				{
					ComponentMarkup.SetComponentForPageFields(component, val2, "<Publishing:EditModePanel runat=\"server\" CssClass=\"edit-mode-panel\"><{0}:{1} FieldName=\"{2}\" runat=\"server\"/></Publishing:EditModePanel>", ComponentMarkup.PageDirectives.PublishingWebControlsNameSpace, shouldBeValueField: false);
				}
				else
				{
					ComponentMarkup.SetComponentForPageFields(component, val2);
				}
				component.ConvertMarkupTreeToSnippetTree();
				DesignUtilities.AddChildrenToNode(xElement, component.SnippetTree);
				flag = true;
			}
		}
		if (flag)
		{
			autoChangedContentPlaceHolders.Add("PlaceHolderMain");
		}
	}

	private void RefreshMaster(string refreshUsingMasterPath)
	{
		if (designType != DesignFileType.PageLayout)
		{
			throw new InvalidOperationException("This operation can only be called on a page layout design");
		}
		RunOnlyIfFirstEvent(delegate
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			string text = refreshUsingMasterPath;
			if (text == null)
			{
				text = FromMasterPath;
			}
			CommonUtilities.ConfirmNotNull(text, "Refresh Master Path");
			ContentTypeIdFieldValue contentTypeIdFieldValue = (ContentTypeIdFieldValue)base.EditableListItem[FieldId.AssociatedContentType];
			SPContentType value = base.Web.ContentTypes[contentTypeIdFieldValue.Id];
			CommonUtilities.ConfirmNotNull(value, "Associated Content Type");
			HandleComments(convertToPageLayout: true);
			RetrieveContentPlaceHolder(includeHidden: false);
			DesignFile masterDesignForPath = GetMasterDesignForPath(text);
			masterDesignForPath.HandleComments(convertToPageLayout: true);
			masterDesignForPath.ReplaceDefaultContentPlaceHolderTextWithPageLayoutText();
			DesignUtilities.RemoveChromeElements(masterDesignForPath.DocumentXml.Root);
			masterDesignForPath.RetrieveContentPlaceHolder(includeHidden: false);
			base.DocumentXml = masterDesignForPath.DocumentXml;
			RestoreContentPlaceHolders(masterDesignForPath);
			ConvertContentPlaceHoldersIntoSharePointMarkupLines();
			RestorePromoDemoData();
			SaveDocumentXmlToEditableFile();
			RefetchEditableListItemIfStale();
			SyncHashCodesKeyToListItem(masterDesignForPath.NonEditableListItem, base.EditableListItem);
			((SPItem)base.EditableListItem).Update();
			RemoveMessages(typeof(OutdatedMessage));
			UpdateStatusColumn();
			UpdateEditableListItemIfNeeded();
			documentXmlIsSet = false;
			ConvertEditableFileToNonEditableFile();
		});
	}

	private void RestoreContentPlaceHolders(DesignFile masterDesign)
	{
		foreach (KeyValuePair<string, XElement> item in masterDesign.designContentPlaceHolder)
		{
			XElement value = item.Value;
			if (designContentPlaceHolder.Keys.Contains(item.Key))
			{
				XElement xElement = designContentPlaceHolder[item.Key];
				string elementAttributeIgnoreCase = DesignUtilities.GetElementAttributeIgnoreCase(xElement, "id");
				if (Convert.ToBoolean(base.EditableListItem.Properties["ContentPlaceHolderChanged" + elementAttributeIgnoreCase], CultureInfo.InvariantCulture))
				{
					value.ReplaceWith(xElement);
				}
			}
		}
	}

	private void RestorePromoDemoData()
	{
		if (propertyDemotionComment != null)
		{
			GetChildElementOrCreateUsingLookup(base.DocumentXml.Root, "head", null, out var element);
			element.Add(propertyDemotionComment);
		}
	}

	private static void AddChangedContentPlaceHolderHashCode(SPListItem item, List<string> changedCPHs)
	{
		if (item == null || changedCPHs == null || changedCPHs.Count() <= 0)
		{
			return;
		}
		string value = "1";
		foreach (string changedCPH in changedCPHs)
		{
			item.Properties["ContentPlaceHolderHash" + changedCPH] = value;
		}
	}

	private static void SyncHashCodesKeyToListItem(SPListItem fromItem, SPListItem toItem)
	{
		if (DesignUtilities.IsSameValue(toItem.Properties["MasterHash"], fromItem.Properties["MasterHash"]))
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (string key in toItem.Properties.Keys)
		{
			if (key.StartsWith("ContentPlaceHolderChanged", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(key.Substring("ContentPlaceHolderChanged".Length));
			}
		}
		string[] array = new string[toItem.Properties.Count];
		toItem.Properties.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.StartsWith("ContentPlaceHolderHash", StringComparison.OrdinalIgnoreCase))
			{
				string value = text2.Substring("ContentPlaceHolderHash".Length);
				if (!list.Contains(value, StringComparer.OrdinalIgnoreCase))
				{
					toItem.Properties.Remove(text2);
				}
			}
		}
		toItem.Properties["MasterHash"] = fromItem.Properties["MasterHash"];
	}

	private void ConvertContentPlaceHoldersIntoSharePointMarkupLines()
	{
		OperateOnAllContentPlaceHolders(ConvertContentPlaceHolderIntoSharePointMarkupLines);
	}

	private void OperateOnAllContentPlaceHolders(Action<XElement> action)
	{
		IEnumerable<XElement> contentPlaceHoldersDescendants = DesignUtilities.GetContentPlaceHoldersDescendants(base.DocumentXml.Root, includingHidden: false);
		OperateOnEachContentPlaceHolders(contentPlaceHoldersDescendants.ToList(), action);
	}

	private static void OperateOnEachContentPlaceHolders(IEnumerable<XElement> contentPlaceHolders, Action<XElement> action)
	{
		foreach (XElement contentPlaceHolder in contentPlaceHolders)
		{
			action(contentPlaceHolder);
		}
	}

	private static void ConvertContentPlaceHolderIntoSharePointMarkupLines(XElement contentPlaceHolder)
	{
		if (contentPlaceHolder.Parent != null)
		{
			IEnumerable<XElement> contentPlaceHoldersDescendants = DesignUtilities.GetContentPlaceHoldersDescendants(contentPlaceHolder, includingHidden: false);
			OperateOnEachContentPlaceHolders(contentPlaceHoldersDescendants.ToList(), ConvertContentPlaceHolderIntoSharePointMarkupLines);
			string fullElementNameWithNameSpacePrefix;
			bool runAtServer;
			bool isAspContentPlaceHolder;
			string stringForComment = Component.GetStringForComment(contentPlaceHolder, out fullElementNameWithNameSpacePrefix, out runAtServer, out isAspContentPlaceHolder, removeNamespaceDeclarations: true);
			XComment content = new XComment("MS:<" + stringForComment + ">");
			XComment content2 = new XComment("ME:</asp:ContentPlaceHolder>");
			contentPlaceHolder.AddBeforeSelf(content);
			contentPlaceHolder.AddAfterSelf(content2);
			DesignUtilities.RemoveNodeAndKeepChildren(contentPlaceHolder);
		}
	}

	private bool SaveContentPlaceHolders(XmlWriter xmlWriter)
	{
		bool result = false;
		List<XElement> list = DesignUtilities.GetContentPlaceHoldersDescendants(base.DocumentXml.Root, includingHidden: true).ToList();
		BitArray bitArray = new BitArray(list.Count);
		XNamespace namespaceOfPrefix = base.DocumentXml.Root.GetNamespaceOfPrefix("asp");
		checked
		{
			for (int i = 0; i < list.Count(); i++)
			{
				XElement xElement = list[i];
				bitArray[i] = false;
				string elementAttributeIgnoreCase = DesignUtilities.GetElementAttributeIgnoreCase(xElement, "id");
				XElement content = new XElement("DesignerTempNode", new XAttribute("name", elementAttributeIgnoreCase));
				if (xElement.Parent != null)
				{
					xElement.ReplaceWith(content);
				}
			}
			for (int j = 0; j < list.Count(); j++)
			{
				XElement xElement2 = list[j];
				if (bitArray[j])
				{
					continue;
				}
				string elementAttributeIgnoreCase2 = DesignUtilities.GetElementAttributeIgnoreCase(xElement2, "id");
				if (elementAttributeIgnoreCase2 == null)
				{
					continue;
				}
				int hashCode = GetHashCode(xElement2);
				int? num = (int?)base.EditableListItem.Properties["ContentPlaceHolderHash" + elementAttributeIgnoreCase2];
				if (!num.HasValue)
				{
					UpdateEditableListItemProp("ContentPlaceHolderHash" + elementAttributeIgnoreCase2, hashCode);
				}
				if (base.EditableListItem.Properties["MasterHash"] == null || (num.HasValue && hashCode != num))
				{
					IEnumerable<XElement> enumerable = from item in xElement2.Descendants().AsParallel()
						where item.Name.LocalName.Equals("DesignerTempNode")
						select item;
					foreach (XElement subcph in enumerable)
					{
						string elementAttributeIgnoreCase3 = DesignUtilities.GetElementAttributeIgnoreCase(subcph, "name");
						if (elementAttributeIgnoreCase3 != null)
						{
							int index = list.FindIndex((XElement e) => string.Compare(DesignUtilities.GetElementAttributeIgnoreCase(e, "id"), DesignUtilities.GetElementAttributeIgnoreCase(subcph, "name"), StringComparison.OrdinalIgnoreCase) == 0);
							bitArray[index] = true;
							XElement xElement3 = new XElement("div");
							DesignUtilities.TryCopyNodeChildren(list[index], xElement3);
							subcph.ReplaceWith(xElement3);
						}
					}
					UpdateEditableListItemProp("ContentPlaceHolderChanged" + elementAttributeIgnoreCase2, true.ToString());
					bitArray[j] = false;
				}
				else
				{
					bitArray[j] = true;
				}
			}
			for (int num2 = 0; num2 < list.Count(); num2++)
			{
				XElement xElement4 = list[num2];
				if (!bitArray[num2])
				{
					XElement xElement5 = new XElement(namespaceOfPrefix + "Content", new XAttribute(XNamespace.Xmlns + "asp", namespaceOfPrefix));
					xElement5.SetAttributeValue("runat", "server");
					xElement5.SetAttributeValue("ContentPlaceHolderID", DesignUtilities.GetElementAttributeIgnoreCase(xElement4, "id"));
					DesignUtilities.TryCopyNodeChildren(xElement4, xElement5);
					xElement5.WriteTo(xmlWriter);
					result = true;
				}
			}
			UpdateEditableListItemIfNeeded();
			return result;
		}
	}

	private void UpdateHashCodes()
	{
		if (base.DocumentXml != null)
		{
			int hashCode = GetHashCode(base.DocumentXml);
			UpdateListItemProperty("MasterHash", hashCode);
		}
	}

	private int GetHashCode(XNode elem)
	{
		return equalityComparer.GetHashCode(elem);
	}

	internal override string GetNonEditablePath(string editablePath)
	{
		string fileNameWithoutExtension = null;
		if (!CommonUtilities.GetFileNameWithOutExtension(editablePath, new string[2] { ".html", ".htm" }, out fileNameWithoutExtension))
		{
			return null;
		}
		if (DesignType == DesignFileType.Master)
		{
			return fileNameWithoutExtension + ".master";
		}
		if (DesignType == DesignFileType.PageLayout)
		{
			return fileNameWithoutExtension + ".aspx";
		}
		return null;
	}

	internal override string GetEditablePath(string nonEditablePath)
	{
		return AssociatedFile.GetEditableHtmlUrl(nonEditablePath);
	}

	internal override List<FileMessage> Messages()
	{
		if (messages == null)
		{
			messages = base.Messages();
			if (designType == DesignFileType.PageLayout)
			{
				DesignFile masterDesign = MasterDesign;
				if (masterDesign != null && MasterHashCode.HasValue && MasterHashCode != masterDesign.MasterHashCode)
				{
					messages.Add(new OutdatedMessage(FileMessageType.Warning, "HtmlDesignOutdated", this));
				}
			}
		}
		return messages;
	}

	private void RemoveMessages(Type messageClassType)
	{
		messages.RemoveAll((FileMessage message) => message.GetType() == messageClassType);
	}

	internal override string GetDefaultPreviewPath()
	{
		if (designType == DesignFileType.PageLayout && MasterDesign != null && MasterDesign.NonEditableExist)
		{
			string text = CommonUtilities.ConcatUrls(base.Web.ServerRelativeUrl, MasterDesign.NonEditableListItem.Url);
			return base.GetDefaultPreviewPath() + "?InDesignPreview=True&OverrideMasterPageUrl=" + SPHttpUtility.UrlKeyValueEncode(text) + "&PagePreview=true";
		}
		if (designType == DesignFileType.Master && base.NonEditableListItem != null)
		{
			return DesignUtilities.GetPreviewWithMaster(CommonUtilities.ConcatUrls(base.Web.ServerRelativeUrl, base.NonEditableListItem.Url));
		}
		return GetNonEditablePath();
	}

	internal override string GetPreviewPath()
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		DesignFile designFile;
		if (DesignType == DesignFileType.PageLayout)
		{
			designFile = MasterDesign;
			designFile.LoadConversionMessagesFromNonEditableListItem();
		}
		else
		{
			designFile = this;
		}
		if (HasANoPreviewMessages())
		{
			text = PreviewWithStatusPage.GetBlankPreviewSrc();
		}
		else if (designFile.HasANoPreviewMessages())
		{
			text = PreviewWithStatusPage.GetBlankPreviewSrc();
			if (DesignType == DesignFileType.PageLayout)
			{
				Messages().Add(new NoPreviewMessage(FileMessageType.Error, Resources.GetFormattedString("HtmlDesignPageLayoutBasedOnBrokenMasterPage", designFile.GetEditablePath(designFile.GetNonEditablePath()))));
			}
		}
		else
		{
			if (Messages().Count == 0)
			{
				if (DesignType == DesignFileType.PageLayout)
				{
					Messages().Insert(0, new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPreviewPageLayoutStatusMessage")));
				}
				else
				{
					messages.Insert(0, new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPreviewMasterPageStatusMessage")));
				}
			}
			text = base.SpecifiedPreviewUrl;
			if (text != null)
			{
				string text2 = string.Empty;
				if (DesignType == DesignFileType.PageLayout)
				{
					try
					{
						string text3 = TaxonomyNavigation.GetPageUrlForFriendlyUrl(base.Web.Site, text);
						if (string.IsNullOrEmpty(text3))
						{
							text3 = text;
						}
						SPWeb val = base.Web.Site.OpenWeb(text3, false);
						SPListItem listItem;
						try
						{
							listItem = val.GetListItem(text3);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
						SPListItem listItem2 = base.Web.GetListItem(GetEditablePath(GetNonEditablePath()));
						SPContentTypeId contentTypeId = listItem.ContentTypeId;
						SPContentTypeId id = ((ContentTypeIdFieldValue)listItem2[FieldId.AssociatedContentType]).Id;
						if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(id))
						{
							text = GetDefaultPreviewPath();
							messages.Add(new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPageLayoutUsingServerPreview")));
						}
						else
						{
							text2 = MasterDesign.GetServerRelativeNonEditablePath();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2376864u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Checking preview URL CT matches PL associated CT : {0}", ex.Message);
						text = GetDefaultPreviewPath();
						messages.Add(new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPageLayoutUsingServerPreview")));
					}
				}
				else
				{
					try
					{
						string text4 = TaxonomyNavigation.GetPageUrlForFriendlyUrl(base.Web.Site, text);
						if (string.IsNullOrEmpty(text4))
						{
							text4 = text;
						}
						SPWeb val2 = base.Web.Site.OpenWeb(text4, false);
						SPListItem listItem3;
						try
						{
							listItem3 = val2.GetListItem(text4);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
						if (listItem3 == null)
						{
							text = CommonUtilities.ConvertToAbsoluteUrl(base.Web.ServerRelativeUrl, base.Web.Site);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(2376865u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Checking preview URL is exist : {0}", ex2.Message);
						text = CommonUtilities.ConvertToAbsoluteUrl(base.Web.ServerRelativeUrl, base.Web.Site);
					}
					text2 = GetServerRelativeNonEditablePath();
				}
				if (!string.IsNullOrEmpty(text2))
				{
					string text5 = text;
					text = text5 + (CommonUtilities.IsUrlContainsQueryString(text) ? "&" : "?") + "OverrideMasterPageUrl=" + SPUtility.ConcatUrls("", text2) + "&PagePreview=true";
				}
			}
			else
			{
				text = GetDefaultPreviewPath();
				if (DesignType == DesignFileType.PageLayout)
				{
					Messages().Add(new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPageLayoutUsingServerPreview")));
				}
				else
				{
					Messages().Add(new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignMasterPageUsingServerPreview")));
				}
			}
		}
		return text;
	}
}
