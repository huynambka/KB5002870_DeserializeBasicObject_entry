using System.Collections.Generic;

namespace Microsoft.SharePoint.Translation;

internal class XliffBeginPairedTag : XliffTransUnitContent
{
	protected override string XliffTagName => "bpt";

	internal XliffBeginPairedTag()
	{
	}

	internal XliffBeginPairedTag(int id, string tagContent, int attributeStartPosition = -1, int attributeEndPosition = -1, ICollection<SgmlAttribute> attributes = null)
		: base(id, tagContent, attributeStartPosition, attributeEndPosition, attributes)
	{
	}
}
