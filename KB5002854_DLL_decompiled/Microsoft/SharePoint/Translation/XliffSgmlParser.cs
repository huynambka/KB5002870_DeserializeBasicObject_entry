using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Translation;

internal static class XliffSgmlParser
{
	private const string DivElementName = "div";

	private const string SpanElementName = "span";

	private const string ImgElementName = "img";

	private const string BrElementName = "br";

	private const string HrElementName = "hr";

	private const string ClassAttributeName = "class";

	private const string WPBoxClassName = "ms-rte-wpbox";

	private const string ReusableTextClassName = "ms-reusableTextView";

	private const string EmbedCodeClassName = "ms-rte-embedcode";

	private const string EmbedILClassName = "ms-rte-embedil";

	private static readonly List<string> translatableAttributes = new List<string> { "TITLE", "ALT", "ABBR", "ACCESSKEY", "PROMPT", "STANDBY" };

	internal static List<XliffTransUnitContent> ParseSgml(string content)
	{
		List<SgmlData> list = new List<SgmlData>();
		int id = 0;
		int currentIndex = 0;
		int num = content.IndexOf('<', currentIndex);
		checked
		{
			if (num == -1)
			{
				list.Add(new SgmlContent(content));
				currentIndex = content.Length;
			}
			else
			{
				do
				{
					if (num != currentIndex)
					{
						list.Add(new SgmlContent(content.Substring(currentIndex, num - currentIndex)));
					}
					list.Add(ParseNextElement(id++, content, num, out currentIndex));
					if (currentIndex != -1)
					{
						num = content.IndexOf('<', currentIndex);
						currentIndex++;
					}
					else
					{
						num = currentIndex;
					}
				}
				while (num != -1);
				if (num != currentIndex)
				{
					list.Add(new SgmlContent(content.Substring(currentIndex)));
				}
				MatchPairedTags(list);
			}
			return ConstructXliff(list, id);
		}
	}

	private static List<XliffTransUnitContent> ConstructXliff(List<SgmlData> parsedContent, int id)
	{
		int num = id;
		List<XliffTransUnitContent> list = new List<XliffTransUnitContent>();
		checked
		{
			for (int i = 0; i < parsedContent.Count; i++)
			{
				SgmlData sgmlData = parsedContent[i];
				switch (sgmlData.Type)
				{
				case TagType.Begin:
				{
					SgmlOpenTag sgmlOpenTag = sgmlData as SgmlOpenTag;
					XliffTransUnitContent specialCaseContent = null;
					i = MatchSpecialCases(parsedContent, sgmlOpenTag, i, out specialCaseContent);
					if (specialCaseContent != null)
					{
						list.Add(specialCaseContent);
					}
					else if (sgmlOpenTag.IsPaired)
					{
						list.Add(new XliffBeginPairedTag(sgmlOpenTag.Id, sgmlOpenTag.ToXliff(), sgmlOpenTag.AttributeStartPosition, sgmlOpenTag.AttributeLimPosition, sgmlOpenTag.Attributes.Values));
					}
					else
					{
						list.Add(new XliffPlaceholder(sgmlOpenTag.Id, sgmlOpenTag.ToXliff(), sgmlOpenTag.AttributeStartPosition, sgmlOpenTag.AttributeLimPosition, sgmlOpenTag.Attributes.Values));
					}
					break;
				}
				case TagType.End:
				{
					SgmlCloseTag sgmlCloseTag = sgmlData as SgmlCloseTag;
					if (sgmlCloseTag.IsPaired)
					{
						list.Add(new XliffEndPairedTag(sgmlCloseTag.Id, sgmlCloseTag.ToXliff(), sgmlCloseTag.AttributeStartPosition, sgmlCloseTag.AttributeLimPosition, sgmlCloseTag.Attributes.Values));
					}
					else
					{
						list.Add(new XliffPlaceholder(sgmlCloseTag.Id, sgmlCloseTag.ToXliff(), sgmlCloseTag.AttributeStartPosition, sgmlCloseTag.AttributeLimPosition, sgmlCloseTag.Attributes.Values));
					}
					break;
				}
				case TagType.Empty:
				{
					SgmlEmptyTag sgmlEmptyTag = sgmlData as SgmlEmptyTag;
					list.Add(new XliffPlaceholder(sgmlEmptyTag.Id, sgmlEmptyTag.ToXliff(), sgmlEmptyTag.AttributeStartPosition, sgmlEmptyTag.AttributeLimPosition, sgmlEmptyTag.Attributes.Values));
					break;
				}
				case TagType.None:
				{
					SgmlContent sgmlContent = sgmlData as SgmlContent;
					list.Add(new XliffTextContent(sgmlContent.Content));
					break;
				}
				case TagType.Asp:
				case TagType.AspComment:
				case TagType.AspDirective:
				case TagType.HtmlComment:
				{
					SgmlComment sgmlComment = sgmlData as SgmlComment;
					list.Add(new XliffPlaceholder(num++, sgmlComment.ToXliff()));
					break;
				}
				default:
					ULS.SendTraceTag(1954755u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: ConstructXliff: Invalid Tag Type. (Type: {0})", sgmlData.Type);
					break;
				}
			}
			return list;
		}
	}

	private static int MatchSpecialCases(List<SgmlData> parsedContent, SgmlOpenTag currentTag, int i, out XliffTransUnitContent specialCaseContent)
	{
		int num = i;
		num = MatchWebPart(parsedContent, currentTag, i, out specialCaseContent);
		if (specialCaseContent != null)
		{
			return num;
		}
		num = MatchReusableContent(parsedContent, currentTag, i, out specialCaseContent);
		if (specialCaseContent != null)
		{
			return num;
		}
		num = MatchEmbeddedScripts(parsedContent, currentTag, i, out specialCaseContent);
		if (specialCaseContent != null)
		{
			return num;
		}
		return i;
	}

	private static int GeneratePlaceholderForSpecialCase(List<SgmlData> parsedContent, SgmlOpenTag currentTag, int i, out XliffTransUnitContent specialCaseContent)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = i; j < parsedContent.Count; j = checked(j + 1))
		{
			SgmlData sgmlData = parsedContent[j];
			stringBuilder.Append(sgmlData.ToXliff());
			if (sgmlData.Type == TagType.End)
			{
				SgmlCloseTag sgmlCloseTag = sgmlData as SgmlCloseTag;
				if (sgmlCloseTag.Id == currentTag.Id)
				{
					specialCaseContent = new XliffPlaceholder(currentTag.Id, stringBuilder.ToString());
					return j;
				}
			}
		}
		ULS.SendTraceTag(1954756u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: SkipToAssociatedCloseTag: OpenTag  does not have an associated (same id) tag. (Name: {0}, Id: {1})", currentTag.Name, currentTag.Id);
		throw new InvalidOperationException();
	}

	private static int MatchWebPart(List<SgmlData> parsedContent, SgmlOpenTag currentTag, int i, out XliffTransUnitContent specialCaseContent)
	{
		if (string.Compare(currentTag.Name, "div", StringComparison.OrdinalIgnoreCase) == 0 && currentTag.IsPaired && currentTag.Attributes.ContainsKey("class") && currentTag.Attributes["class"].Value.Contains("ms-rte-wpbox"))
		{
			return GeneratePlaceholderForSpecialCase(parsedContent, currentTag, i, out specialCaseContent);
		}
		specialCaseContent = null;
		return i;
	}

	private static int MatchReusableContent(List<SgmlData> parsedContent, SgmlOpenTag currentTag, int i, out XliffTransUnitContent specialCaseContent)
	{
		if (string.Compare(currentTag.Name, "span", StringComparison.OrdinalIgnoreCase) == 0 && currentTag.IsPaired && currentTag.Attributes.ContainsKey("class") && currentTag.Attributes["class"].Value.Contains("ms-reusableTextView"))
		{
			return GeneratePlaceholderForSpecialCase(parsedContent, currentTag, i, out specialCaseContent);
		}
		specialCaseContent = null;
		return i;
	}

	private static int MatchEmbeddedScripts(List<SgmlData> parsedContent, SgmlOpenTag currentTag, int i, out XliffTransUnitContent specialCaseContent)
	{
		if (string.Compare(currentTag.Name, "div", StringComparison.OrdinalIgnoreCase) == 0 && currentTag.IsPaired && currentTag.Attributes.ContainsKey("class") && currentTag.Attributes["class"].Value.Contains("ms-rte-embedcode") && currentTag.Attributes["class"].Value.Contains("ms-rte-embedil"))
		{
			return GeneratePlaceholderForSpecialCase(parsedContent, currentTag, i, out specialCaseContent);
		}
		specialCaseContent = null;
		return i;
	}

	private static void MatchPairedTags(List<SgmlData> parsedContent)
	{
		Stack<SgmlOpenTag> stack = new Stack<SgmlOpenTag>();
		foreach (SgmlData item2 in parsedContent)
		{
			if (item2.Type == TagType.Begin)
			{
				SgmlOpenTag sgmlOpenTag = item2 as SgmlOpenTag;
				if (string.Compare(sgmlOpenTag.Name, "img", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(sgmlOpenTag.Name, "br", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(sgmlOpenTag.Name, "hr", StringComparison.OrdinalIgnoreCase) == 0)
				{
					continue;
				}
				stack.Push(sgmlOpenTag);
			}
			if (item2.Type != TagType.End || stack.Count <= 0)
			{
				continue;
			}
			SgmlCloseTag sgmlCloseTag = item2 as SgmlCloseTag;
			SgmlOpenTag sgmlOpenTag2 = stack.Pop();
			if (sgmlCloseTag.Name == sgmlOpenTag2.Name)
			{
				sgmlOpenTag2.AssociateCloseTag(sgmlCloseTag);
				ULS.SendTraceTag(1954757u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "XliffSgmlParser: MatchPairedTags: Found matching tag. (Name: {0}, Id: {1})", sgmlOpenTag2.Name, sgmlOpenTag2.Id);
				continue;
			}
			Stack<SgmlOpenTag> stack2 = new Stack<SgmlOpenTag>();
			stack2.Push(sgmlOpenTag2);
			while (stack.Count > 0)
			{
				SgmlOpenTag sgmlOpenTag3 = stack.Pop();
				if (sgmlCloseTag.Name == sgmlOpenTag3.Name)
				{
					sgmlOpenTag3.AssociateCloseTag(sgmlCloseTag);
					ULS.SendTraceTag(1954758u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "XliffSgmlParser: MatchPairedTags: Found matching non-XHTML tag. (Name: {0}, Id: {1})", sgmlOpenTag2.Name, sgmlOpenTag2.Id);
					break;
				}
				stack2.Push(sgmlOpenTag3);
			}
			while (stack2.Count > 0)
			{
				SgmlOpenTag item = stack2.Pop();
				stack.Push(item);
			}
		}
	}

	private static SgmlData ParseNextElement(int id, string content, int tagStartIndex, out int currentIndex)
	{
		SgmlData result = null;
		TagType tagType = TagType.None;
		int contentStart = -1;
		int contentEnd = -1;
		int nameStart = -1;
		int nameEnd = -1;
		int attributeStartPos = -1;
		string name = string.Empty;
		Dictionary<string, SgmlAttribute> attributes = new Dictionary<string, SgmlAttribute>();
		int num = FindEndOfTagAndName(content, tagStartIndex, out nameStart, out nameEnd);
		checked
		{
			if (num != -1 && num - tagStartIndex > 1)
			{
				ParseContent(content, tagStartIndex, num, out tagType, out contentStart, out contentEnd);
				if (IsContentTagType(tagType))
				{
					if (contentStart == -1 || contentEnd == -1 || nameStart == -1 || nameEnd == -1)
					{
						ULS.SendTraceTag(2229258u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: ParseNextElement: Invalid HTML content, skipping parsing on further content. (Content start index: {0},  Name start index: {1})", contentStart, nameStart);
						result = new SgmlContent(content.Substring(tagStartIndex));
						currentIndex = num;
						return result;
					}
					name = ParseName(content, nameStart, nameEnd, contentEnd, out attributeStartPos);
					attributes = ParseAttributes(content, attributeStartPos, contentStart, contentEnd);
				}
				string text = content.Substring(tagStartIndex, num - tagStartIndex + 1);
				switch (tagType)
				{
				case TagType.Begin:
					result = new SgmlOpenTag(id, text, name, attributeStartPos - tagStartIndex, contentEnd - tagStartIndex + 1, attributes);
					break;
				case TagType.End:
					result = new SgmlCloseTag(id, text, name, attributeStartPos - tagStartIndex, contentEnd - tagStartIndex + 1, attributes);
					break;
				case TagType.Empty:
					result = new SgmlEmptyTag(id, text, name, attributeStartPos - tagStartIndex, contentEnd - tagStartIndex + 1, attributes);
					break;
				case TagType.Asp:
				case TagType.AspComment:
				case TagType.AspDirective:
				case TagType.HtmlComment:
				{
					string content2 = content.Substring(tagStartIndex, num - tagStartIndex + 1);
					result = new SgmlComment(content2);
					break;
				}
				default:
					ULS.SendTraceTag(1954759u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: ParseNextElement: Invalid tag type. (Content: {0})", text);
					break;
				}
				currentIndex = num;
				return result;
			}
			ULS.SendTraceTag(2229257u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: ParseNextElement: Invalid HTML content, skipping parsing on further content. (Tag start index: {0})", tagStartIndex);
			result = new SgmlContent(content.Substring(tagStartIndex));
			currentIndex = num;
			return result;
		}
	}

	private static bool IsContentTagType(TagType type)
	{
		switch (type)
		{
		case TagType.None:
		case TagType.Begin:
		case TagType.Empty:
		case TagType.End:
			return true;
		case TagType.Asp:
		case TagType.AspComment:
		case TagType.AspDirective:
		case TagType.HtmlComment:
			return false;
		default:
			ULS.SendTraceTag(2229259u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: IsContentTagType: Invalid tag type.");
			return false;
		}
	}

	private static void ParseContent(string content, int tagStartIndex, int tagEndIndex, out TagType tagType, out int contentStart, out int contentEnd)
	{
		checked
		{
			int num = tagEndIndex - tagStartIndex + 1;
			contentStart = tagStartIndex + 1;
			contentEnd = tagEndIndex - 1;
			tagType = TagType.Begin;
			if (content[tagStartIndex] == '<' && content[tagEndIndex] == '>' && num > 2)
			{
				switch (content[contentStart])
				{
				case '!':
					if (num >= 7 && content[contentStart + 1] == '-' && content[contentStart + 2] == '-' && content[contentEnd] == '-' && content[contentEnd - 1] == '-')
					{
						contentStart += 3;
						contentEnd -= 2;
						tagType = TagType.HtmlComment;
					}
					else
					{
						contentStart += 8;
						contentEnd--;
						tagType = TagType.HtmlComment;
					}
					break;
				case '%':
				{
					if (num < 4 || content[contentEnd] != '%')
					{
						break;
					}
					tagType = TagType.Asp;
					contentStart++;
					contentEnd--;
					char c = content[contentStart];
					if (c != '-')
					{
						if (c == '@')
						{
							tagType = TagType.AspDirective;
							break;
						}
						while (char.IsWhiteSpace(content[contentStart]) && contentStart < contentEnd)
						{
							contentStart++;
						}
						if (content[contentStart] == '@')
						{
							tagType = TagType.AspDirective;
						}
					}
					else if (num >= 8 && content[contentStart + 1] == '-' && content[contentEnd] == '-' && content[contentEnd - 1] == '-')
					{
						contentStart += 2;
						contentEnd -= 2;
						tagType = TagType.AspComment;
					}
					break;
				}
				case '/':
					tagType = TagType.End;
					contentStart++;
					break;
				default:
					if (content[contentEnd] == '/')
					{
						tagType = TagType.Empty;
						contentEnd--;
					}
					break;
				}
			}
			if (contentStart > contentEnd)
			{
				tagStartIndex = (tagEndIndex = (contentStart = (contentEnd = -1)));
			}
		}
	}

	private static bool CheckForCommentBlock(string content, int len, int startPos, int i, out int commentEndIndex)
	{
		bool result = false;
		commentEndIndex = -1;
		checked
		{
			if (len - startPos > 8 && content[startPos + 1] == '%' && content[startPos + 2] == '-' && content[startPos + 3] == '-')
			{
				i = startPos + 4;
				result = true;
				while (i < len - 3)
				{
					if (content[i] == '-' && content[i + 1] == '-' && content[i + 2] == '%' && content[i + 3] == '>')
					{
						commentEndIndex = i + 3;
						break;
					}
					i++;
				}
			}
			if (len - startPos > 7 && content[startPos + 1] == '!' && content[startPos + 2] == '-' && content[startPos + 3] == '-')
			{
				i = startPos + 4;
				result = true;
				while (i < len - 2)
				{
					if (content[i] == '-' && content[i + 1] == '-' && content[i + 2] == '>')
					{
						commentEndIndex = i + 2;
					}
					i++;
				}
			}
			return result;
		}
	}

	private static int FindEndOfTagAndName(string content, int startPos, out int nameStart, out int nameEnd)
	{
		checked
		{
			int num = startPos + 1;
			int length = content.Length;
			nameStart = -1;
			nameEnd = -1;
			int commentEndIndex = -1;
			if (CheckForCommentBlock(content, length, startPos, num, out commentEndIndex))
			{
				nameStart = startPos;
				nameEnd = startPos;
				if (commentEndIndex == -1)
				{
					return length - 1;
				}
				return commentEndIndex;
			}
			num = FindEndOfTagAndNameCore(content, num, length, out nameStart, out nameEnd);
			if (nameStart > -1 && nameEnd == -1)
			{
				nameEnd = num - 1;
			}
			if (num >= length)
			{
				return -1;
			}
			return num;
		}
	}

	private static int FindEndOfTagAndNameCore(string content, int startPos, int len, out int nameStart, out int nameEnd)
	{
		int i = startPos;
		char c = '\0';
		bool flag = false;
		nameStart = -1;
		nameEnd = -1;
		checked
		{
			for (; i < len; i++)
			{
				char c2 = content[i];
				if (c == '\0' && c2 == '>')
				{
					break;
				}
				if (c == '\0' && (c2 == '"' || c2 == '\''))
				{
					c = c2;
				}
				else if (c2 == c)
				{
					c = '\0';
				}
				else
				{
					if (c != 0 || flag || (nameStart != -1 && nameEnd != -1))
					{
						continue;
					}
					bool flag2 = IsValidTagNameChar(c2);
					if (!flag2 && nameStart == -1 && c2 != '%' && c2 != '@' && c2 != '/' && !char.IsWhiteSpace(c2))
					{
						flag = true;
					}
					else if (nameStart == -1 && flag2)
					{
						nameStart = i;
					}
					else if (nameStart > -1 && nameEnd == -1 && !flag2)
					{
						if (char.IsWhiteSpace(c2) || c2 == '/')
						{
							nameEnd = i - 1;
							continue;
						}
						flag = true;
						nameStart = (nameEnd = -1);
					}
				}
			}
			return i;
		}
	}

	private static bool IsValidTagNameChar(char ch)
	{
		if (!char.IsLetterOrDigit(ch) && ch != ':' && ch != '.')
		{
			return ch == '_';
		}
		return true;
	}

	private static string ParseName(string content, int nameStart, int nameEnd, int contentEnd, out int attributeStartPos)
	{
		checked
		{
			if (nameEnd + 1 >= contentEnd)
			{
				attributeStartPos = contentEnd + 1;
			}
			else
			{
				attributeStartPos = nameEnd + 1;
			}
			return content.Substring(nameStart, nameEnd - nameStart + 1);
		}
	}

	private static Dictionary<string, SgmlAttribute> ParseAttributes(string content, int attributeStartIndex, int contentStart, int contentEnd)
	{
		Dictionary<string, SgmlAttribute> dictionary = new Dictionary<string, SgmlAttribute>();
		if (attributeStartIndex > contentEnd)
		{
			return dictionary;
		}
		int num = attributeStartIndex;
		int num2 = attributeStartIndex;
		checked
		{
			while (num > contentStart && num <= contentEnd)
			{
				bool flag = false;
				string empty = string.Empty;
				int num3 = -1;
				if (num == num2)
				{
					num = SkipWhiteSpace(content, num + 1, contentEnd);
				}
				int num4 = FindEndOfAttribute(content, num, contentEnd);
				if (num4 == -1)
				{
					return new Dictionary<string, SgmlAttribute>();
				}
				string text = content.Substring(num, num4 - num + 1).Trim();
				num = SkipWhiteSpace(content, num4 + 1, contentEnd);
				string text2;
				if (num != -1 && content[num] == '=')
				{
					num3 = num + 1 - num2;
					num = SkipWhiteSpace(content, num + 1, contentEnd);
					if (num == -1)
					{
						return new Dictionary<string, SgmlAttribute>();
					}
					num4 = FindEndOfToken(content, num, contentEnd);
					text2 = content.Substring(num, num4 - num + 1);
					int length = text2.Length;
					if ((length >= 2 && text2[0] == '"' && text2[length - 1] == '"') || (text2[0] == '\'' && text2[length - 1] == '\''))
					{
						text2 = text2.Substring(1, length - 2);
					}
					int length2 = num4 - num2 + 1;
					empty = content.Substring(num2, length2);
					num2 = num4 + 1;
					num = SkipWhiteSpace(content, num2, contentEnd);
					flag = translatableAttributes.Contains(text.ToUpperInvariant());
				}
				else
				{
					text2 = string.Empty;
					num3 = text.Length - 1;
					int length2 = num4 - num2 + 1;
					empty = content.Substring(num2, length2);
					num2 = num4 + 1;
					num = SkipWhiteSpace(content, num2, contentEnd);
					flag = false;
				}
				SgmlAttribute value = new SgmlAttribute(empty, text, text2, flag, num3);
				if (!dictionary.ContainsKey(text))
				{
					dictionary.Add(text, value);
					continue;
				}
				ULS.SendTraceTag(1954760u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "XliffSgmlParser: ParseAttributes: Duplicate attribute. (Attribute: {0}, Previous value: {1}, Parsed Value: {2})", text, dictionary[text].Value, text2);
				dictionary.Add(text + num, value);
			}
			return dictionary;
		}
	}

	private static int FindEndOfToken(string content, int startPos, int contentEnd)
	{
		checked
		{
			int i = startPos + 1;
			char c = '\0';
			char c2 = content[startPos];
			if (c2 == '"' || c2 == '\'')
			{
				c = c2;
			}
			for (; i <= contentEnd; i++)
			{
				c2 = content[i];
				if (c == '\0' && (char.IsWhiteSpace(c2) || c2 == '/'))
				{
					i--;
					break;
				}
				if (c2 == c)
				{
					break;
				}
			}
			if (c != 0 && i > contentEnd)
			{
				ULS.SendTraceTag(1954761u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffSgmlParser: FindEndOfToken: Unterminated token. (Start Position: {0}, Content: {1})", startPos, content);
			}
			if (i > contentEnd)
			{
				return contentEnd;
			}
			return i;
		}
	}

	private static int SkipWhiteSpace(string content, int pos, int contentEnd)
	{
		int i;
		for (i = pos; i <= contentEnd && char.IsWhiteSpace(content[i]); i = checked(i + 1))
		{
		}
		if (i > contentEnd)
		{
			return -1;
		}
		return i;
	}

	private static bool IsValidAttributeChar(char ch)
	{
		if (!char.IsLetterOrDigit(ch) && ch != '-' && ch != '_')
		{
			return ch == ':';
		}
		return true;
	}

	private static int FindEndOfAttribute(string content, int startPos, int contentEnd)
	{
		int i = startPos;
		if (!IsValidAttributeChar(content[i]))
		{
			return -1;
		}
		checked
		{
			for (; i <= contentEnd; i++)
			{
				char c = content[i];
				if (!IsValidAttributeChar(c))
				{
					if (char.IsWhiteSpace(c) || c == '/' || c == '=')
					{
						return i - 1;
					}
					return -1;
				}
			}
			return contentEnd;
		}
	}
}
