using System.Collections.Generic;

namespace AngleSharp.Parser.Xml;

internal sealed class XmlTagToken : XmlToken
{
	private readonly List<KeyValuePair<string, string>> _attributes;

	private string _name;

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

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public List<KeyValuePair<string, string>> Attributes => _attributes;

	public XmlTagToken(XmlTokenType type, TextPosition position)
		: base(type, position)
	{
		_name = string.Empty;
		_attributes = new List<KeyValuePair<string, string>>();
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
