namespace Microsoft.SharePoint.FileSync;

internal interface IPagingKnowledge
{
	SPChangeToken ChangeToken { get; }

	int MaxItemCount { get; }

	bool IsFirstPage { get; }

	PagingKnowledgeType PageKnowledgeType { get; }

	string PageKnowledge { get; }

	int NumItemsReturned { get; }

	bool HasMoreData { get; }

	void InitializePageKnowledge(SPList list);

	void AddPageKnowledgeToQuery(SPQuery query);

	void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection);

	void AddPageKnowledgeToQuery(SPChangeQuery query);

	void ExtractPageKnowledgeFromResults(SPChangeToken lastChangeToken, int nItemsReturned, SPChangeToken actualChangeTokenFromQuery);
}
