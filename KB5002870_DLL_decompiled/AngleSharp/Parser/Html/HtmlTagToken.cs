using System.Collections.Generic;
using System.Diagnostics;

namespace AngleSharp.Parser.Html;

internal sealed class HtmlTagToken : HtmlToken
{
	private readonly List<KeyValuePair<string, string>> _attributes;

	private bool _selfClosing;

	public bool IsSelfClosing
	{
		get
		{
			return _selfClosing;
		}
		set
		{
			_selfClosing = value;
		}
	}

	public List<KeyValuePair<string, string>> Attributes => _attributes;

	public HtmlTagToken(HtmlTokenType type, TextPosition position)
		: this(type, position, string.Empty)
	{
	}

	public HtmlTagToken(HtmlTokenType type, TextPosition position, string name)
		: base(type, position, name)
	{
		_attributes = new List<KeyValuePair<string, string>>();
	}

	[DebuggerStepThrough]
	public static HtmlTagToken Open(string name)
	{
		return new HtmlTagToken(HtmlTokenType.StartTag, TextPosition.Empty, name);
	}

	[DebuggerStepThrough]
	public static HtmlTagToken Close(string name)
	{
		return new HtmlTagToken(HtmlTokenType.EndTag, TextPosition.Empty, name);
	}

	public void AddAttribute(string name)
	{
		_attributes.Add(new KeyValuePair<string, string>(name, string.Empty));
	}

	public void AddAttribute(string name, string value)
	{
		_attributes.Add(new KeyValuePair<string, string>(name, value));
	}

	public void SetAttributeValue(string value)
	{
		_attributes[_attributes.Count - 1] = new KeyValuePair<string, string>(_attributes[_attributes.Count - 1].Key, value);
	}

	public string GetAttribute(string name)
	{
		for (int i = 0; i != _attributes.Count; i++)
		{
			if (_attributes[i].Key == name)
			{
				return _attributes[i].Value;
			}
		}
		return string.Empty;
	}
}
