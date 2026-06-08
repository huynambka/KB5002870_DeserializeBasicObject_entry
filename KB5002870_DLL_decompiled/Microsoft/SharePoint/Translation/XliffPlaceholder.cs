using System.Collections.Generic;

namespace Microsoft.SharePoint.Translation;

internal class XliffPlaceholder : XliffTransUnitContent
{
	protected override string XliffTagName => "ph";

	internal XliffPlaceholder()
	{
	}

	internal XliffPlaceholder(int id, string tagContent, int attributeStartPosition = -1, int attributeEndPosition = -1, ICollection<SgmlAttribute> attributes = null)
		: base(id, tagContent, attributeStartPosition, attributeEndPosition, attributes)
	{
	}
}
