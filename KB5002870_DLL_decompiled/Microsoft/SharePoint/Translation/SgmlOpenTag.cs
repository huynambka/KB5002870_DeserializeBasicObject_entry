using System.Collections.Generic;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class SgmlOpenTag : SgmlTag
{
	internal SgmlCloseTag CloseTag { get; set; }

	internal SgmlOpenTag(int id, string content, string name, int attributeStartPosition, int attributeLimPosition, Dictionary<string, SgmlAttribute> attributes)
		: base(TagType.Begin, content, id, name, attributeStartPosition, attributeLimPosition, attributes)
	{
	}

	internal override string ToXliff()
	{
		return base.Content;
	}

	internal void AssociateCloseTag(SgmlCloseTag closeTag)
	{
		CommonUtilities.ConfirmNotNull((object)closeTag, "closeTag");
		SgmlTag.AssociatePairedTags(this, closeTag);
		CloseTag = closeTag;
		CloseTag.OpenTag = this;
	}
}
