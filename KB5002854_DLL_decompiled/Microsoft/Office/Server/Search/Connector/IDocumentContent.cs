using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Connector;

public interface IDocumentContent
{
	IList<IField> Fields { get; }

	IList<IStreamableField> StreamableFields { get; }

	IList<IText> InlineText { get; }

	IList<IAttachment> OnDemandAttachments { get; }

	IList<IAttachment> InlineAttachments { get; }
}
