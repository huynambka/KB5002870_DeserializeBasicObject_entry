using System;

namespace Microsoft.Web.Design.Server;

internal sealed class UpdateElementMarkup : IServerElementMarkup
{
	private string _id;

	private string _outerHtml;

	private string _tagName;

	private string _updateId;

	string IServerElementMarkup.InnerHtml
	{
		get
		{
			string outerHtml = ((IServerElementMarkup)this).OuterHtml;
			int num = outerHtml.IndexOf('>');
			int num2 = outerHtml.LastIndexOf('<');
			if (num < 0 || num2 < 0)
			{
				return string.Empty;
			}
			num++;
			if (num2 <= num)
			{
				return string.Empty;
			}
			return outerHtml.Substring(num, num2 - num);
		}
	}

	string IServerElementMarkup.OuterHtml => _outerHtml;

	string IServerElementMarkup.TagName => _tagName;

	internal UpdateElementMarkup()
	{
	}

	internal void HandleAttributeFromUpdateXml(string attributeName, string attributeValue)
	{
		switch (attributeName)
		{
		case "ID":
			_id = attributeValue;
			break;
		case "OuterHtml":
			_outerHtml = attributeValue;
			break;
		case "TagName":
			_tagName = attributeValue;
			break;
		case "UpdateID":
			_updateId = attributeValue;
			break;
		}
	}

	internal bool Validate()
	{
		if (_updateId != null && _outerHtml != null)
		{
			return _tagName != null;
		}
		return false;
	}

	string IServerElementMarkup.GetAttribute(string attributeName)
	{
		if (attributeName.Equals("ID", StringComparison.InvariantCultureIgnoreCase))
		{
			return _id;
		}
		if (attributeName.Equals("##UpdateID", StringComparison.InvariantCultureIgnoreCase))
		{
			return _updateId;
		}
		return string.Empty;
	}

	void IServerElementMarkup.AddAttribute(string attributeName, string attributeValue)
	{
		throw new NotSupportedException();
	}
}
