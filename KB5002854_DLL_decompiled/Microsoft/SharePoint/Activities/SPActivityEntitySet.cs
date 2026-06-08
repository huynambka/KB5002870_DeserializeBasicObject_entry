using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "073124B3-2993-4C09-9289-D3ADEFB93B87", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(SPActivityEntity), RESTfulQueryResultMethodName = "GetActivityResult", IsBeta = true)]
internal sealed class SPActivityEntitySet : IEnumerable<SPActivityEntity>, IEnumerable
{
	private const int gMaxLimitFromRest = 250;

	private SPActivityQuery m_query;

	private RESTfulOperationContext m_curRestCtx;

	private string m_nextPageSkipToken;

	private List<SPActivityEntity> m_activities;

	private SPActivityEntitySet()
	{
	}

	internal SPActivityEntitySet(SPListItem item)
	{
		try
		{
			BuildSPActivityQuery();
			SPActivityCollection results;
			if (item.ProgId == "OneNote.Notebook" && item.Folder != null)
			{
				m_query.RequireSecurityTrim = true;
				m_query.RecursiveAll = true;
				m_query.PathLike = ActivityUtils.GetServerRelativeUrl(item.Web, item.Url);
				results = new SPActivityCollection(item.Folder, m_query);
			}
			else
			{
				results = new SPActivityCollection(item, m_query);
			}
			BuildSPActivityEntitySet(results);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21500233u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPListItem): Failed to fetch activities. Exception: {0}", ex);
			throw;
		}
	}

	internal SPActivityEntitySet(SPFolder folder)
	{
		try
		{
			BuildSPActivityQuery();
			m_query.RequireSecurityTrim = true;
			m_query.RecursiveAll = true;
			m_query.PathLike = ActivityUtils.GetServerRelativeUrl(folder.ParentWeb, folder.Url);
			SPActivityCollection results = new SPActivityCollection(folder, m_query);
			BuildSPActivityEntitySet(results);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21780129u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPFolder): Failed to fetch activities. Exception: {0}", ex);
			throw;
		}
	}

	internal SPActivityEntitySet(SPList list)
	{
		try
		{
			BuildSPActivityQuery();
			m_query.RequireSecurityTrim = true;
			SPActivityCollection results = new SPActivityCollection(list, m_query);
			BuildSPActivityEntitySet(results);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21780130u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPList): Failed to fetch activities. Exception: {0}", ex);
			throw;
		}
	}

	internal SPActivityEntitySet(SPWeb web)
	{
		try
		{
			BuildSPActivityQuery();
			m_query.RequireSecurityTrim = true;
			SPActivityCollection results = new SPActivityCollection(web, m_query);
			BuildSPActivityEntitySet(results);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21780131u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPWeb): Failed to fetch activities. Exception: {0}", ex);
			throw;
		}
	}

	internal static SPActivityEntitySet GetFileExtendedActivityEntitySet(SPList list, List<Guid> docIds, int userId, bool badgingOnly = false)
	{
		SPActivityEntitySet sPActivityEntitySet = new SPActivityEntitySet();
		try
		{
			sPActivityEntitySet.BuildSPActivityQueryForFileExtendedActivities(docIds, userId);
			sPActivityEntitySet.m_query.RequireSecurityTrim = true;
			SPActivityCollection results = new SPActivityCollection(list, sPActivityEntitySet.m_query, null, SPActivityCollection.ActivityQueryScope.BadgeQuery, badgingOnly);
			sPActivityEntitySet.BuildSPActivityEntitySet(results);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34938915u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPActivityEntitySet.GetFileExtendedActivityEntitySet: Failure while fetching activities. Exception: {0}", ex);
			throw;
		}
		sPActivityEntitySet.BuildSPActivityQuery();
		return sPActivityEntitySet;
	}

	public IEnumerator<SPActivityEntity> GetEnumerator()
	{
		return Enumerable.Empty<SPActivityEntity>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private bool BuildSPActivityQuery()
	{
		bool flag = false;
		int? num = null;
		string token = null;
		m_curRestCtx = RESTfulOperationContext.Current;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport))
		{
			m_query = ActivityRestUtils.GetSPActivityQueryFromRESTfulOperationContext(m_curRestCtx);
			return true;
		}
		if (m_curRestCtx != null && m_curRestCtx.Query != null)
		{
			num = m_curRestCtx.Query.QueryableExpression.Take;
			token = m_curRestCtx.Query.QueryableExpression.SkipToken;
		}
		int fetchLimit = ((num.HasValue && num.Value < 250) ? num.Value : 250);
		SPActivityToken token2 = (SPActivityToken.IsValid(ref token, isUrlSafe: true) ? new SPActivityToken(token) : new SPActivityToken());
		m_query = new SPActivityQuery
		{
			ActivityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All,
			ActivityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All,
			ObjectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All,
			FetchLimit = fetchLimit,
			Token = token2
		};
		return true;
	}

	private bool BuildSPActivityQueryForFileExtendedActivities(List<Guid> docIds, int userId)
	{
		SPActivityQuery fileExtendedActivityQuery = SPActivityQuery.GetFileExtendedActivityQuery(docIds, userId);
		m_query = fileExtendedActivityQuery;
		return true;
	}

	private bool BuildSPActivityEntitySet(SPActivityCollection results)
	{
		bool flag = false;
		m_activities = new List<SPActivityEntity>();
		ActivityResourceOutputLevel resourceOutputLevel = results.ResourceOutputLevel;
		foreach (SPActivity result in results)
		{
			ISPActivity activity = result;
			if (results.DictListItems != null && results.DictListItems.ContainsKey(result.UniqueId))
			{
				ActivityResourceListItem resource = new ActivityResourceListItem(results.DictListItems[result.UniqueId]);
				m_activities.Add(new SPActivityEntity(activity, resource, resourceOutputLevel));
			}
			else
			{
				m_activities.Add(new SPActivityEntity(activity));
			}
		}
		if (results.LastActivityToken != null && m_curRestCtx != null && m_curRestCtx.ProxyContext != null)
		{
			m_nextPageSkipToken = results.LastActivityToken.ToStringUrlSafe();
		}
		return true;
	}

	internal RESTfulQueryResult<SPActivityEntity> GetActivityResult(RESTfulQuery query)
	{
		RESTfulQueryResult<SPActivityEntity> rESTfulQueryResult = new RESTfulQueryResult<SPActivityEntity>(m_activities);
		rESTfulQueryResult.NextPageSkipToken = m_nextPageSkipToken;
		return rESTfulQueryResult;
	}
}
