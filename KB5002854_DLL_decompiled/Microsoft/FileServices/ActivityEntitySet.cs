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

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "EBEEDBFA-DF9A-4EA9-8D7E-AA6B34742BC6", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ActivityEntity), RESTfulQueryResultMethodName = "GetRESTfulQueryResult", IsBeta = true)]
internal sealed class ActivityEntitySet : IEnumerable<ActivityEntity>, IEnumerable
{
	private const int gMaxLimitFromRest = 250;

	private SPActivityQuery m_query;

	private RESTfulOperationContext m_curRestCtx;

	private string m_nextPageSkipToken;

	private List<ActivityEntity> m_activities;

	private static readonly SPBasePermissions m_requiredPermission = (SPBasePermissions)1;

	internal ActivityEntitySet(SPListItem item)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		try
		{
			((SPSecurableObject)item).CheckPermissions(m_requiredPermission);
			BuildSPActivityQuery();
			SPActivityCollection results;
			if (item.ProgId == "OneNote.Notebook")
			{
				m_query.RequireSecurityTrim = true;
				m_query.RecursiveAll = true;
				m_query.PathLike = ActivityUtils.GetServerRelativeUrl(item.Web, item.Url);
				results = new SPActivityCollection(item.Folder, m_query, CamlQueryBuilder.GetQueryViewFieldsForActivities());
			}
			else
			{
				results = new SPActivityCollection(item, m_query, (string)null);
			}
			BuildSPActivityEntitySet(results, item.Web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23356491u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ActivityEntitySet.ActivityEntitySet(SPListItem): Failed to fetch activities. Exception: {0}", new object[1] { ex });
			throw;
		}
	}

	internal ActivityEntitySet(SPFolder folder)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		try
		{
			folder.CheckPermissions(m_requiredPermission);
			BuildSPActivityQuery();
			m_query.RequireSecurityTrim = true;
			m_query.RecursiveAll = true;
			m_query.PathLike = ActivityUtils.GetServerRelativeUrl(folder.ParentWeb, folder.Url);
			SPActivityCollection results = new SPActivityCollection(folder, m_query, CamlQueryBuilder.GetQueryViewFieldsForActivities());
			BuildSPActivityEntitySet(results, folder.ParentWeb);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23356492u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ActivityEntitySet.ActivityEntitySet(SPFolder): Failed to fetch activities. Exception: {0}", new object[1] { ex });
			throw;
		}
	}

	internal ActivityEntitySet(SPList list)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		try
		{
			((SPSecurableObject)list).CheckPermissions(m_requiredPermission);
			BuildSPActivityQuery();
			new SPQuery();
			m_query.RequireSecurityTrim = true;
			SPActivityCollection results = new SPActivityCollection(list, m_query, CamlQueryBuilder.GetQueryViewFieldsForActivities(), (ActivityQueryScope)2, false);
			BuildSPActivityEntitySet(results, list.ParentWeb);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23356493u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ActivityEntitySet.ActivityEntitySet(SPList): Failed to fetch activities. Exception: {0}", new object[1] { ex });
			throw;
		}
	}

	internal ActivityEntitySet(List<Guid> items, SPList list, bool badgeOnly = false)
	{
		try
		{
			SPActivityCollection fileExtendedActivityProperties = list.GetFileExtendedActivityProperties(items, badgeOnly);
			BuildSPActivityEntitySet(fileExtendedActivityProperties, list.ParentWeb);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36305050u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ActivityEntitySet.ActivityEntitySet(List<Guid>, SPList): Failed to fetch activities. Exception: {0}", new object[1] { ex });
			throw;
		}
	}

	internal ActivityEntitySet(SPWeb web)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		try
		{
			((SPSecurableObject)web).CheckPermissions(m_requiredPermission);
			BuildSPActivityQuery();
			m_query.RequireSecurityTrim = true;
			SPActivityCollection results = new SPActivityCollection(web, m_query, CamlQueryBuilder.GetQueryViewFieldsForActivities());
			BuildSPActivityEntitySet(results, web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23356494u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ActivityEntitySet.ActivityEntitySet(SPWeb): Failed to fetch activities. Exception: {0}", new object[1] { ex });
			throw;
		}
	}

	public IEnumerator<ActivityEntity> GetEnumerator()
	{
		if (m_activities != null)
		{
			return m_activities.GetEnumerator();
		}
		return Enumerable.Empty<ActivityEntity>().GetEnumerator();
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

	private bool BuildSPActivityEntitySet(SPActivityCollection results, SPWeb currentWeb)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		m_activities = new List<ActivityEntity>();
		foreach (SPActivity item in (SPBaseCollection)results)
		{
			SPActivity val = item;
			if (results.DictListItems != null && results.DictListItems.ContainsKey(val.UniqueId))
			{
				m_activities.Add(new ActivityEntity(val, results.DictListItems[val.UniqueId], results.Scope, currentWeb));
			}
			else
			{
				m_activities.Add(new ActivityEntity(val, null, results.Scope, currentWeb));
			}
		}
		if (results.LastActivityToken != null && m_curRestCtx != null && m_curRestCtx.ProxyContext != null)
		{
			m_nextPageSkipToken = ((ActivityToken)results.LastActivityToken).ToStringUrlSafe();
		}
		return true;
	}

	public RESTfulQueryResult<ActivityEntity> GetRESTfulQueryResult(RESTfulQuery query)
	{
		RESTfulQueryResult<ActivityEntity> rESTfulQueryResult = new RESTfulQueryResult<ActivityEntity>(m_activities);
		rESTfulQueryResult.NextPageSkipToken = m_nextPageSkipToken;
		return rESTfulQueryResult;
	}
}
