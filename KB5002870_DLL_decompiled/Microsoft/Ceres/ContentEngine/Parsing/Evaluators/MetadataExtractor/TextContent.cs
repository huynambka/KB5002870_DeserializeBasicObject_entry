using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class TextContent
{
	private StringBuilder sb;

	private string text;

	private CTextMetadataPool metadata;

	public char this[int index]
	{
		get
		{
			return sb[index];
		}
		set
		{
			sb[index] = value;
		}
	}

	public int Length => sb.Length;

	private static bool IsLegalXmlChar(int character)
	{
		if (character != 9 && character != 10 && character != 13 && (character < 32 || character > 55295) && (character < 57344 || character > 65533))
		{
			if (character >= 65536)
			{
				return character <= 1114111;
			}
			return false;
		}
		return true;
	}

	public static string FilterString(string input)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in input)
		{
			if (IsLegalXmlChar(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public TextContent()
	{
		sb = new StringBuilder();
		metadata = new CTextMetadataPool();
	}

	public void AddText(string input)
	{
		text = null;
		sb.Append(input);
	}

	public string GetText()
	{
		if (text == null)
		{
			text = sb.ToString();
		}
		return text;
	}

	public string GetText(int offset, int len)
	{
		return GetText().Substring(offset, len);
	}

	public void SetTextLength(int len)
	{
		sb.Length = len;
		text = null;
	}

	public int AddMetadata(TextMetadata textMetadata)
	{
		if (textMetadata.Offset < sb.Length)
		{
			return metadata.Add(textMetadata);
		}
		return -1;
	}

	public List<TextMetadata> GetMetadataArray(EMetadataType type)
	{
		return metadata.GetPool(type);
	}

	public IEnumerable<TextMetadata> GetMetadata(int offset, int length, EMetadataType type)
	{
		List<TextMetadata> pool = GetMetadataArray(type);
		foreach (TextMetadata k in pool)
		{
			if (k.Offset + k.Length <= offset)
			{
				if (k.Offset == offset && k.Length == 0)
				{
					yield return k;
				}
				continue;
			}
			if (k.Offset < offset + length)
			{
				yield return k;
				continue;
			}
			break;
		}
	}

	public TextMetadata GetMetadata(int index, EMetadataType type)
	{
		List<TextMetadata> metadataArray = GetMetadataArray(type);
		return metadataArray[index];
	}

	public TextMetadata GetItemAt(int offset, EMetadataType type)
	{
		int num = FindItemIndex(offset, type);
		if (num == -1)
		{
			return null;
		}
		return GetMetadata(num, type);
	}

	public int FindItemIndex(int offset, EMetadataType type)
	{
		List<TextMetadata> metadataArray = GetMetadataArray(type);
		int num = metadataArray.BinarySearch(new TextMetadata(offset, 0, type));
		if (num >= 0)
		{
			return num;
		}
		num = ~num;
		if (num == 0)
		{
			return -1;
		}
		num--;
		if (metadataArray[num].Offset + metadataArray[num].Length > offset)
		{
			return num;
		}
		return -1;
	}

	private void PoolToXML(XElement node, List<TextMetadata> metas)
	{
		node.Add(new XElement("fSorted", "false"));
		node.Add(new XElement("Count", metas.Count));
		for (int i = 0; i < metas.Count; i++)
		{
			XElement xElement = new XElement("MetaDataItem");
			xElement.SetAttributeValue("num", i);
			string content = string.Empty;
			switch (metas[i].MetadataType)
			{
			case EMetadataType.EFontSize:
				content = "eFontSize";
				break;
			case EMetadataType.EFontStyle:
				content = "eFontStyle";
				break;
			case EMetadataType.ELine:
				content = "eLine";
				break;
			case EMetadataType.EParagraph:
				content = "eParagraph";
				break;
			case EMetadataType.ETextAlignment:
				content = "eTextAlignment";
				break;
			case EMetadataType.EUnit:
				content = "eUnit";
				break;
			case EMetadataType.EWord:
				content = "eWord";
				break;
			}
			xElement.Add(new XElement("type", content));
			xElement.Add(new XElement("offset", metas[i].Offset));
			xElement.Add(new XElement("length", metas[i].Length));
			xElement.Add(new XElement("index", metas[i].Index));
			if (metas[i].Length > 0 && metas[i].Offset < text.Length)
			{
				int num = metas[i].Length;
				if (num + metas[i].Offset > text.Length)
				{
					num = text.Length - metas[i].Offset;
				}
				xElement.Add(new XElement("RefText", new XCData(FilterString(text.Substring(metas[i].Offset, num)))));
			}
			else
			{
				xElement.Add(new XElement("RefText"));
			}
			switch (metas[i].MetadataType)
			{
			case EMetadataType.EFontSize:
				xElement.Add(new XElement("fontsize", (metas[i] as FontSize).Size));
				break;
			case EMetadataType.EFontStyle:
				switch ((metas[i] as FontStyle).Style)
				{
				case EFontStyles.EStyleBold:
					xElement.Add(new XElement("fontstyle", "eStyleBold"));
					break;
				case EFontStyles.EStyleItalic:
					xElement.Add(new XElement("fontstyle", "eStyleItalic"));
					break;
				case EFontStyles.None:
					xElement.Add(new XElement("fontstyle", "eStyleNone"));
					break;
				case EFontStyles.EStyleRegular:
					xElement.Add(new XElement("fontstyle", "eStyleRegular"));
					break;
				}
				break;
			case EMetadataType.ETextAlignment:
				switch ((metas[i] as TextAlignment).Alignment)
				{
				case ETextAlignment.EAlignmentCenter:
					xElement.Add(new XElement("textalignment", "eAlignmentCenter"));
					break;
				case ETextAlignment.EAlignmentLeft:
					xElement.Add(new XElement("textalignment", "eAlignmentLeft"));
					break;
				case ETextAlignment.EAlignmentRight:
					xElement.Add(new XElement("textalignment", "eAlignmentRight"));
					break;
				case ETextAlignment.EAlignmentNone:
					xElement.Add(new XElement("textalignment", "eAlignmentNone"));
					break;
				}
				break;
			}
			node.Add(xElement);
		}
	}

	public XElement GetXml(string name)
	{
		XElement xElement = new XElement(name);
		xElement.Add(new XElement("Length", GetText().Length));
		xElement.Add(new XElement("Text", new XCData(FilterString(text))));
		XElement xElement2 = new XElement("textMetadataPool");
		XElement xElement3 = new XElement("WordPool");
		PoolToXML(xElement3, GetMetadataArray(EMetadataType.EWord));
		xElement2.Add(xElement3);
		XElement xElement4 = new XElement("LinePool");
		PoolToXML(xElement4, GetMetadataArray(EMetadataType.ELine));
		xElement2.Add(xElement4);
		XElement xElement5 = new XElement("UnitPool");
		PoolToXML(xElement5, GetMetadataArray(EMetadataType.EUnit));
		xElement2.Add(xElement5);
		XElement xElement6 = new XElement("FontSizePool");
		PoolToXML(xElement6, GetMetadataArray(EMetadataType.EFontSize));
		xElement2.Add(xElement6);
		XElement xElement7 = new XElement("FontStylePool");
		PoolToXML(xElement7, GetMetadataArray(EMetadataType.EFontStyle));
		xElement2.Add(xElement7);
		XElement xElement8 = new XElement("TextAlignmentPool");
		PoolToXML(xElement8, GetMetadataArray(EMetadataType.ETextAlignment));
		xElement2.Add(xElement8);
		XElement xElement9 = new XElement("ParagraphPool");
		PoolToXML(xElement9, GetMetadataArray(EMetadataType.EParagraph));
		xElement2.Add(xElement9);
		xElement.Add(xElement2);
		return xElement;
	}

	internal void Sort()
	{
		metadata.Sort();
	}
}
