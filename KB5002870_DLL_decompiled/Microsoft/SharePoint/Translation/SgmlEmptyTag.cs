using System.Collections.Generic;

namespace Microsoft.SharePoint.Translation;

internal class SgmlEmptyTag : SgmlTag
{
	internal SgmlEmptyTag(int id, string content, string name, int attributeStartPosition, int attributeLimPosition, Dictionary<string, SgmlAttribute> attributes)
		: base(TagType.Empty, content, id, name, attributeStartPosition, attributeLimPosition, attributes)
	{
	}

	internal override string ToXliff()
	{
		return base.Content;
	}
}
