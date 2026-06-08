using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class SgmlTag : SgmlData
{
	internal int Id { get; private set; }

	internal bool IsPaired { get; private set; }

	internal string Name { get; private set; }

	internal Dictionary<string, SgmlAttribute> Attributes { get; private set; }

	internal int AttributeStartPosition { get; private set; }

	internal int AttributeLimPosition { get; private set; }

	internal SgmlTag(TagType tagType, string content, int id, string name, int attributeStartPosition, int attributeLimPosition, Dictionary<string, SgmlAttribute> attributes)
		: base(tagType, content)
	{
		Id = id;
		Name = name;
		Attributes = attributes;
		AttributeStartPosition = attributeStartPosition;
		AttributeLimPosition = attributeLimPosition;
	}

	protected static void AssociatePairedTags(SgmlOpenTag openTag, SgmlCloseTag closeTag)
	{
		CommonUtilities.ConfirmNotNull((object)openTag, "openTag");
		CommonUtilities.ConfirmNotNull((object)closeTag, "closeTag");
		if (openTag.Id != closeTag.Id)
		{
			if (!(openTag.Name == closeTag.Name))
			{
				ULS.SendTraceTag(1954754u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "SgmlTag.AssociatePairedTags: Tag names do not match, will not associate. (OpenTag Name: {0}, CloseTag Name: {1})", openTag.Name, closeTag.Name);
				throw new InvalidOperationException();
			}
			closeTag.Id = openTag.Id;
			openTag.IsPaired = true;
			closeTag.IsPaired = true;
		}
	}
}
