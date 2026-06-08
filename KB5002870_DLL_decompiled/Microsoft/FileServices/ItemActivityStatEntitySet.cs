using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "D87EBB97-2423-4698-B66B-44D1ABD2B3F7", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ItemActivityStatEntity), RESTfulQueryResultMethodName = "GetRESTfulQueryResult", IsBeta = true)]
internal sealed class ItemActivityStatEntitySet : IEnumerable<ItemActivityStatEntity>, IEnumerable
{
	private const int gMaxLimitFromRest = 250;

	private SPActivityQuery m_query;

	private RESTfulOperationContext m_curRestCtx;

	private string m_nextPageSkipToken;

	private List<ItemActivityStatEntity> m_activityCounts;

	private static readonly SPBasePermissions m_requiredPermission = (SPBasePermissions)1;

	internal ItemActivityStatEntitySet(SPList list)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		try
		{
			BuildSPActivityQuery();
			SPActivityCountCollection results = new SPActivityCountCollection(list, m_query);
			BuildSPItemActivityStatEntitySet(results);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(26011022u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ItemActivityStatEntitySet.ItemActivityStatEntitySet(SPList): Failed to fetch activities. Exception: {0}", new object[1] { ex });
			throw;
		}
	}

	public IEnumerator<ItemActivityStatEntity> GetEnumerator()
	{
		if (m_activityCounts != null)
		{
			return m_activityCounts.GetEnumerator();
		}
		return Enumerable.Empty<ItemActivityStatEntity>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private bool BuildSPActivityQuery()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		bool flag = false;
		int? num = null;
		string text = null;
		m_curRestCtx = RESTfulOperationContext.Current;
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.GetActivitiesFilterSupport))
		{
			m_query = ActivityRestUtils.GetSPActivityQueryFromRESTfulOperationContext(m_curRestCtx);
			return true;
		}
		if (m_curRestCtx != null && m_curRestCtx.Query != null)
		{
			num = m_curRestCtx.Query.QueryableExpression.Take;
			text = m_curRestCtx.Query.QueryableExpression.SkipToken;
		}
		int fetchLimit = ((num.HasValue && num.Value < 250) ? num.Value : 250);
		SPActivityToken token = (SPActivityToken.IsValid(ref text, true) ? new SPActivityToken(text) : new SPActivityToken());
		SPActivityQuery val = new SPActivityQuery();
		val.ActivityTypeMaskSQLExternal = (SPActivityTypeSQLExternal)(-1);
		val.ActivityTypeMaskSQLInternal = (SPActivityTypeSQLInternal)long.MaxValue;
		val.ObjectTypeMaskSQL = (SPActivityObjectTypeSQL)65535;
		val.FetchLimit = fetchLimit;
		val.Token = (ActivityToken)(object)token;
		m_query = val;
		return true;
	}

	private bool BuildSPItemActivityStatEntitySet(SPActivityCountCollection results)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		bool flag = false;
		m_activityCounts = new List<ItemActivityStatEntity>();
		foreach (SPActivityCount item in (SPBaseCollection)results)
		{
			SPActivityCount activityCount = item;
			m_activityCounts.Add(new ItemActivityStatEntity(activityCount));
		}
		if (results.LastActivityToken != null && m_curRestCtx != null && m_curRestCtx.ProxyContext != null)
		{
			m_nextPageSkipToken = ((ActivityToken)results.LastActivityToken).ToStringUrlSafe();
		}
		return true;
	}

	public RESTfulQueryResult<ItemActivityStatEntity> GetRESTfulQueryResult(RESTfulQuery query)
	{
		RESTfulQueryResult<ItemActivityStatEntity> rESTfulQueryResult = new RESTfulQueryResult<ItemActivityStatEntity>(m_activityCounts);
		rESTfulQueryResult.NextPageSkipToken = m_nextPageSkipToken;
		return rESTfulQueryResult;
	}
}
