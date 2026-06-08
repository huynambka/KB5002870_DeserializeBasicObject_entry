using System.Collections.Generic;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class SgmlCloseTag : SgmlTag
{
	internal SgmlOpenTag OpenTag { get; set; }

	internal SgmlCloseTag(int id, string content, string name, int attributeStartPosition, int attributeLimPosition, Dictionary<string, SgmlAttribute> attributes)
		: base(TagType.End, content, id, name, attributeStartPosition, attributeLimPosition, attributes)
	{
	}

	internal override string ToXliff()
	{
		return base.Content;
	}

	internal void AssociateOpenTag(SgmlOpenTag openTag)
	{
		CommonUtilities.ConfirmNotNull((object)openTag, "openTag");
		SgmlTag.AssociatePairedTags(openTag, this);
		OpenTag = openTag;
		OpenTag.CloseTag = this;
	}
}
