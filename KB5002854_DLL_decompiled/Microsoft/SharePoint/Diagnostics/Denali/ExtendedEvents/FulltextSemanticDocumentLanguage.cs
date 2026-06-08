using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FulltextSemanticDocumentLanguage : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public ulong DocumentId { get; set; }

	public uint ColumnId { get; set; }

	public bool LanguageModelFound { get; set; }

	public uint LanguageId { get; set; }

	public override string EventName => "sqlserver.fulltext_semantic_document_language";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DocumentId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ColumnId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LanguageModelFound = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			LanguageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
