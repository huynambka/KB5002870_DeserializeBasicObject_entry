using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class ContentDbsCache
{
	private static Dictionary<Guid, string> contentDbToChangeId;

	private static object lockObject;

	static ContentDbsCache()
	{
		contentDbToChangeId = new Dictionary<Guid, string>();
		lockObject = new object();
		contentDbToChangeId = new Dictionary<Guid, string>();
	}

	internal static void PopulateCache(ContentSlice[] contentPartions)
	{
		lock (lockObject)
		{
			for (int i = 0; i < contentPartions.Length; i++)
			{
				contentDbToChangeId[contentPartions[i].Id] = contentPartions[i].ChangeToken;
				ULS.SendTraceTag(7897866u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.PopulateCache : Update cache for db '{0}' with change token {1}", contentPartions[i].Id, contentPartions[i].ChangeToken);
			}
		}
	}

	internal static string GetChangeId(Guid contentDbId)
	{
		return contentDbToChangeId[contentDbId];
	}
}
