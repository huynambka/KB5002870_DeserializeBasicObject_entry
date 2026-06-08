using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Feeding;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchResultRemovalCallback : ICompleteDocument
{
	public object CallbackLock;

	private List<int> docIDsToRemove;

	private List<int> failedRemovals = new List<int>();

	private int deleteErrorID;

	private int deleteErrorLevel;

	private CrawlLog crawlLog;

	public bool Complete
	{
		get
		{
			if (docIDsToRemove.Count == 0)
			{
				return true;
			}
			return false;
		}
	}

	public List<int> FailedRemovals => failedRemovals;

	public SearchResultRemovalCallback(List<int> docIDsToRemove, int deleteErrorID, int deleteErrorLevel, CrawlLog crawlLog)
	{
		CallbackLock = new object();
		this.docIDsToRemove = new List<int>(docIDsToRemove);
		this.deleteErrorID = deleteErrorID;
		this.deleteErrorLevel = deleteErrorLevel;
		this.crawlLog = crawlLog;
	}

	public void CompleteDocument(int docID, int status, string message, long errorID)
	{
		lock (CallbackLock)
		{
			if (!docIDsToRemove.Contains(docID))
			{
				return;
			}
			if (status == 1)
			{
				if (!crawlLog.ChangeCrawledItemStatus(docID, deleteErrorLevel, deleteErrorID))
				{
					ULS.SendTraceTag(4253137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.CompleteDocument:  Failed to update status for document with ID {0}.", docID);
					failedRemovals.Add(docID);
				}
			}
			else
			{
				failedRemovals.Add(docID);
			}
			docIDsToRemove.Remove(docID);
		}
	}

	public List<int> IncompleteDocuments()
	{
		return docIDsToRemove;
	}
}
