using System.Collections.Generic;

namespace Microsoft.SharePoint.Portal;

public interface IMruDocsDataProvider
{
	bool TryGetUserMru(string userId, out IEnumerable<IMruDocumentItem> documentList);
}
