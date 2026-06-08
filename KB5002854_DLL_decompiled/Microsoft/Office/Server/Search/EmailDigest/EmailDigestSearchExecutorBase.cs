using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal abstract class EmailDigestSearchExecutorBase
{
	private const string ULSPrefix = "EmailDigestSearchExecutorBase::";

	protected SearchServiceApplicationProxy Proxy;

	protected Guid? SiteSubscriptionGuid;

	internal EmailDigestSearchExecutorBase(SearchServiceApplicationProxy proxy, Guid? siteSubscriptionGuid)
	{
		Proxy = proxy;
		SiteSubscriptionGuid = siteSubscriptionGuid;
	}

	protected ResultTableCollection ExecuteQuery(KeywordQuery query)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		SearchExecutor searchExecutor = new SearchExecutor();
		try
		{
			if (SiteSubscriptionGuid.HasValue)
			{
				ULS.SendTraceTag(7644181u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSearchExecutorBase::SiteSubscriptionId for query is: {0}", SiteSubscriptionGuid.Value);
				query.PartitionId = SiteSubscriptionGuid.Value;
			}
			ResultTableCollection resultTableCollection = searchExecutor.ExecuteQuery(query);
			resultTableCollection.EnsureDeserialized();
			return resultTableCollection;
		}
		catch (InternalQueryErrorException ex)
		{
			ULS.SendTraceTag(7644182u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestSearchExecutorBase::Exception occured: {0}", ex);
			throw new SPException("Search Failed.", (Exception)ex);
		}
	}
}
