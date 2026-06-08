using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class XliffTextContent : XliffTransUnitContent
{
	internal string Content { get; private set; }

	protected override string XliffTagName => "";

	internal XliffTextContent()
	{
	}

	internal XliffTextContent(string content)
	{
		Content = content;
	}

	internal sealed override void Serialize(XmlWriter writer, XliffTransUnitSubElement parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		EnsureValidParent(parent);
		EnsureValidForExport();
		writer.WriteRaw(Content);
	}

	internal sealed override void EnsureValidForExport()
	{
		if (Content == null)
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		return true;
	}
}
