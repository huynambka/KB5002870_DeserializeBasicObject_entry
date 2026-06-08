using System;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerElementMarkupSource : IServerElementMarkup
{
	private string _source;

	private string _webPartMarkup;

	private string _restOfTheMarkup;

	private TagParser _tagParser;

	private string _registerDirectiveBlob;

	public string RegisterDirectiveBlob
	{
		get
		{
			if (_registerDirectiveBlob == null)
			{
				return string.Empty;
			}
			return _registerDirectiveBlob;
		}
	}

	public string WebPartMarkup
	{
		get
		{
			if (_webPartMarkup == null)
			{
				return string.Empty;
			}
			return _webPartMarkup;
		}
		set
		{
			_webPartMarkup = value;
		}
	}

	public string MarkupAfterTag
	{
		get
		{
			if (_restOfTheMarkup == null)
			{
				return string.Empty;
			}
			return _restOfTheMarkup;
		}
		set
		{
			_restOfTheMarkup = value;
		}
	}

	public TagParser TagParser => _tagParser;

	string IServerElementMarkup.InnerHtml => string.Empty;

	string IServerElementMarkup.OuterHtml => _webPartMarkup;

	string IServerElementMarkup.TagName => _tagParser.Name;

	public ServerElementMarkupSource(string source)
	{
		_source = source;
		int length = _source.Length;
		int i = 0;
		while (i + 1 < length && _source[i] == '<' && _source[i + 1] == '%')
		{
			for (i += 2; i + 1 < length && (_source[i] != '%' || _source[i + 1] != '>'); i++)
			{
			}
			if (i + 1 >= length)
			{
				break;
			}
			for (i += 2; i < length && char.IsWhiteSpace(_source[i]); i++)
			{
			}
			if (i >= length)
			{
				break;
			}
		}
		if (i + 1 < length && _source[i] == '<' && _source[i] != '%')
		{
			_registerDirectiveBlob = _source.Substring(0, i);
			_webPartMarkup = _source.Substring(i, length - i);
		}
		else
		{
			_registerDirectiveBlob = string.Empty;
			_webPartMarkup = _source;
		}
		_tagParser = new TagParser(_webPartMarkup, 0);
		_restOfTheMarkup = EditingPageParser.GetMarkupAfterTag(_webPartMarkup, _tagParser);
		_tagParser.ParseName();
	}

	string IServerElementMarkup.GetAttribute(string attributeName)
	{
		if (_tagParser.ParseAttributes())
		{
			try
			{
				if (!(_tagParser.Attributes[attributeName] is string result))
				{
					return string.Empty;
				}
				return result;
			}
			catch (NotSupportedException)
			{
				return string.Empty;
			}
		}
		throw new WebPartPageUserException(SPResource.GetString("InvalidTagError"));
	}

	void IServerElementMarkup.AddAttribute(string name, string value)
	{
		_tagParser.ModifyAttribute(name, value);
	}
}
