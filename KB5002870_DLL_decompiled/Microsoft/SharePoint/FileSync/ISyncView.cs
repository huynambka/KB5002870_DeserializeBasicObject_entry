using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal interface ISyncView
{
	string Name { get; }

	ISyncView SummaryView { get; }

	IEnumerable<string> FieldRefs { get; }

	IEnumerable<SyncRecordField> ViewFields { get; }

	string ViewFieldsXml { get; }

	bool HasField(ViewFieldInfo fieldInfo);
}
