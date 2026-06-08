using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffTermSetItemHeader : XliffHeader
{
	internal const string TermStoreIdNoteName = "termStoreId";

	internal const string TermSetIdNoteName = "termSetId";

	internal const string WaterlineNoteName = "waterline";

	internal const string PathNoteName = "path";

	internal override XliffHeaderType HeaderType => XliffHeaderType.TermSetItem;

	internal Guid TermStoreId { get; private set; }

	internal Guid TermSetId { get; private set; }

	internal long Waterline { get; private set; }

	internal string Path { get; private set; }

	internal XliffTermSetItemHeader()
	{
		Waterline = -1L;
	}

	internal XliffTermSetItemHeader(TranslationType translatorType, Guid packageGroupId, Guid termStoreId, Guid termSetId, long waterline, string path)
		: base(translatorType, packageGroupId)
	{
		TermStoreId = termStoreId;
		TermSetId = termSetId;
		Path = path;
		Waterline = waterline;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		base.Deserialize(node, nsmgr);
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
			case "termStoreId":
				TermStoreId = XliffReader.ParseGuid(text2);
				break;
			case "termSetId":
				TermSetId = XliffReader.ParseGuid(text2);
				break;
			case "waterline":
				try
				{
					Waterline = Convert.ToInt64(text2, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
				break;
			case "path":
				Path = text2;
				break;
			}
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffFile parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		base.Serialize(writer, parent);
		writer.WriteElementString("note", "termStoreId=" + TermStoreId.ToString());
		writer.WriteElementString("note", "termSetId=" + TermSetId.ToString());
		if (Waterline != -1)
		{
			writer.WriteElementString("note", "waterline=" + Convert.ToString(Waterline, CultureInfo.InvariantCulture));
		}
		if (!string.IsNullOrWhiteSpace(Path))
		{
			writer.WriteElementString("note", "path=" + Path);
		}
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		base.EnsureValidForExport();
		if (TermStoreId == Guid.Empty)
		{
			throw new InvalidOperationException();
		}
		if (TermSetId == Guid.Empty)
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (TermStoreId == Guid.Empty)
		{
			return false;
		}
		if (TermSetId == Guid.Empty)
		{
			return false;
		}
		return true;
	}
}
