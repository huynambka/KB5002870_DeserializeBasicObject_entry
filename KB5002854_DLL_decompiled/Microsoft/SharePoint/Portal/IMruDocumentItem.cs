using System;

namespace Microsoft.SharePoint.Portal;

public interface IMruDocumentItem : IComparable<IMruDocumentItem>
{
	string DocumentUrl { get; set; }

	DateTime Timestamp { get; set; }

	string Application { get; set; }

	bool IsPinned { get; set; }

	string FileName { get; set; }

	bool Equals(IMruDocumentItem d);
}
