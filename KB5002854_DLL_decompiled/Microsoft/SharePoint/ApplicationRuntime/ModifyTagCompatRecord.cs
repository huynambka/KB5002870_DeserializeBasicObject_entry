using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class ModifyTagCompatRecord : TagCompatRecord
{
	private bool _tagModified;

	private bool _writeEvenIfGhosted;

	private List<string> _comments;

	internal override int StartPos => base.Tag.StartPos;

	internal override int Length => base.Tag.EndPos - StartPos + 1;

	internal ModifyTagCompatRecord(TagParser tagParser)
		: base(tagParser)
	{
	}

	internal ModifyTagCompatRecord(TagParser tagParser, bool writeEvenIfGhosted)
		: base(tagParser)
	{
		_writeEvenIfGhosted = writeEvenIfGhosted;
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		if (_comments == null)
		{
			return base.Tag.TagText;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.Tag.TagText);
		foreach (string comment in _comments)
		{
			stringBuilder.Append("<%-- ");
			stringBuilder.Append(comment);
			stringBuilder.Append(" --%> ");
		}
		return stringBuilder.ToString();
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		if (_writeEvenIfGhosted || !compatParser._ghostedPage)
		{
			return _tagModified;
		}
		return false;
	}

	internal void RemoveAttribute(string attributeName)
	{
		RemoveAttribute(attributeName, null);
	}

	internal void RemoveAttribute(string attributeName, string commentText)
	{
		base.Tag.RemoveAttribute(attributeName);
		if (commentText != null)
		{
			if (_comments == null)
			{
				_comments = new List<string>();
			}
			_comments.Add(commentText);
		}
		_tagModified = true;
	}

	internal void ModifyAttribute(string attributeName, string attributeValue)
	{
		base.Tag.ModifyAttribute(attributeName, attributeValue);
		_tagModified = true;
	}

	internal void AddAttribute(string attributeName, string attributeValue)
	{
		base.Tag.ModifyAttribute(attributeName, attributeValue);
		_tagModified = true;
	}
}
