using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class EditingMenuParser
{
	internal const string ContextMenuXSFName = "msoStructuralEditingContextMenu";

	private const string ActionDelimiter = "::";

	private const string XCollection = "xCollection";

	internal const string Immediate = "immediate";

	internal const string xCollectionInsertBefore = "xCollection::insertBefore";

	internal const string xCollectionInsertAfter = "xCollection::insertAfter";

	internal const string xCollectionRemove = "xCollection::remove";

	internal const string xCollectionRemoveAll = "xCollection::removeAll";

	internal const string xCollectionInsert = "xCollection::insert";

	internal const string xOptionalInsert = "xOptional::insert";

	internal const string xOptionalRemove = "xOptional::remove";

	internal const string xCollectionrefreshFilter = "xCollection::refreshFilter";

	internal const string xReplace = "xReplace::replace";

	internal const string xRichTextEdit = "xRichText:edit";

	internal const string xFileAttachmentAttach = "xFileAttachment::attach";

	internal const string xFileAttachmentDownload = "xFileAttachment::download";

	internal const string xFileAttachmentRemove = "xFileAttachment::remove";

	internal const string xFileAttachmentOpen = "xFileAttachment::open";

	internal const string xFileAttachmentSaveAs = "xFileAttachment::saveAs";

	private static string[] validActions = new string[9] { "xCollection::insertBefore", "xCollection::insertAfter", "xCollection::remove", "xCollection::removeAll", "xCollection::insert", "xOptional::insert", "xOptional::remove", "xCollection::refreshFilter", "xReplace::replace" };

	private static string[] otherValidActions = new string[5] { "xFileAttachment::attach", "xFileAttachment::download", "xFileAttachment::remove", "xFileAttachment::open", "xFileAttachment::saveAs" };

	private EditingMenuParser()
	{
	}

	internal static void GenerateEditingMenuScript(ScriptWriter writer, IRenderContext renderContext, View view, AspxDocument aspxDocument)
	{
		List<EditingMenuItem> list = new List<EditingMenuItem>();
		XmlNamespaceManager builtInManifestNamespaceManager = XPathNamespaceManager.GetBuiltInManifestNamespaceManager();
		XPathNavigator xSFMenuDeclaration = GetXSFMenuDeclaration(view, builtInManifestNamespaceManager, "msoStructuralEditingContextMenu");
		ControlMenuEntryVisitor controlMenuEntryVisitor = new ControlMenuEntryVisitor(list, view);
		controlMenuEntryVisitor.VisitControl(aspxDocument);
		if (xSFMenuDeclaration != null && xSFMenuDeclaration.HasChildren)
		{
			XPathNavigator xPathNavigator = xSFMenuDeclaration.CreateNavigator();
			xPathNavigator.MoveToFirstChild();
			do
			{
				if (xPathNavigator.Name == "xsf:button")
				{
					string attribute = xPathNavigator.GetAttribute("action", string.Empty);
					string text = XmlToEdit.SanitizeXmlToEditName(xPathNavigator.GetAttribute("xmlToEdit", string.Empty));
					string attribute2 = xPathNavigator.GetAttribute("caption", string.Empty);
					string text2 = xPathNavigator.GetAttribute("showIf", string.Empty);
					if (text2 == null || text2.Length == 0)
					{
						text2 = "immediate";
					}
					bool flag = attribute != null && attribute.Length > 0 && text != null && text.Length > 0 && attribute2 != null && attribute2.Length > 0;
					if (flag & IsValidAction(attribute))
					{
						list.Add(new EditingMenuItem(attribute, text, attribute2, text2));
					}
					else if (!IsValidOtherAction(attribute) && renderContext.Browser.Type == BrowserType.None)
					{
						renderContext.Solution.ConverterLog.Add(ConverterLogId.XsfInvalidMenuButton, ConverterLogLocation.Create(view.OriginalFile.Name));
					}
				}
			}
			while (xPathNavigator.MoveToNext());
		}
		writer.WriteStartArray();
		if (list.Count > 0)
		{
			foreach (EditingMenuItem item in list)
			{
				writer.WriteStartArray();
				writer.WriteValue(item.xsfAction);
				writer.WriteValue(item.xmlToEdit);
				writer.WriteValue(HttpEncodingUtility.HtmlAttributeEncode(item.caption));
				writer.WriteValue(item.showIf);
				writer.WriteEndArray();
			}
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
	}

	private static bool IsValidAction(string action)
	{
		for (int i = 0; i < validActions.Length; i++)
		{
			if (action == validActions[i])
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsValidOtherAction(string action)
	{
		for (int i = 0; i < otherValidActions.Length; i++)
		{
			if (action == otherValidActions[i])
			{
				return true;
			}
		}
		return false;
	}

	internal static XPathNavigator GetXSFMenuDeclaration(View view, XmlNamespaceManager nsManager, string menuName)
	{
		return view.ManifestElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "xsf:menuArea[@name='{0}']", new object[1] { menuName }), nsManager);
	}
}
