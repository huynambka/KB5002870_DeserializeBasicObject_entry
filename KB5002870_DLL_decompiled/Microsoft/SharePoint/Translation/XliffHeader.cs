using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class XliffHeader : XliffElement
{
	internal const string HeaderXmlName = "header";

	internal const string TranslationPackageGroupIdNoteName = "packageGroupId";

	internal const string TranslatorTypeNoteName = "translatorType";

	internal const string TypeNoteName = "type";

	internal Guid TranslationPackageGroupId { get; set; }

	internal TranslationType TranslatorType { get; private set; }

	internal abstract XliffHeaderType HeaderType { get; }

	internal List<XliffTool> Tools { get; private set; }

	internal XliffFile Parent { get; private set; }

	internal XliffHeader()
	{
		TranslationPackageGroupId = Guid.Empty;
		TranslatorType = TranslationType.Vendor;
		Tools = new List<XliffTool>();
	}

	internal XliffHeader(TranslationType translatorType, Guid packageGroupId)
	{
		TranslationPackageGroupId = packageGroupId;
		TranslatorType = translatorType;
		Tools = new List<XliffTool>
		{
			new XliffTool("SharePoint Server 2019", "Microsoft® SharePoint® Server 2019")
		};
	}

	internal static XliffHeaderType GetHeaderType(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:note", nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			if (string.IsNullOrEmpty(item.InnerText))
			{
				continue;
			}
			char[] separator = new char[1] { '=' };
			string[] array = item.InnerText.Split(separator);
			if (array.Length == 2)
			{
				string text = array[0];
				string headerType = array[1];
				if (text == "type")
				{
					return GetHeaderTypeEnumFromXml(headerType);
				}
			}
		}
		return XliffHeaderType.Unknown;
	}

	internal static string GetHeaderTypeXmlFromEnum(XliffHeaderType headerType)
	{
		return Enum.GetName(typeof(XliffHeaderType), headerType);
	}

	internal static XliffHeaderType GetHeaderTypeEnumFromXml(string headerType)
	{
		if (string.IsNullOrWhiteSpace(headerType))
		{
			return XliffHeaderType.Unknown;
		}
		if (headerType == GetHeaderTypeXmlFromEnum(XliffHeaderType.ListItem))
		{
			return XliffHeaderType.ListItem;
		}
		if (headerType == GetHeaderTypeXmlFromEnum(XliffHeaderType.TermSetItem))
		{
			return XliffHeaderType.TermSetItem;
		}
		return XliffHeaderType.Unknown;
	}

	internal override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:note", nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			if (string.IsNullOrEmpty(item.InnerText))
			{
				continue;
			}
			char[] separator = new char[1] { '=' };
			string[] array = item.InnerText.Split(separator);
			if (array.Length != 2)
			{
				continue;
			}
			string text = array[0];
			string text2 = array[1];
			switch (text)
			{
			case "translatorType":
				if (text2 == Enum.GetName(typeof(TranslationType), TranslationType.Machine))
				{
					TranslatorType = TranslationType.Machine;
				}
				else
				{
					TranslatorType = TranslationType.Vendor;
				}
				break;
			case "packageGroupId":
				TranslationPackageGroupId = XliffReader.ParseGuid(text2);
				break;
			}
		}
		xmlNodeList = node.SelectNodes("xliff:tool", nsmgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XliffTool xliffTool = new XliffTool();
			xliffTool.Deserialize(item2, nsmgr);
			Tools.Add(xliffTool);
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffFile);
	}

	internal virtual void Serialize(XmlWriter writer, XliffFile parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("header");
		writer.WriteElementString("note", "type=" + GetHeaderTypeXmlFromEnum(HeaderType));
		writer.WriteElementString("note", "translatorType=" + Enum.GetName(typeof(TranslationType), TranslatorType));
		if (TranslationPackageGroupId != Guid.Empty)
		{
			writer.WriteElementString("note", "packageGroupId=" + TranslationPackageGroupId.ToString());
		}
		foreach (XliffTool tool in Tools)
		{
			tool.Serialize(writer, this);
		}
	}

	internal override void EnsureValidForExport()
	{
		foreach (XliffTool tool in Tools)
		{
			tool.EnsureValidForExport();
		}
	}
}
