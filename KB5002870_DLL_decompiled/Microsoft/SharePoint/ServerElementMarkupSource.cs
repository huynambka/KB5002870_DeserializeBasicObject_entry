using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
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
		StringBuilder stringBuilder = new StringBuilder();
		int num = -1;
		int i = 0;
		while (i < length)
		{
			if (i + 1 < length && _source[i] == '<' && _source[i + 1] == '%')
			{
				int num2 = i;
				for (i += 2; i + 1 < length && (_source[i] != '%' || _source[i + 1] != '>'); i++)
				{
				}
				if (i + 1 >= length)
				{
					if (num < 0)
					{
						num = num2;
					}
					break;
				}
				i += 2;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(_source, num2, i - num2);
				if (num >= 0)
				{
					ULS.SendTraceTag(503653659u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Disconnected Register Directive found at position {0} after Web Part Markup at position {1}.", num2, num);
				}
				for (; i < length && char.IsWhiteSpace(_source[i]); i++)
				{
				}
			}
			else
			{
				if (num < 0)
				{
					num = i;
				}
				for (; i + 1 < length && (_source[i] != '<' || _source[i + 1] != '%'); i++)
				{
				}
				if (i + 1 >= length)
				{
					break;
				}
			}
		}
		_registerDirectiveBlob = stringBuilder.ToString();
		if (num >= 0)
		{
			_webPartMarkup = _source.Substring(num);
		}
		else
		{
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
