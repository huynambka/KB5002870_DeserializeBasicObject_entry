using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal static class XmlLoadMain
{
	private class CellStringValue
	{
		public string Value;
	}

	private enum NamespaceCategory
	{
		Visio,
		MC,
		Theme,
		VisioTheme,
		Unsupported
	}

	internal const string VsdxNamespaceMC = "http://schemas.openxmlformats.org/markup-compatibility/2006";

	internal const string VsdxNamespaceTheme = "http://schemas.openxmlformats.org/drawingml/2006/main";

	internal const string VsdxNamespaceVisioTheme = "http://schemas.microsoft.com/office/visio/2012/theme";

	private static XmlLoadChild loadChildFunction = LoadChild;

	private static XmlLoadText loadTextFunction = LoadText;

	public static void LoadChildElements(object theObject, XmlReaderController readerController)
	{
		readerController.LoadContents(null, loadChildFunction, theObject);
	}

	public static void LoadChildElementsWithText(object theObject, XmlReaderController readerController)
	{
		readerController.LoadContents(loadTextFunction, loadChildFunction, theObject);
	}

	private static void LoadDocument(XmlReaderController readerController)
	{
		Document document = (Document)readerController.Root;
		EntryContext.Current = new EntryContext(document);
		try
		{
			LoadChildElements(document, readerController);
		}
		finally
		{
			if (document.RootEntry != null)
			{
				document.RootEntry.ValueNode.TrimExcess();
			}
		}
	}

	private static void LoadComments(object objManager, XmlReaderController readerController)
	{
		if (objManager is CommentManager theObject)
		{
			LoadChildElements(theObject, readerController);
		}
	}

	private static void LoadAuthorList(object objManager, XmlReaderController readerController)
	{
		if (objManager is CommentManager theObject)
		{
			LoadChildElements(theObject, readerController);
		}
	}

	private static void LoadAuthorEntry(object objManager, XmlReaderController readerController)
	{
		if (objManager is CommentManager commentManager)
		{
			Author author = XmlLoadUtility.LoadAuthorEntryAttributes(readerController);
			if (author != null)
			{
				commentManager.AddAuthor(author);
			}
		}
	}

	private static void LoadCommentList(object objManager, XmlReaderController readerController)
	{
		if (objManager is CommentManager theObject)
		{
			LoadChildElements(theObject, readerController);
		}
	}

	private static void LoadCommentEntry(object objManager, XmlReaderController readerController)
	{
		if (objManager is CommentManager commentManager)
		{
			Comment comment = XmlLoadUtility.LoadCommentEntryAttributes(readerController);
			if (comment != null)
			{
				LoadChildElementsWithText(comment, readerController);
				commentManager.AddComment(comment);
			}
		}
	}

	private static void LoadColorTable(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VisioDocument);
		Document document = (Document)readerController.Root;
		LoadChildElements(document.Colors, readerController);
	}

	private static void LoadColorEntry(object theParent, XmlReaderController readerController)
	{
		XmlLoadUtility.LoadColorEntryAttributes(theParent, readerController);
		LoadChildElements(null, readerController);
	}

	private static void LoadFaceNameTable(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VisioDocument);
		Document document = (Document)readerController.Root;
		LoadChildElements(document.Fonts, readerController);
	}

	private static void LoadFaceName(object theParent, XmlReaderController readerController)
	{
		XmlLoadUtility.LoadFaceNameAttributes(theParent, readerController);
		LoadChildElements(null, readerController);
	}

	private static void LoadStyleSheets(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VisioDocument);
		readerController.VsdxPart.LinkedStyleIDsList = new List<LinkedStyleIDs>();
		Document document = (Document)readerController.Root;
		LoadChildElements(document, readerController);
		if (!document.Styles.IdTable.TryGetItem(0L, out var item))
		{
			throw new InvalidOperationException("Style 0 doesn't exist");
		}
		foreach (LinkedStyleIDs linkedStyleIDs in readerController.VsdxPart.LinkedStyleIDsList)
		{
			if (document.Styles.IdTable.TryGetItem(linkedStyleIDs.LineStyle, out var item2))
			{
				linkedStyleIDs.Style.LineStyle = item2;
			}
			else
			{
				Logger.Current.LogMessageTag(1836294u, LogCategory.FileHandler, LogTraceLevel.Medium, "Cannot find style {0}'s {1} style in file '{2}'", linkedStyleIDs.Style.ID, "line", document.Info.Url);
				linkedStyleIDs.Style.LineStyle = item;
			}
			if (document.Styles.IdTable.TryGetItem(linkedStyleIDs.FillStyle, out item2))
			{
				linkedStyleIDs.Style.FillStyle = item2;
			}
			else
			{
				Logger.Current.LogMessageTag(1836295u, LogCategory.FileHandler, LogTraceLevel.Medium, "Cannot find style {0}'s {1} style in file '{2}'", linkedStyleIDs.Style.ID, "fill", document.Info.Url);
				linkedStyleIDs.Style.FillStyle = item;
			}
			if (document.Styles.IdTable.TryGetItem(linkedStyleIDs.TextStyle, out item2))
			{
				linkedStyleIDs.Style.TextStyle = item2;
				continue;
			}
			Logger.Current.LogMessageTag(1836296u, LogCategory.FileHandler, LogTraceLevel.Medium, "Cannot find style {0}'s {1} style in file '{2}'", linkedStyleIDs.Style.ID, "text", document.Info.Url);
			linkedStyleIDs.Style.TextStyle = item;
		}
		readerController.VsdxPart.LinkedStyleIDsList.Clear();
	}

	private static void LoadStyleSheet(object parent, XmlReaderController readerController, string parentXmlElement)
	{
		readerController.ValidateParentXmlElement(parentXmlElement, XmlNameID.StyleSheets);
		Style style = XmlLoadUtility.LoadStyleSheetAttributes(parent, readerController);
		EntryContext.Current = new EntryContext(style);
		try
		{
			LoadChildElements(style, readerController);
		}
		finally
		{
			if (style.RootEntry != null)
			{
				style.RootEntry.ValueNode.TrimExcess();
			}
		}
	}

	private static void LoadDocumentSheet(object parent, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VisioDocument);
		XmlLoadUtility.LoadDocumentSheetAttribute(readerController);
		LoadChildElements((Document)parent, readerController);
	}

	private static void LoadPublishSettings(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VisioDocument);
		LoadChildElements(theObject, readerController);
		if (readerController.VsdxPart.PublishedForegoundPageCount == 0)
		{
			readerController.VsdxPart.MarkZeroPublishedPage();
		}
		if (readerController.VsdxPart.RefreshableDataCount == 0)
		{
			readerController.VsdxPart.MarkZeroRefreshableData();
		}
	}

	private static void LoadPublishedPage(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.PublishSettings);
		XmlLoadUtility.LoadPublishedPageAttributes(readerController);
		LoadChildElements(null, readerController);
	}

	private static void LoadRefreshableData(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.PublishSettings);
		XmlLoadUtility.LoadRefreshableDataAttributes(readerController);
		LoadChildElements(null, readerController);
	}

	private static void LoadMasters(XmlReaderController readerController)
	{
		Document theObject = (Document)readerController.Root;
		LoadChildElements(theObject, readerController);
	}

	private static void LoadMasterStub(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Masters);
		Master master = XmlLoadUtility.LoadMasterStubAttributes(readerController);
		EntryContext.Current = new EntryContext(master);
		try
		{
			LoadChildElements(master, readerController);
		}
		finally
		{
			if (master.RootEntry != null)
			{
				master.RootEntry.ValueNode.TrimExcess();
			}
		}
	}

	private static void LoadExtensions(XmlReaderController readerController)
	{
		readerController.Document.Info.ExtensionFunctions = new ExtensionFunctions();
		LoadChildElements(readerController.Document, readerController);
	}

	private static bool LoadSectionDef(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Extensions);
		readerController.VsdxPart.RowDefLoaded = false;
		ExtensionSectionInfo extensionSectionInfo = XmlLoadUtility.LoadSectionDefAttributes(theObject, readerController);
		LoadChildElements(extensionSectionInfo, readerController);
		readerController.VsdxPart.RowDefLoaded = false;
		return true;
	}

	private static void LoadRowDef(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SectionDef);
		if (readerController.VsdxPart.RowDefLoaded)
		{
			throw new InvalidOperationException("<SectionRef> can have only one <RowRef> child element");
		}
		readerController.VsdxPart.RowDefLoaded = true;
		readerController.VsdxPart.LoadingRowDef = true;
		ExtensionRowInfo extensionRowInfo = ExtensionHelper.RegisterExtensionRow(readerController.Root.OwnerDocument, (ExtensionSectionInfo)theObject);
		LoadChildElements(extensionRowInfo, readerController);
		readerController.VsdxPart.LoadingRowDef = false;
	}

	public static void LoadCellDef(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		XmlLoadUtility.LoadCellDefAttributes(theObject, readerController, parentXmlElementName);
	}

	public static void LoadFunctionDef(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Extensions);
		XmlLoadUtility.LoadFunctionDefAttributes(theObject, readerController);
	}

	private static void LoadPages(XmlReaderController readerController)
	{
		readerController.VsdxPart.BackgroundPageList = new List<Tuple<Page, long>>();
		Document document = (Document)readerController.Root;
		LoadChildElements(document, readerController);
		foreach (Tuple<Page, long> backgroundPage in readerController.VsdxPart.BackgroundPageList)
		{
			if (document.Pages.IdTable.TryGetItem(backgroundPage.Item2, out var item))
			{
				backgroundPage.Item1.BackgroundPage = item;
				continue;
			}
			string error = string.Format(CultureInfo.InvariantCulture, "Cannot resolve page {0}'s backgroud page ID {1}", new object[2] { item.ID, backgroundPage.Item2 });
			XmlLoadUtility.LogIgnorableReferenceResolveError(readerController, error);
		}
		readerController.VsdxPart.BackgroundPageList.Clear();
	}

	private static bool LoadPageStub(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Pages);
		Page page = XmlLoadUtility.LoadPageStubAttributes(readerController);
		if (page != null)
		{
			EntryContext.Current = new EntryContext(page);
			try
			{
				LoadChildElements(page, readerController);
			}
			finally
			{
				if (page.RootEntry != null)
				{
					page.RootEntry.ValueNode.TrimExcess();
				}
			}
			return true;
		}
		return false;
	}

	private static bool LoadTextSection(object theObject, XmlReaderController readerController)
	{
		readerController.LastWhitespacePlainText = null;
		VObject vObject = (VObject)theObject;
		if (!(vObject is Shape shape))
		{
			return false;
		}
		shape.RichText = new RichTextStream();
		LoadChildElementsWithText(shape.RichText, readerController);
		return true;
	}

	private static void LoadTextCP(object theObject, XmlReaderController readerController)
	{
		RichTextStream richTextStream = (RichTextStream)theObject;
		if (readerController.LastWhitespacePlainText != null)
		{
			if (!richTextStream.Empty)
			{
				richTextStream.Append(new PlainTextToken(readerController.LastWhitespacePlainText));
			}
			readerController.LastWhitespacePlainText = null;
		}
		XmlLoadUtility.LoadTextCPAttributes(theObject, readerController);
		LoadChildElements(null, readerController);
	}

	private static void LoadTextPP(object theObject, XmlReaderController readerController)
	{
		RichTextStream theObject2 = (RichTextStream)theObject;
		readerController.LastWhitespacePlainText = null;
		XmlLoadUtility.LoadTextPPAttributes(theObject2, readerController);
		LoadChildElements(null, readerController);
	}

	private static void LoadTextTP(object theObject, XmlReaderController readerController)
	{
		RichTextStream theObject2 = (RichTextStream)theObject;
		readerController.LastWhitespacePlainText = null;
		XmlLoadUtility.LoadTextTPAttributes(theObject2, readerController);
		LoadChildElements(null, readerController);
	}

	private static bool LoadTextField(object theObject, XmlReaderController readerController)
	{
		RichTextStream richTextStream = (RichTextStream)theObject;
		if (readerController.LastWhitespacePlainText != null)
		{
			richTextStream.Append(new PlainTextToken(readerController.LastWhitespacePlainText));
			readerController.LastWhitespacePlainText = null;
		}
		TextFieldToken textFieldToken = XmlLoadUtility.LoadTextFieldAttributes(theObject, readerController);
		if (textFieldToken != null)
		{
			LoadChildElementsWithText(textFieldToken, readerController);
		}
		return textFieldToken != null;
	}

	private static bool LoadForeignData(object theObject, XmlReaderController readerController)
	{
		ForeignData foreignData = XmlLoadUtility.LoadForeignDataAttributes((VObject)theObject, readerController);
		if (foreignData == null)
		{
			return false;
		}
		LoadChildElements(foreignData, readerController);
		return true;
	}

	private static bool LoadSection(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		ValueNode valueNode = XmlLoadUtility.LoadSectionAtrributes(theObject, readerController, parentXmlElementName);
		if (valueNode != null)
		{
			try
			{
				LoadChildElements(valueNode, readerController);
			}
			finally
			{
				valueNode.TrimExcess();
			}
			readerController.CurrentVObject = null;
			return true;
		}
		return false;
	}

	private static bool LoadRow(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		ValueNode valueNode = XmlLoadUtility.LoadRowAtrributes(theObject, readerController, parentXmlElementName);
		if (valueNode != null)
		{
			try
			{
				LoadChildElements(valueNode, readerController);
			}
			finally
			{
				valueNode.TrimExcess();
			}
			return true;
		}
		return false;
	}

	private static bool LoadCell(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		string attribute = readerController.GetAttribute("F");
		string attribute2 = readerController.GetAttribute("E");
		string attribute3 = readerController.GetAttribute("U");
		string text = readerController.GetAttribute("V");
		string attribute4 = readerController.GetAttribute("N");
		if (text == null)
		{
			CellStringValue cellStringValue = new CellStringValue();
			readerController.LoadContents(loadTextFunction, loadChildFunction, cellStringValue);
			text = cellStringValue.Value;
		}
		else
		{
			LoadChildElements(null, readerController);
		}
		if (!XmlLoadUtility.LoadCellAttributes(theObject, readerController, parentXmlElementName, attribute4, text, attribute3, attribute, attribute2))
		{
			return false;
		}
		return true;
	}

	private static bool LoadConnects(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		VObject vObject = (VObject)theObject;
		XmlNameID expectedParent = ((vObject.GetTypeCode() == VObject.TypeCode.Master) ? XmlNameID.MasterContents : XmlNameID.PageContents);
		readerController.ValidateParentXmlElement(parentXmlElementName, expectedParent);
		if (vObject is Page page)
		{
			LoadChildElements(page.Connects, readerController);
			return true;
		}
		return false;
	}

	private static void LoadConnect(object theObject, XmlReaderController readerController)
	{
		Connects connects = (Connects)theObject;
		XmlLoadUtility.LoadConnectAttributes(connects, readerController);
	}

	private static void LoadPageSheet(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		PageBase pageBase = (PageBase)theObject;
		XmlNameID expectedParent = ((pageBase.GetTypeCode() == VObject.TypeCode.Master) ? XmlNameID.Master : XmlNameID.Page);
		readerController.ValidateParentXmlElement(parentXmlElementName, expectedParent);
		XmlLoadUtility.LoadPageSheetAttributes(pageBase, readerController);
		LoadChildElements(pageBase, readerController);
	}

	private static void LoadMetroRelationship(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		XmlLoadUtility.LoadMetroRelationshipAttributes(theObject, readerController, parentXmlElementName);
		LoadChildElements(null, readerController);
	}

	private static bool LoadShape(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Shapes);
		if (XmlLoadUtility.IsShapeMarkedAsDeleted(readerController))
		{
			return false;
		}
		Page page = readerController.Root as Page;
		Master master = readerController.Root as Master;
		Document document = null;
		if (page != null)
		{
			document = page.OwnerDocument;
		}
		else
		{
			if (master == null)
			{
				throw new InvalidOperationException("XML element \"Shape\" exists in wrong container element");
			}
			document = master.OwnerDocument;
		}
		Shape shape = XmlLoadUtility.LoadShapeAttributes(theObject, document, readerController);
		if (shape != null)
		{
			EntryContext.Current = new EntryContext(shape);
			try
			{
				LoadChildElements(shape, readerController);
			}
			finally
			{
				if (shape.RootEntry != null)
				{
					shape.RootEntry.ValueNode.TrimExcess();
				}
			}
			return true;
		}
		return false;
	}

	private static void LoadShapes(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		VObject vObject = (VObject)theObject;
		readerController.ValidateParentXmlElement(parentXmlElementName, vObject.GetTypeCode() switch
		{
			VObject.TypeCode.Master => XmlNameID.MasterContents, 
			VObject.TypeCode.Page => XmlNameID.PageContents, 
			_ => XmlNameID.Shape, 
		});
		LoadChildElements(theObject, readerController);
	}

	private static void LoadAcbAlternateContent(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		if (parentXmlElementName.Length == 0)
		{
			throw new InvalidOperationException("<AlternateContent> cannot be root element");
		}
		readerController.AcbElementName = parentXmlElementName;
		readerController.AcbPickedOneChoice = false;
		LoadChildElements(theObject, readerController);
		readerController.AcbElementName = null;
		readerController.AcbPickedOneChoice = false;
	}

	private static bool LoadAcbChoice(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.AlternateContent);
		if (readerController.AcbPickedOneChoice)
		{
			return false;
		}
		string attribute = readerController.GetAttribute("Requires");
		if (attribute != null && attribute.Equals(readerController.VisioNamespacePrefix, StringComparison.Ordinal))
		{
			readerController.AcbPickedOneChoice = true;
			LoadChildElements(theObject, readerController);
			return true;
		}
		return false;
	}

	private static bool LoadAcbFallback(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.AlternateContent);
		if (readerController.AcbPickedOneChoice)
		{
			return false;
		}
		LoadChildElements(theObject, readerController);
		return true;
	}

	private static bool LoadAcbElements(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		bool result = true;
		switch (XmlNameMap.GetXmlNameID(readerController.CurrentXMLElementLocalName))
		{
		case XmlNameID.AlternateContent:
			LoadAcbAlternateContent(theObject, readerController, parentXmlElementName);
			break;
		case XmlNameID.Fallback:
			result = LoadAcbFallback(theObject, readerController, parentXmlElementName);
			break;
		case XmlNameID.Choice:
			result = LoadAcbChoice(theObject, readerController, parentXmlElementName);
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	private static bool LoadChild(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		NamespaceCategory supportedNamespaceCategory = GetSupportedNamespaceCategory(readerController.CurrentXMLElementUri, readerController.Document);
		switch (supportedNamespaceCategory)
		{
		case NamespaceCategory.Unsupported:
			return false;
		case NamespaceCategory.MC:
			return LoadAcbElements(theObject, readerController, parentXmlElementName);
		default:
			if (readerController.AcbElementName != null)
			{
				parentXmlElementName = readerController.AcbElementName;
			}
			switch (supportedNamespaceCategory)
			{
			case NamespaceCategory.Theme:
				return LoadThemePart(theObject, readerController, parentXmlElementName);
			case NamespaceCategory.VisioTheme:
				return LoadThemePartVisioExtension(theObject, readerController, parentXmlElementName);
			default:
			{
				bool result = true;
				switch (XmlNameMap.GetXmlNameID(readerController.CurrentXMLElementLocalName))
				{
				case XmlNameID.VisioDocument:
					readerController.VisioNamespacePrefix = readerController.CurrentXmlNamespacePrefix;
					readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EmptyString);
					LoadDocument(readerController);
					break;
				case XmlNameID.Colors:
					LoadColorTable(readerController, parentXmlElementName);
					break;
				case XmlNameID.ColorEntry:
					LoadColorEntry(theObject, readerController);
					break;
				case XmlNameID.DocumentSettings:
					LoadDocumentSettings(readerController, parentXmlElementName);
					break;
				case XmlNameID.FaceNames:
					LoadFaceNameTable(readerController, parentXmlElementName);
					break;
				case XmlNameID.FaceName:
					LoadFaceName(theObject, readerController);
					break;
				case XmlNameID.StyleSheets:
					LoadStyleSheets(readerController, parentXmlElementName);
					break;
				case XmlNameID.StyleSheet:
					LoadStyleSheet(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.DocumentSheet:
					LoadDocumentSheet(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.PublishedPage:
					LoadPublishedPage(readerController, parentXmlElementName);
					break;
				case XmlNameID.RefreshableData:
					LoadRefreshableData(readerController, parentXmlElementName);
					break;
				case XmlNameID.ProtectShapes:
					result = LoadProtectShapes(theObject, readerController);
					break;
				case XmlNameID.Comments:
					LoadComments(theObject, readerController);
					break;
				case XmlNameID.AuthorList:
					LoadAuthorList(theObject, readerController);
					break;
				case XmlNameID.AuthorEntry:
					LoadAuthorEntry(theObject, readerController);
					break;
				case XmlNameID.CommentList:
					LoadCommentList(theObject, readerController);
					break;
				case XmlNameID.CommentEntry:
					LoadCommentEntry(theObject, readerController);
					break;
				case XmlNameID.Masters:
					readerController.VisioNamespacePrefix = readerController.CurrentXmlNamespacePrefix;
					readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EmptyString);
					LoadMasters(readerController);
					break;
				case XmlNameID.Master:
					LoadMasterStub(readerController, parentXmlElementName);
					break;
				case XmlNameID.Pages:
					readerController.VisioNamespacePrefix = readerController.CurrentXmlNamespacePrefix;
					readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EmptyString);
					LoadPages(readerController);
					break;
				case XmlNameID.Page:
					result = LoadPageStub(readerController, parentXmlElementName);
					break;
				case XmlNameID.Text:
					result = LoadTextSection(theObject, readerController);
					break;
				case XmlNameID.ForeignData:
					result = LoadForeignData(theObject, readerController);
					break;
				case XmlNameID.Section:
					result = LoadSection(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.Row:
					result = LoadRow(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.Cell:
				case XmlNameID.Trigger:
					result = LoadCell(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.Connects:
					result = LoadConnects(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.Connect:
					LoadConnect(theObject, readerController);
					break;
				case XmlNameID.cp:
					LoadTextCP(theObject, readerController);
					break;
				case XmlNameID.pp:
					LoadTextPP(theObject, readerController);
					break;
				case XmlNameID.tp:
					LoadTextTP(theObject, readerController);
					break;
				case XmlNameID.fld:
					result = LoadTextField(theObject, readerController);
					break;
				case XmlNameID.PageSheet:
					LoadPageSheet(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.Rel:
					LoadMetroRelationship(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.PublishSettings:
					LoadPublishSettings(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.MasterContents:
				case XmlNameID.PageContents:
				case XmlNameID.DataConnections:
				case XmlNameID.DataRecordsets:
					readerController.VisioNamespacePrefix = readerController.CurrentXmlNamespacePrefix;
					readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EmptyString);
					LoadChildElements((theObject == null) ? readerController.Root : theObject, readerController);
					break;
				case XmlNameID.Shapes:
					LoadShapes(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.DataColumns:
					readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.DataRecordset);
					LoadChildElements(theObject, readerController);
					break;
				case XmlNameID.Shape:
					result = LoadShape(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.DataConnection:
					LoadDataConnection(readerController, parentXmlElementName);
					break;
				case XmlNameID.DataRecordset:
					result = LoadDataRecordset(readerController, parentXmlElementName);
					break;
				case XmlNameID.DataColumn:
					result = LoadDataColumn(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.PrimaryKey:
					result = LoadRecordsetPrimaryKey(theObject, readerController);
					break;
				case XmlNameID.RowKeyValue:
					result = LoadRecordsetRowKeyValue(theObject, readerController);
					break;
				case XmlNameID.RowMap:
					result = LoadRecordsetRowMap(theObject, readerController);
					break;
				case XmlNameID.Extensions:
					readerController.VisioNamespacePrefix = readerController.CurrentXmlNamespacePrefix;
					readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EmptyString);
					LoadExtensions(readerController);
					break;
				case XmlNameID.SectionDef:
					result = LoadSectionDef(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.RowDef:
					LoadRowDef(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.CellDef:
					LoadCellDef(theObject, readerController, parentXmlElementName);
					break;
				case XmlNameID.FunctionDef:
					LoadFunctionDef(theObject, readerController, parentXmlElementName);
					break;
				default:
					result = false;
					break;
				}
				return result;
			}
			}
		}
	}

	private static NamespaceCategory GetSupportedNamespaceCategory(string currentNamespace, Document document)
	{
		switch (XmlNameMap.GetXmlNameID(currentNamespace))
		{
		case XmlNameID.VsdxNamespaceV15Prerelease01:
			if (document.Info.BuildLabel < 2714)
			{
				throw new InvalidOperationException("Visio VSDX file version is not supported.");
			}
			return NamespaceCategory.Visio;
		case XmlNameID.VsdxNamespaceV15:
			return NamespaceCategory.Visio;
		case XmlNameID.VsdxNamespaceMC:
			return NamespaceCategory.MC;
		case XmlNameID.VsdxNamespaceTheme:
			return NamespaceCategory.Theme;
		case XmlNameID.VsdxNamespaceVisioTheme:
			return NamespaceCategory.VisioTheme;
		default:
			return NamespaceCategory.Unsupported;
		}
	}

	private static void LoadText(string value, object theObject, XmlReaderController readerController)
	{
		RichTextStream richTextStream = theObject as RichTextStream;
		Comment comment = theObject as Comment;
		DocumentSettings documentSettings = theObject as DocumentSettings;
		CellStringValue cellStringValue = theObject as CellStringValue;
		if (richTextStream != null)
		{
			readerController.LastWhitespacePlainText = null;
			PlainTextToken token = new PlainTextToken(value);
			richTextStream.Append(token);
		}
		else if (comment != null)
		{
			comment.CommentPlainText = value;
		}
		else if (documentSettings != null)
		{
			documentSettings.ProtectShapes = XmlConvert.ToBoolean(value);
		}
		else if (cellStringValue != null)
		{
			cellStringValue.Value = value;
		}
	}

	private static void LoadDataConnection(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.DataConnections);
		Document theObject = (Document)readerController.Root;
		XmlLoadUtility.LoadDataConnectionAttributes(theObject, readerController);
		LoadChildElements(null, readerController);
	}

	private static bool LoadDataRecordset(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.DataRecordsets);
		Document theObject = (Document)readerController.Root;
		DataRecordset dataRecordset = XmlLoadUtility.LoadDataRecordsetAttributes(theObject, readerController);
		if (dataRecordset == null)
		{
			return false;
		}
		LoadChildElements(dataRecordset, readerController);
		return true;
	}

	private static bool LoadDataColumn(object theParent, XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.DataColumns);
		DataRecordset dataRecordset = theParent as DataRecordset;
		bool result = false;
		if (dataRecordset != null)
		{
			XmlLoadUtility.LoadDataColumnAttributes(dataRecordset, readerController);
			LoadChildElements(null, readerController);
			result = true;
		}
		return result;
	}

	private static bool LoadRecordsetPrimaryKey(object theParent, XmlReaderController readerController)
	{
		bool result = false;
		DataRecordset dataRecordset = (DataRecordset)theParent;
		if (dataRecordset != null)
		{
			PrimaryKeyEntry theObject = XmlLoadUtility.LoadPrimaryKeyAttributes(dataRecordset, readerController);
			LoadChildElements(theObject, readerController);
			result = true;
		}
		return result;
	}

	private static bool LoadRecordsetRowKeyValue(object theParent, XmlReaderController readerController)
	{
		bool result = false;
		if (theParent is PrimaryKeyEntry theObject)
		{
			XmlLoadUtility.LoadRecordsetRowKeyValueAttributes(theObject, readerController);
			LoadChildElements(null, readerController);
			result = true;
		}
		return result;
	}

	private static bool LoadRecordsetRowMap(object theParent, XmlReaderController readerController)
	{
		bool result = false;
		if (theParent is DataRecordset theObject)
		{
			XmlLoadUtility.LoadRecordsetRowMapAttributes(theObject, readerController);
			LoadChildElements(null, readerController);
			result = true;
		}
		return result;
	}

	private static bool LoadDocumentSettings(XmlReaderController readerController, string parentXmlElementName)
	{
		readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VisioDocument);
		Document document = (Document)readerController.Root;
		LoadChildElements(document.Settings, readerController);
		return true;
	}

	private static bool LoadProtectShapes(object theParent, XmlReaderController readerController)
	{
		if (theParent is DocumentSettings theObject)
		{
			LoadChildElementsWithText(theObject, readerController);
			return true;
		}
		return false;
	}

	private static bool LoadThemePart(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		bool result = true;
		switch (XmlNameMap.GetXmlNameID(readerController.CurrentXMLElementLocalName))
		{
		case XmlNameID.Theme:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EmptyString);
			LoadChildElements(null, readerController);
			break;
		case XmlNameID.ThemeElements:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Theme);
			ThemeInfo theObject8 = XmlLoadTheme.LoadThemeElements();
			LoadChildElements(theObject8, readerController);
			break;
		}
		case XmlNameID.ClrScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ThemeElements);
			ColorScheme theObject7 = XmlLoadTheme.LoadClrScheme(readerController);
			LoadChildElements(theObject7, readerController);
			break;
		}
		case XmlNameID.Dk1:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Dark;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Lt1:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Light;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Accent1:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Accent1;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Accent2:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Accent2;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Accent3:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Accent3;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Accent4:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Accent4;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Accent5:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Accent5;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Accent6:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ClrScheme);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Accent6;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.FontScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ThemeElements);
			FontScheme theObject6 = XmlLoadTheme.LoadFontScheme(readerController);
			LoadChildElements(theObject6, readerController);
			break;
		}
		case XmlNameID.MinorFont:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FontScheme);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.LatinFont:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.MinorFont);
			XmlLoadTheme.LoadLatinFont(theObject, readerController);
			break;
		case XmlNameID.Font:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.MinorFont);
			XmlLoadTheme.LoadFont(theObject, readerController);
			break;
		case XmlNameID.FmtScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ThemeElements);
			EffectSchemeInfo theObject5 = XmlLoadTheme.LoadFmtScheme(theObject, readerController);
			LoadChildElements(theObject5, readerController);
			break;
		}
		case XmlNameID.FillStyleLst:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FmtScheme, XmlNameID.FmtConnectorScheme);
			XmlLoadTheme.LoadFillStyleLst(theObject);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.SolidFill:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FillStyleLst, XmlNameID.Ln);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadSolidFill(theObject, parentXmlElementName);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.PattFill:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FillStyleLst);
			EffectSchemeInfo theObject5 = XmlLoadTheme.LoadPattFill(theObject);
			LoadChildElements(theObject5, readerController);
			break;
		}
		case XmlNameID.FgClr:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.PattFill);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadFgClr(theObject);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.BgClr:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.PattFill);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadBgClr(theObject);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.GradFill:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FillStyleLst, XmlNameID.Ln);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadGradFill(theObject, readerController, parentXmlElementName);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.GsLst:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.GradFill);
			XmlLoadTheme.LoadGsLst(theObject);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Gs:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.GsLst);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadGs(theObject, readerController);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.Tint:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadTint(theObject, readerController);
			break;
		case XmlNameID.Shade:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadShade(theObject, readerController);
			break;
		case XmlNameID.SatMod:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadSatMod(theObject, readerController);
			break;
		case XmlNameID.LumMod:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadLumMod(theObject, readerController);
			break;
		case XmlNameID.SatOff:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadSatOff(theObject, readerController);
			break;
		case XmlNameID.LumOff:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadLumOff(theObject, readerController);
			break;
		case XmlNameID.Alpha:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SrgbClr, XmlNameID.SchemeClr);
			XmlLoadTheme.LoadAlpha(theObject, readerController);
			break;
		case XmlNameID.Path:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.GradFill);
			XmlLoadTheme.LoadPath(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.FillToRect:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Path);
			XmlLoadTheme.LoadFillToRect(theObject, readerController);
			break;
		case XmlNameID.Lin:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.GradFill);
			XmlLoadTheme.LoadLin(theObject, readerController);
			break;
		case XmlNameID.LnStyleLst:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FmtScheme, XmlNameID.FmtConnectorScheme);
			LineEffectSchemeInfo theObject4 = XmlLoadTheme.LoadLnStyleLst(theObject);
			LoadChildElements(theObject4, readerController);
			break;
		}
		case XmlNameID.Ln:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.LnStyleLst);
			XmlLoadTheme.LoadLn(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.EffectStyleLst:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FmtScheme, XmlNameID.FmtConnectorScheme);
			XmlLoadTheme.LoadEffectStyleLst(theObject);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.EffectStyle:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectStyleLst);
			XmlLoadTheme.LoadEffectStyle(theObject);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.EffectLst:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectStyle);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.OuterShdw:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectLst);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadShadow(theObject, readerController, isOuterShdw: true);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.InnerShdw:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectLst);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadShadow(theObject, readerController, isOuterShdw: false);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.Glow:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectLst);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadGlow(theObject, readerController);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.Reflection:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectLst);
			XmlLoadTheme.LoadReflection(theObject, readerController);
			break;
		case XmlNameID.SoftEdge:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectLst);
			XmlLoadTheme.LoadSoftEdge(theObject, readerController);
			break;
		case XmlNameID.Scene3d:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectStyle);
			ValueNode theObject3 = XmlLoadTheme.LoadScene3d(theObject);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.LightRig:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Scene3d);
			XmlLoadTheme.LoadLightRig(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Rot:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.LightRig);
			XmlLoadTheme.LoadRot(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.Sp3d:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.EffectStyle);
			ValueNode theObject3 = XmlLoadTheme.LoadSp3d(theObject, readerController);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.BevelT:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Sp3d);
			XmlLoadTheme.LoadBevelT(theObject, readerController);
			break;
		case XmlNameID.ContourClr:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Sp3d);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadContourClr(theObject);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.SrgbClr:
			XmlLoadTheme.LoadSrgbClrAttributes(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.SchemeClr:
			XmlLoadTheme.LoadSchemeClr(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.ScrgbClr:
			XmlLoadTheme.LoadScrgbClrAttributes(theObject, readerController);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.ExtLst:
		case XmlNameID.Ext:
			LoadChildElements(theObject, readerController);
			break;
		default:
			result = false;
			break;
		case XmlNameID.PrstDash:
			break;
		}
		return result;
	}

	private static bool LoadThemePartVisioExtension(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		bool result = true;
		switch (XmlNameMap.GetXmlNameID(readerController.CurrentXMLElementLocalName))
		{
		case XmlNameID.Bkgnd:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			readerController.VsdxPart.CurrentColorItem = ColorItem.Background;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.ThemeScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			ThemeScheme theObject6 = XmlLoadTheme.LoadThemeScheme(theObject);
			LoadChildElements(theObject6, readerController);
			break;
		}
		case XmlNameID.Embellishment:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ThemeScheme);
			XmlLoadTheme.LoadEmbellishment(theObject, readerController);
			break;
		case XmlNameID.Multiformat:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ThemeScheme);
			XmlLoadTheme.LoadMultiformat(theObject, readerController);
			break;
		case XmlNameID.FmtSchemeEx:
		case XmlNameID.FmtConnectorSchemeEx:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.SchemeID:
			XmlLoadTheme.LoadSchemeID(theObject, readerController, parentXmlElementName);
			break;
		case XmlNameID.FmtConnectorScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			EffectSchemeInfo theObject3 = XmlLoadTheme.LoadFmtConnectorScheme(theObject, readerController);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.FillStyles:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			EffectSchemeInfo theObject3 = XmlLoadTheme.LoadFillStyles(theObject);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.FillProps:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FillStyles);
			XmlLoadTheme.LoadFillProps(theObject, readerController);
			break;
		case XmlNameID.LineStyles:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.FmtConnectorSchemeLineStyles:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.LineStyles);
			EffectSchemeInfo theObject3 = XmlLoadTheme.LoadFmtConnectorSchemeLineStyles(theObject);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.FmtSchemeLineStyles:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.LineStyles);
			EffectSchemeInfo theObject3 = XmlLoadTheme.LoadFmtSchemeLineStyles(theObject);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.LineStyle:
			XmlLoadTheme.LoadLineStyle(theObject);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.LineEx:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.LineStyle);
			XmlLoadTheme.LoadLineEx(theObject, readerController);
			break;
		case XmlNameID.Sketch:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.LineStyle);
			XmlLoadTheme.LoadSketch(theObject, readerController);
			break;
		case XmlNameID.VariationClrSchemeLst:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			XmlLoadTheme.LoadVariationClrSchemeLst(theObject);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VariationClrScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrSchemeLst);
			VariationColorScheme theObject5 = XmlLoadTheme.LoadVariationClrScheme(theObject, readerController);
			LoadChildElements(theObject5, readerController);
			break;
		}
		case XmlNameID.VarColor1:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 1;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VarColor2:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 2;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VarColor3:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 3;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VarColor4:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 4;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VarColor5:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 5;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VarColor6:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 6;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VarColor7:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationClrScheme);
			readerController.VsdxPart.CurrentVarColorIndex = 7;
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.VariationStyleSchemeLst:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			if (theObject is ThemeInfo themeInfo)
			{
				LoadChildElements(themeInfo.ThemeScheme, readerController);
			}
			break;
		case XmlNameID.VariationStyleScheme:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationStyleSchemeLst);
			VariationStyleScheme theObject4 = XmlLoadTheme.LoadVariationStyleScheme(theObject, readerController);
			LoadChildElements(theObject4, readerController);
			break;
		}
		case XmlNameID.VarStyle:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.VariationStyleScheme);
			XmlLoadTheme.LoadVarStyle(theObject, readerController);
			break;
		case XmlNameID.FontStylesGroup:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Ext);
			LoadChildElements(theObject, readerController);
			break;
		case XmlNameID.ConnectorFontStyles:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FontStylesGroup);
			EffectSchemeInfo theObject3 = XmlLoadTheme.LoadConnectorFontStyles(theObject);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.FontStyles:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FontStylesGroup);
			EffectSchemeInfo theObject3 = XmlLoadTheme.LoadFontStyles(theObject);
			LoadChildElements(theObject3, readerController);
			break;
		}
		case XmlNameID.FontProps:
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.ConnectorFontStyles, XmlNameID.FontStyles);
			ValueNodeInfo theObject2 = XmlLoadTheme.LoadFontProps(theObject, readerController);
			LoadChildElements(theObject2, readerController);
			break;
		}
		case XmlNameID.Color:
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.FontProps);
			LoadChildElements(theObject, readerController);
			break;
		default:
			result = false;
			break;
		}
		return result;
	}
}
