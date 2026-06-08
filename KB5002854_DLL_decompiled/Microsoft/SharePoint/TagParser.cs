using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal class TagParser
{
	public enum TagType
	{
		None,
		Begin,
		Empty,
		End,
		Asp,
		AspComment,
		AspDirective,
		HtmlComment
	}

	private const int MaxLessThenCount = 100;

	private string _pageContent;

	private bool _ownContent;

	private int _tagStart = -1;

	private int _tagEnd = -1;

	private int _contentStart = -1;

	private int _contentEnd = -1;

	private int _nameStart = -1;

	private int _nameEnd = -1;

	private TagType _type;

	private bool _containsRunAt;

	private bool _ignoreDupAttrs;

	private bool _containsDuplicateAttributes;

	private string _tagName;

	private IDictionary _attributes;

	private int _attributeStartPos = -1;

	private bool _shouldEnforceMaxLessThan = true;

	private TagParser _matchingTag;

	public string TagText
	{
		get
		{
			switch (_type)
			{
			case TagType.None:
				return "";
			case TagType.Asp:
			case TagType.AspDirective:
				return "<%" + Tag + "%>";
			case TagType.AspComment:
				return "<%--" + Tag + "--%>";
			case TagType.HtmlComment:
				return "<!--" + Tag + "-->";
			case TagType.End:
				return "</" + Tag + ">";
			case TagType.Empty:
				return "<" + Tag + "/>";
			case TagType.Begin:
				return "<" + Tag + ">";
			default:
				return null;
			}
		}
	}

	public string BeginTagText
	{
		get
		{
			if (!IsEmpty)
			{
				throw new InvalidOperationException();
			}
			return "<" + Tag + ">";
		}
	}

	public string EndTagText
	{
		get
		{
			if (IsAspComment || IsAsp || IsEndTag)
			{
				throw new InvalidOperationException();
			}
			return "</" + Name + ">";
		}
	}

	public bool IsValidTag => _pageContent != null;

	private string Tag => _pageContent.Substring(_contentStart, _contentEnd - _contentStart + 1);

	public TagParser MatchingTag
	{
		get
		{
			return _matchingTag;
		}
		set
		{
			if (_matchingTag != null)
			{
				throw new InvalidOperationException();
			}
			if (value != null)
			{
				_matchingTag = value;
			}
		}
	}

	public string InnerHtml
	{
		get
		{
			if (IsEmpty)
			{
				return string.Empty;
			}
			TagParser tagParser;
			TagParser tagParser2;
			if (IsEndTag)
			{
				tagParser = MatchingTag;
				tagParser2 = this;
			}
			else
			{
				tagParser = this;
				tagParser2 = MatchingTag;
			}
			return _pageContent.Substring(tagParser.EndPos + 1, tagParser2.StartPos - tagParser.EndPos - 1);
		}
	}

	public string OuterHtml
	{
		get
		{
			if (IsEmpty)
			{
				return TagText;
			}
			TagParser tagParser;
			TagParser tagParser2;
			if (IsEndTag)
			{
				tagParser = MatchingTag;
				tagParser2 = this;
			}
			else
			{
				tagParser = this;
				tagParser2 = MatchingTag;
			}
			return _pageContent.Substring(tagParser.StartPos, tagParser2.EndPos - tagParser.StartPos + 1);
		}
	}

	public bool IsAsp
	{
		get
		{
			if (_type != TagType.Asp && _type != TagType.AspComment)
			{
				return _type == TagType.AspDirective;
			}
			return true;
		}
	}

	public bool IsHtmlComment => _type == TagType.HtmlComment;

	public bool IsAspComment => _type == TagType.AspComment;

	public bool IsServerInclude
	{
		get
		{
			if (IsHtmlComment && _pageContent[_contentStart] == '#' && _contentEnd - _contentStart >= 7)
			{
				return string.Compare("include", 0, _pageContent, _contentStart + 1, 7, ignoreCase: true) == 0;
			}
			return false;
		}
	}

	public bool ContainsRunAt => _containsRunAt;

	public bool IsEmpty => _type == TagType.Empty;

	public bool IsEndTag => _type == TagType.End;

	public TagType Type => _type;

	public int StartPos => _tagStart;

	public int EndPos => _tagEnd;

	public bool IsDirective => _type == TagType.AspDirective;

	public string Name
	{
		get
		{
			if (_tagName == null && _nameStart > -1 && _nameEnd > -1)
			{
				_tagName = _pageContent.Substring(_nameStart, _nameEnd - _nameStart + 1);
			}
			return _tagName;
		}
	}

	private int NameLength
	{
		get
		{
			if (_nameStart == -1 && _nameEnd == -1)
			{
				return -1;
			}
			return _nameEnd - _nameStart + 1;
		}
	}

	public IDictionary Attributes => _attributes;

	public bool ContainsDuplicateAttributes => _containsDuplicateAttributes;

	public TagParser(string s, int tagStartPos)
		: this(s, tagStartPos, ignoreDuplicateAttrs: false, shouldEnforceMaxLessThan: false)
	{
	}

	public TagParser(string s, int tagStartPos, bool ignoreDuplicateAttrs, bool shouldEnforceMaxLessThan)
	{
		_ignoreDupAttrs = ignoreDuplicateAttrs;
		_shouldEnforceMaxLessThan = shouldEnforceMaxLessThan;
		if (s[tagStartPos] == '<')
		{
			_tagEnd = FindEndOfTag(s, tagStartPos);
			if (_tagEnd != -1 && _tagEnd - tagStartPos > 1)
			{
				_pageContent = s;
				_tagStart = tagStartPos;
				Init();
			}
		}
	}

	public TagParser(string s, int tagStartPos, bool ignoreDuplicateAttrs)
		: this(s, tagStartPos, ignoreDuplicateAttrs, shouldEnforceMaxLessThan: false)
	{
	}

	private void Init()
	{
		bool flag = false;
		int num = _tagEnd - _tagStart + 1;
		_contentStart = _tagStart + 1;
		_contentEnd = _tagEnd - 1;
		_type = TagType.Begin;
		if (_pageContent[_tagStart] == '<' && _pageContent[_tagEnd] == '>' && num > 2)
		{
			switch (_pageContent[_contentStart])
			{
			case '!':
				if (num >= 7 && _pageContent[_contentStart + 1] == '-' && _pageContent[_contentStart + 2] == '-' && _pageContent[_contentEnd] == '-' && _pageContent[_contentEnd - 1] == '-')
				{
					_contentStart += 3;
					_contentEnd -= 2;
					_type = TagType.HtmlComment;
					flag = true;
				}
				break;
			case '%':
			{
				if (num < 4 || _pageContent[_contentEnd] != '%')
				{
					break;
				}
				_type = TagType.Asp;
				_contentStart++;
				_contentEnd--;
				char c = _pageContent[_contentStart];
				if (c != '-')
				{
					if (c == '@')
					{
						_type = TagType.AspDirective;
						flag = true;
						break;
					}
					while (char.IsWhiteSpace(_pageContent[_contentStart]) && _contentStart < _contentEnd)
					{
						_contentStart++;
					}
					if (_pageContent[_contentStart] == '@')
					{
						_type = TagType.AspDirective;
						flag = true;
					}
				}
				else if (num >= 8 && _pageContent[_contentStart + 1] == '-' && _pageContent[_contentEnd] == '-' && _pageContent[_contentEnd - 1] == '-')
				{
					_contentStart += 2;
					_contentEnd -= 2;
					_type = TagType.AspComment;
					flag = true;
				}
				break;
			}
			case '/':
				_type = TagType.End;
				_contentStart++;
				break;
			default:
				if (_pageContent[_contentEnd] == '/')
				{
					_type = TagType.Empty;
					_contentEnd--;
				}
				break;
			}
		}
		if (flag)
		{
			while (char.IsWhiteSpace(_pageContent[_contentStart]) && _contentStart < _contentEnd)
			{
				_contentStart++;
			}
		}
		while (char.IsWhiteSpace(_pageContent[_contentEnd]) && _contentEnd >= _contentStart)
		{
			_contentEnd--;
		}
		if (_contentStart > _contentEnd)
		{
			_tagStart = (_tagEnd = (_contentStart = (_contentEnd = -1)));
			_pageContent = null;
		}
	}

	private int FindEndOfTag(string s, int startPos)
	{
		int i = startPos + 1;
		int length = s.Length;
		char c = '\0';
		bool flag = false;
		int num = 0;
		if (length - startPos > 8 && s[startPos + 1] == '%' && s[startPos + 2] == '-' && s[startPos + 3] == '-')
		{
			for (i = startPos + 4; i < length - 3; i++)
			{
				if (s[i] == '-' && s[i + 1] == '-' && s[i + 2] == '%' && s[i + 3] == '>')
				{
					return i + 3;
				}
			}
			return -1;
		}
		for (; i < length; i++)
		{
			char c2 = s[i];
			if (c2 == '<' && _shouldEnforceMaxLessThan)
			{
				num++;
				if (num > 100)
				{
					throw new WebPartPageUserException(SPResource.GetString("BadAspx"));
				}
			}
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
				if (c != 0)
				{
					continue;
				}
				if ((c2 == 'r' || c2 == 'R') && i <= length - 13 && (s[i + 1] == 'u' || s[i + 1] == 'U') && (s[i + 2] == 'n' || s[i + 2] == 'N') && (s[i + 3] == 'a' || s[i + 3] == 'A') && (s[i + 4] == 't' || s[i + 4] == 'T'))
				{
					_containsRunAt = true;
				}
				if (flag || (_nameStart != -1 && _nameEnd != -1))
				{
					continue;
				}
				bool flag2 = IsValidTagNameChar(c2);
				if (!flag2 && _nameStart == -1 && c2 != '%' && c2 != '@' && c2 != '/' && !char.IsWhiteSpace(c2))
				{
					flag = true;
				}
				else if (_nameStart == -1 && flag2)
				{
					_nameStart = i;
				}
				else if (_nameStart > -1 && _nameEnd == -1 && !flag2)
				{
					if (char.IsWhiteSpace(c2) || c2 == '/')
					{
						_nameEnd = i - 1;
						continue;
					}
					flag = true;
					_nameStart = (_nameEnd = -1);
				}
			}
		}
		if (_nameStart > -1 && _nameEnd == -1)
		{
			_nameEnd = i - 1;
		}
		if (i >= length)
		{
			return -1;
		}
		return i;
	}

	public bool ParseName()
	{
		if (!IsValidTag)
		{
			throw new HttpException(SPResource.GetString("InvalidTagError"));
		}
		if (IsHtmlComment || IsAspComment)
		{
			return false;
		}
		if (_nameStart == -1 || _nameEnd == -1)
		{
			return false;
		}
		_attributeStartPos = SkipWhiteSpace(_nameEnd + 1);
		if (_attributeStartPos == -1)
		{
			_attributeStartPos = _contentEnd + 1;
		}
		return true;
	}

	public int CompareName(string name)
	{
		if (name.Length != NameLength)
		{
			return -1;
		}
		return string.Compare(_pageContent, _nameStart, name, 0, name.Length, ignoreCase: true);
	}

	public int CompareName(TagParser tag)
	{
		if (NameLength != tag.NameLength)
		{
			return -1;
		}
		return string.Compare(_pageContent, _nameStart, tag._pageContent, tag._nameStart, NameLength, ignoreCase: true);
	}

	public bool ParseAttributes()
	{
		if (_attributes != null)
		{
			return true;
		}
		if (!IsValidTag)
		{
			throw new HttpException(SPResource.GetString("InvalidTagError"));
		}
		if (_attributeStartPos == -1)
		{
			return false;
		}
		_attributes = new HybridDictionary(caseInsensitive: true);
		if (_attributeStartPos > _contentEnd)
		{
			return true;
		}
		int num = _attributeStartPos;
		while (num > _contentStart && num <= _contentEnd)
		{
			int num2 = FindEndOfAttribute(num);
			if (num2 == -1)
			{
				_attributes = null;
				return false;
			}
			string text = _pageContent.Substring(num, num2 - num + 1);
			num = SkipWhiteSpace(num2 + 1);
			string text2;
			if (num != -1 && _pageContent[num] == '=')
			{
				num = SkipWhiteSpace(num + 1);
				if (num == -1)
				{
					_attributes = null;
					return false;
				}
				num2 = FindEndOfToken(num);
				text2 = HttpUtility.HtmlDecode(_pageContent.Substring(num, num2 - num + 1));
				int length = text2.Length;
				if ((length >= 2 && text2[0] == '"' && text2[length - 1] == '"') || (text2[0] == '\'' && text2[length - 1] == '\''))
				{
					text2 = text2.Substring(1, length - 2);
				}
				num = SkipWhiteSpace(num2 + 1);
			}
			else
			{
				text2 = string.Empty;
			}
			try
			{
				_attributes.Add(text, text2);
			}
			catch (ArgumentException)
			{
				if (!_ignoreDupAttrs)
				{
					throw new WebPartPageUserException(SPResource.GetString("DuplicateAttribute", text));
				}
				_containsDuplicateAttributes = true;
			}
		}
		return true;
	}

	internal void EnsureOwnershipOfString()
	{
		if (!_ownContent)
		{
			_pageContent = _pageContent.Substring(_tagStart, _tagEnd - _tagStart + 1);
			_contentStart -= _tagStart;
			_contentEnd -= _tagStart;
			_nameStart -= _tagStart;
			_nameEnd -= _tagStart;
			_attributeStartPos -= _tagStart;
			_ownContent = true;
		}
	}

	internal void AddAttribute(string attributeName, string attributeValue, bool encodeAttributeValue)
	{
		EnsureOwnershipOfString();
		ParseAttributes();
		if (_attributes == null)
		{
			_attributes = new HybridDictionary(caseInsensitive: true);
		}
		_attributes.Add(attributeName, (attributeValue == null) ? string.Empty : attributeValue);
		string text;
		if (attributeValue != null)
		{
			if (encodeAttributeValue)
			{
				attributeValue = SPHttpUtility.HtmlEncode(attributeValue);
			}
			text = " " + attributeName + "=\"" + attributeValue + "\"";
		}
		else
		{
			text = " " + attributeName;
		}
		_pageContent = _pageContent.Insert(_contentEnd + 1, text);
		_contentEnd += text.Length;
	}

	public void AddAttribute(string attributeName, string attributeValue)
	{
		AddAttribute(attributeName, attributeValue, encodeAttributeValue: true);
	}

	public bool ModifyAttribute(string attributeName, string attributeValue, bool encodeAttributeValue)
	{
		ParseAttributes();
		if (_attributes == null || _attributes[attributeName] == null)
		{
			AddAttribute(attributeName, attributeValue, encodeAttributeValue);
			return true;
		}
		if (attributeValue != null && (string)_attributes[attributeName] == attributeValue)
		{
			return true;
		}
		EnsureOwnershipOfString();
		int num = _nameEnd;
		int num2 = -1;
		int num3 = -1;
		while (num >= _nameEnd && num <= _contentEnd)
		{
			num = SkipWhiteSpace(num + 1);
			int num4 = FindEndOfAttribute(num);
			if (num4 == -1)
			{
				return false;
			}
			if (CaseInsensitiveComparer.Default.Compare(attributeName, _pageContent.Substring(num, num4 - num + 1)) == 0)
			{
				num2 = num4;
			}
			num = SkipWhiteSpace(num4 + 1);
			if (num == -1)
			{
				if (-1 != num2)
				{
					num3 = num4;
					break;
				}
				return false;
			}
			if (_pageContent[num] == '=')
			{
				num = SkipWhiteSpace(num + 1);
				if (num == -1)
				{
					return false;
				}
				num4 = FindEndOfToken(num);
				num = num4;
			}
			else
			{
				num--;
			}
			if (-1 != num2)
			{
				num3 = num4;
				break;
			}
		}
		if (num2 != -1 && num3 != -1)
		{
			string text;
			if (attributeValue == null)
			{
				text = string.Empty;
			}
			else
			{
				if (encodeAttributeValue)
				{
					attributeValue = SPHttpUtility.HtmlEncode(attributeValue);
				}
				text = "=\"" + attributeValue + "\"";
			}
			int num5 = text.Length - (num3 - num2);
			StringBuilder stringBuilder = new StringBuilder(_pageContent.Length + num5);
			stringBuilder.Append(_pageContent, 0, num2 + 1);
			stringBuilder.Append(text);
			stringBuilder.Append(_pageContent, num3 + 1, _pageContent.Length - (num3 + 1));
			_attributes[attributeName] = attributeValue;
			_pageContent = stringBuilder.ToString();
			_contentEnd += num5;
			return true;
		}
		return false;
	}

	public bool ModifyAttribute(string attributeName, string attributeValue)
	{
		return ModifyAttribute(attributeName, attributeValue, encodeAttributeValue: true);
	}

	public bool RemoveAttribute(string attributeName)
	{
		ParseAttributes();
		if (_attributes == null || _attributes[attributeName] == null)
		{
			return false;
		}
		EnsureOwnershipOfString();
		int num = _nameEnd;
		int num2 = -1;
		int num3 = -1;
		while (num >= _nameEnd && num <= _contentEnd)
		{
			num = SkipWhiteSpace(num + 1);
			int num4 = FindEndOfAttribute(num);
			if (num4 == -1)
			{
				return false;
			}
			if (CaseInsensitiveComparer.Default.Compare(attributeName, _pageContent.Substring(num, num4 - num + 1)) == 0)
			{
				num2 = num;
			}
			num = SkipWhiteSpace(num4 + 1);
			if (num == -1)
			{
				if (-1 != num2)
				{
					num3 = num4;
					break;
				}
				return false;
			}
			if (_pageContent[num] == '=')
			{
				num = SkipWhiteSpace(num + 1);
				if (num == -1)
				{
					return false;
				}
				num4 = FindEndOfToken(num);
				num = num4;
			}
			else
			{
				num--;
			}
			if (-1 != num2)
			{
				num3 = num4;
				break;
			}
		}
		if (num2 != -1 && num3 != -1)
		{
			int num5 = num3 - num2 + 1;
			_pageContent = _pageContent.Remove(num2, num5);
			_contentEnd -= num5;
			_attributes.Remove(attributeName);
			return true;
		}
		return false;
	}

	public bool ContainsAttribute(string attr)
	{
		ParseAttributes();
		if (attr == null || Attributes == null || Attributes.Keys.Count < 1)
		{
			return false;
		}
		return Attributes.Contains(attr);
	}

	private bool IsValidTagNameChar(char ch)
	{
		if (!char.IsLetterOrDigit(ch) && ch != ':' && ch != '.')
		{
			return ch == '_';
		}
		return true;
	}

	private bool IsValidAttributeChar(char ch)
	{
		if (!char.IsLetterOrDigit(ch) && ch != '-' && ch != '_')
		{
			return ch == ':';
		}
		return true;
	}

	private int FindEndOfAttribute(int startPos)
	{
		int i = startPos;
		if (!IsValidAttributeChar(_pageContent[i]))
		{
			return -1;
		}
		for (; i <= _contentEnd; i++)
		{
			char c = _pageContent[i];
			if (!IsValidAttributeChar(c))
			{
				if (char.IsWhiteSpace(c) || c == '/' || c == '=')
				{
					return i - 1;
				}
				return -1;
			}
		}
		return _contentEnd;
	}

	private int FindEndOfToken(int startPos)
	{
		int i = startPos + 1;
		char c = '\0';
		char c2 = _pageContent[startPos];
		if (c2 == '"' || c2 == '\'')
		{
			c = c2;
		}
		for (; i <= _contentEnd; i++)
		{
			c2 = _pageContent[i];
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
		if (c != 0 && i > _contentEnd)
		{
			throw new HttpException(SPResource.GetString("UnterminatedStringConstantError"));
		}
		if (i > _contentEnd)
		{
			return _contentEnd;
		}
		return i;
	}

	private int SkipWhiteSpace(int pos)
	{
		int i;
		for (i = pos; i <= _contentEnd && char.IsWhiteSpace(_pageContent[i]); i++)
		{
		}
		if (i > _contentEnd)
		{
			return -1;
		}
		return i;
	}
}
