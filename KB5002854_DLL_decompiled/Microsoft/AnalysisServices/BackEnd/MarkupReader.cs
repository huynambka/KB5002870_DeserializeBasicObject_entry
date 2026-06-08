using System;
using System.Text;
using System.Web;

namespace Microsoft.AnalysisServices.BackEnd;

internal class MarkupReader
{
	internal string text;

	private int length;

	private int position;

	private MarkupTag previouslyReadNode;

	private MarkupTag currentNode;

	public MarkupTag Current => currentNode;

	public MarkupReader(string text, int startPosition)
	{
		this.text = text;
		length = text.Length;
		position = startPosition;
	}

	public MarkupTag ReadNext()
	{
		currentNode = ReadNextInternal();
		return currentNode;
	}

	public void Rewind()
	{
		position = 0;
	}

	private MarkupTag ReadNextInternal()
	{
		int num = -1;
		if (previouslyReadNode != null)
		{
			currentNode = previouslyReadNode;
			previouslyReadNode = null;
			return currentNode;
		}
		while (position < length - 1)
		{
			int endText = position;
			char c = text[position];
			if (c == '<')
			{
				if (text[position + 1] == '/')
				{
					ElementCloseTag elementCloseTag = ParseClosingTag();
					if (elementCloseTag != null)
					{
						if (num != -1)
						{
							TextNode textNode = CheckForMissingText(num, endText, elementCloseTag);
							if (textNode != null)
							{
								return textNode;
							}
						}
						return elementCloseTag;
					}
					if (num == -1)
					{
						num = position;
					}
				}
				else
				{
					if (text[position + 1] == '!')
					{
						MarkupTag markupTag = null;
						markupTag = ((position + 3 < length && text[position + 2] == '-' && text[position + 3] == '-') ? ParseComment() : ((position + 8 < length && text[position + 2] == '[' && text[position + 3] == 'C' && text[position + 4] == 'D' && text[position + 5] == 'A' && text[position + 6] == 'T' && text[position + 7] == 'A' && text[position + 8] == '[') ? ParseCData() : ((position + 4 >= length || text[position + 2] != '[' || text[position + 3] != 'i' || text[position + 4] != 'f') ? ((MarkupTag)ParseDocumentType()) : ((MarkupTag)ParseIf()))));
						if (markupTag == null && num == -1)
						{
							num = position;
							break;
						}
						if (num != -1)
						{
							TextNode textNode2 = CheckForMissingText(num, endText, markupTag);
							if (textNode2 != null)
							{
								return textNode2;
							}
						}
						return markupTag;
					}
					if (text[position + 1] == '?')
					{
						ProcessingInstruction processingInstruction = ParseProcessingInstruction();
						if (processingInstruction != null)
						{
							if (num != -1)
							{
								TextNode textNode3 = CheckForMissingText(num, endText, processingInstruction);
								if (textNode3 != null)
								{
									return textNode3;
								}
							}
							return processingInstruction;
						}
						if (num == -1)
						{
							num = position;
						}
					}
					else
					{
						Element element = ParseStartTag();
						if (element != null)
						{
							if (num != -1)
							{
								TextNode textNode4 = CheckForMissingText(num, endText, element);
								if (textNode4 != null)
								{
									return textNode4;
								}
							}
							return element;
						}
						if (num == -1)
						{
							num = position;
						}
					}
				}
			}
			else if (num == -1)
			{
				num = position;
			}
			position++;
		}
		if (num != -1)
		{
			TextNode textNode5 = CheckForMissingText(num, length, null);
			if (textNode5 != null)
			{
				return textNode5;
			}
		}
		return null;
	}

	private CDataElement ParseCData()
	{
		int num = position;
		int i;
		for (i = position + 9; i < length - 2; i++)
		{
			char c = text[i];
			if (c == ']' && text[i + 1] == ']' && text[i + 2] == '>')
			{
				break;
			}
		}
		int num2 = i - num + 3;
		int num3 = length - num - 1;
		if (num2 > num3)
		{
			num2 = num3;
		}
		position = i + 3;
		CDataElement cDataElement = new CDataElement();
		cDataElement.SetName(null, "<![CDATA[");
		cDataElement.SetPosition(num, num + num2);
		return cDataElement;
	}

	private void EnsurePreviouslyReadNodeIsNotSet()
	{
		if (previouslyReadNode != null)
		{
			position = previouslyReadNode.StartPosition;
			previouslyReadNode = null;
		}
	}

	public MarkupTag BackTrackTo(MarkupTag tag)
	{
		EnsurePreviouslyReadNodeIsNotSet();
		position = tag.StartPosition;
		return ReadNext();
	}

	private void SkipWhiteSpaces(ref int index)
	{
		while (index < length && char.IsWhiteSpace(text[index]))
		{
			index++;
		}
	}

	private Comment ParseComment()
	{
		int num = position;
		int i;
		for (i = position + 4; i < length - 2; i++)
		{
			char c = text[i];
			if (c == '-' && text[i + 1] == '-' && text[i + 2] == '>')
			{
				break;
			}
		}
		int num2 = i - num + 3;
		int num3 = length - num - 1;
		if (num2 > num3)
		{
			num2 = num3;
		}
		text.Substring(num, num2);
		position = i + 3;
		Comment comment = new Comment();
		comment.SetName(null, "#Comment");
		comment.SetPosition(num, num + num2);
		return comment;
	}

	private Comment ParseIf()
	{
		int num = position;
		int i;
		for (i = position + 5; i < length - 8 && (text[i] != '!' || text[i + 1] != '[' || text[i + 2] != 'e' || text[i + 3] != 'n' || text[i + 4] != 'd' || text[i + 5] != 'i' || text[i + 6] != 'f' || text[i + 7] != ']' || text[i + 8] != '>'); i++)
		{
		}
		int num2 = i - num + 9;
		int num3 = length - num - 1;
		if (num2 > num3)
		{
			num2 = num3;
		}
		text.Substring(num, num2);
		position = i + 9;
		Comment comment = new Comment();
		comment.SetName(null, "#if");
		comment.SetPosition(num, num + num2);
		return comment;
	}

	private ElementCloseTag ParseClosingTag()
	{
		int startPosition = position;
		string prefix = null;
		string localName = null;
		int nameEnds = position + 2;
		if (!ParseName(ref nameEnds, out prefix, out localName))
		{
			return null;
		}
		SkipWhiteSpaces(ref nameEnds);
		if (length <= nameEnds)
		{
			return null;
		}
		char c = text[nameEnds];
		if (c != '>')
		{
			return null;
		}
		position = nameEnds + 1;
		ElementCloseTag elementCloseTag = new ElementCloseTag();
		elementCloseTag.SetName(prefix, localName);
		elementCloseTag.SetPosition(startPosition, nameEnds);
		return elementCloseTag;
	}

	private Element ParseStartTag()
	{
		int startPosition = position;
		string prefix = null;
		string localName = null;
		int nameEnds = position + 1;
		if (!ParseName(ref nameEnds, out prefix, out localName))
		{
			return null;
		}
		Element element = new Element();
		element.SetName(prefix, localName);
		char c = text[nameEnds];
		if (c != '>')
		{
			if (!ParseAttributes(ref nameEnds, element.Attributes))
			{
				return null;
			}
			c = text[nameEnds];
			if (c == '/')
			{
				element.SetIsInlineClosed(value: true);
				nameEnds++;
				if (nameEnds >= length)
				{
					return null;
				}
				c = text[nameEnds];
			}
		}
		if (c != '>')
		{
			return null;
		}
		element.SetElementPosition(startPosition, nameEnds, nameEnds, nameEnds);
		position = nameEnds + 1;
		return element;
	}

	private DocumentType ParseDocumentType()
	{
		int startPosition = position;
		string prefix = null;
		string localName = null;
		int i = position + 2;
		if (!ParseName(ref i, out prefix, out localName))
		{
			return null;
		}
		if (string.Compare(localName, "DOCTYPE", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return null;
		}
		if (i == length)
		{
			return null;
		}
		DocumentType documentType = new DocumentType();
		documentType.SetName(prefix, localName);
		SkipWhiteSpaces(ref i);
		int startPosition2 = i;
		if (!ParseName(ref i, out prefix, out localName))
		{
			return null;
		}
		Attribute attribute = new Attribute(prefix, localName, null);
		attribute.SetPosition(startPosition2, i - 1);
		documentType.Attributes.Add(attribute);
		SkipWhiteSpaces(ref i);
		char c = text[i];
		for (; i < length; i++)
		{
			c = text[i];
			switch (c)
			{
			case '"':
			case '\'':
				startPosition2 = i;
				for (i++; i < length; i++)
				{
					if (text[i] == c)
					{
						attribute = new Attribute(null, HttpUtility.HtmlDecode(text.Substring(startPosition2, i - startPosition2 + 1)), null);
						attribute.SetPosition(startPosition2, i);
						documentType.Attributes.Add(attribute);
						break;
					}
				}
				continue;
			default:
				continue;
			case '>':
				break;
			}
			break;
		}
		if (c != '>')
		{
			return null;
		}
		position = i + 1;
		documentType.SetPosition(startPosition, i);
		return documentType;
	}

	private ProcessingInstruction ParseProcessingInstruction()
	{
		int startPosition = position;
		string prefix = null;
		string localName = null;
		int nameEnds = position + 2;
		if (!ParseName(ref nameEnds, out prefix, out localName))
		{
			return null;
		}
		ProcessingInstruction processingInstruction = new ProcessingInstruction();
		processingInstruction.SetName(prefix, localName);
		if (!ParseAttributes(ref nameEnds, processingInstruction.Attributes))
		{
			return null;
		}
		char c = text[nameEnds];
		if (c == '?')
		{
			nameEnds++;
			if (nameEnds >= length)
			{
				return null;
			}
			c = text[nameEnds];
		}
		if (c != '>')
		{
			return null;
		}
		position = nameEnds + 1;
		processingInstruction.SetPosition(startPosition, nameEnds);
		return processingInstruction;
	}

	private bool ParseName(ref int nameEnds, out string prefix, out string localName)
	{
		localName = null;
		int num = nameEnds;
		prefix = null;
		if (nameEnds >= length)
		{
			return false;
		}
		char c = text[nameEnds];
		if (char.IsLetter(c) || c == '_' || c == ':')
		{
			while (true)
			{
				nameEnds++;
				if (nameEnds >= length)
				{
					break;
				}
				c = text[nameEnds];
				if (char.IsLetterOrDigit(c))
				{
					continue;
				}
				switch (c)
				{
				case '-':
				case '.':
				case '_':
					break;
				case ':':
					if (prefix == null)
					{
						prefix = text.Substring(num, nameEnds - num);
						num = nameEnds + 1;
						break;
					}
					return false;
				default:
					if (!char.IsWhiteSpace(c) && c != '>')
					{
						return false;
					}
					localName = text.Substring(num, nameEnds - num);
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private bool ParseAttributes(ref int nameEnds, AttributeCollection attributes)
	{
		nameEnds--;
		while (true)
		{
			nameEnds++;
			if (nameEnds >= length)
			{
				return false;
			}
			char c = this.text[nameEnds];
			if (char.IsWhiteSpace(c))
			{
				continue;
			}
			switch (c)
			{
			case '<':
				return false;
			default:
				if (char.IsLetterOrDigit(c) || c == '_' || c == ':')
				{
					int num = nameEnds;
					int startPosition = num;
					string text = null;
					string text2 = null;
					while (true)
					{
						nameEnds++;
						if (nameEnds >= length)
						{
							return false;
						}
						c = this.text[nameEnds];
						if (char.IsLetterOrDigit(c))
						{
							continue;
						}
						switch (c)
						{
						case '-':
						case '.':
						case '_':
							continue;
						case ':':
							if (text2 == null)
							{
								text2 = this.text.Substring(num, nameEnds - num);
								num = nameEnds + 1;
								continue;
							}
							return false;
						}
						break;
					}
					if (char.IsWhiteSpace(c) || c == '>' || c == '/' || c == '=')
					{
						text = this.text.Substring(num, nameEnds - num);
						string s = null;
						nameEnds--;
						do
						{
							nameEnds++;
							if (nameEnds >= length)
							{
								return false;
							}
							c = this.text[nameEnds];
						}
						while (char.IsWhiteSpace(c));
						switch (c)
						{
						case '<':
							return false;
						case '=':
						{
							num = nameEnds + 1;
							bool flag = false;
							while (true)
							{
								nameEnds++;
								if (nameEnds >= length)
								{
									return false;
								}
								c = this.text[nameEnds];
								if (char.IsWhiteSpace(c) || c == '/' || c == '>')
								{
									if (!flag)
									{
										num = nameEnds + 1;
									}
									else if (c != '/' || nameEnds + 1 >= length || (this.text[nameEnds + 1] != '/' && !char.IsLetterOrDigit(this.text[nameEnds + 1])))
									{
										s = this.text.Substring(num, nameEnds - num);
										break;
									}
									continue;
								}
								if (c == '"' || c == '\'')
								{
									num++;
									while (nameEnds < length)
									{
										nameEnds++;
										if (nameEnds >= length)
										{
											return false;
										}
										if (this.text[nameEnds] == c)
										{
											break;
										}
									}
									if (nameEnds - num < 0)
									{
										break;
									}
									s = this.text.Substring(num, nameEnds - num);
									nameEnds++;
									if (nameEnds >= length)
									{
										return false;
									}
									c = this.text[nameEnds];
									break;
								}
								flag = true;
							}
							break;
						}
						default:
							nameEnds--;
							c = this.text[nameEnds];
							break;
						case '/':
						case '>':
							break;
						}
						Attribute attribute = new Attribute(text2, text, HttpUtility.HtmlDecode(s));
						attribute.SetPosition(startPosition, nameEnds - 1);
						attributes.Add(attribute);
						break;
					}
					return false;
				}
				return false;
			case '/':
			case '>':
			case '?':
				break;
			}
			if (!char.IsWhiteSpace(c))
			{
				break;
			}
		}
		return true;
	}

	private TextNode CheckForMissingText(int startText, int endText, MarkupTag nextNode)
	{
		for (int i = startText; i < endText; i++)
		{
			char c = text[i];
			if (!char.IsWhiteSpace(c))
			{
				TextNode textNode = new TextNode();
				textNode.SetPosition(startText, endText - 1);
				startText = -1;
				previouslyReadNode = nextNode;
				return textNode;
			}
		}
		return null;
	}

	public string GetInnerText()
	{
		EnsurePreviouslyReadNodeIsNotSet();
		int num = position;
		if (!(currentNode is Element element))
		{
			throw new InvalidOperationException();
		}
		_ = element.Name;
		int num2 = 1;
		StringBuilder stringBuilder = new StringBuilder();
		MarkupTag markupTag = ReadNext();
		while (markupTag != null && num2 > 0)
		{
			if (markupTag.Type == MarkupTagType.Text)
			{
				stringBuilder.Append(NormalizeString(markupTag.GetText(text)));
			}
			else if (markupTag.Type == MarkupTagType.Element && string.Equals(markupTag.Name, element.Name, StringComparison.OrdinalIgnoreCase))
			{
				if (!((Element)markupTag).IsInlineClosed)
				{
					num2++;
				}
			}
			else if (markupTag.Type == MarkupTagType.CloseTag && string.Equals(markupTag.Name, element.Name, StringComparison.OrdinalIgnoreCase))
			{
				num2--;
			}
			markupTag = ReadNext();
		}
		EnsurePreviouslyReadNodeIsNotSet();
		position = num;
		currentNode = element;
		return stringBuilder.ToString();
	}

	internal static string NormalizeString(string text)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (char c in text)
		{
			if (char.IsWhiteSpace(c))
			{
				flag = true;
				continue;
			}
			if (flag && stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			flag = false;
			stringBuilder.Append(c);
		}
		return HttpUtility.HtmlDecode(stringBuilder.ToString());
	}
}
