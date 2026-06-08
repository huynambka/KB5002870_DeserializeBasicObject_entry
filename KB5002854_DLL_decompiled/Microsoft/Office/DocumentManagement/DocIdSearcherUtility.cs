using System;

namespace Microsoft.Office.DocumentManagement;

internal static class DocIdSearcherUtility
{
	public static void InitializeDocIdSearcher(DocIdSearcher docIdSearcher)
	{
	}

	public static void CheckAndAcceptInvitationsWithDocId(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
	}
}
