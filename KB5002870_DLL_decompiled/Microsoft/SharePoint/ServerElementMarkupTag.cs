using System;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerElementMarkupTag : IServerElementMarkup
{
	private TagParser _tagParser;

	public TagParser TagParser => _tagParser;

	string IServerElementMarkup.InnerHtml
	{
		get
		{
			if (_tagParser.IsEmpty)
			{
				return string.Empty;
			}
			return _tagParser.InnerHtml;
		}
	}

	string IServerElementMarkup.OuterHtml
	{
		get
		{
			if (_tagParser.IsEmpty)
			{
				return _tagParser.TagText;
			}
			return _tagParser.OuterHtml;
		}
	}

	string IServerElementMarkup.TagName => _tagParser.Name;

	public ServerElementMarkupTag(TagParser tagParser)
	{
		_tagParser = tagParser;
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
		_tagParser.ModifyAttribute(name, value, encodeAttributeValue: false);
	}
}
