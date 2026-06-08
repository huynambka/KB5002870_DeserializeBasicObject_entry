using System.Collections.Generic;

namespace Microsoft.SharePoint.Translation;

internal class XliffEndPairedTag : XliffTransUnitContent
{
	protected override string XliffTagName => "ept";

	internal XliffEndPairedTag()
	{
	}

	internal XliffEndPairedTag(int id, string tagContent, int attributeStartPosition = -1, int attributeEndPosition = -1, ICollection<SgmlAttribute> attributes = null)
		: base(id, tagContent, attributeStartPosition, attributeEndPosition, attributes)
	{
	}
}
