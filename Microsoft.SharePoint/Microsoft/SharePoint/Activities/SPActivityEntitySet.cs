using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000219 RID: 537
	[ClientCallableType(ServerTypeId = "073124B3-2993-4C09-9289-D3ADEFB93B87", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(SPActivityEntity), RESTfulQueryResultMethodName = "GetActivityResult", IsBeta = true)]
	internal sealed class SPActivityEntitySet : IEnumerable<SPActivityEntity>, IEnumerable
	{
		// Token: 0x06001CD0 RID: 7376 RVA: 0x001C638D File Offset: 0x001C458D
		private SPActivityEntitySet()
		{
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x001C6398 File Offset: 0x001C4598
		internal SPActivityEntitySet(SPListItem item)
		{
			try
			{
				this.BuildSPActivityQuery();
				SPActivityCollection spactivityCollection;
				if (item.ProgId == "OneNote.Notebook" && item.Folder != null)
				{
					this.m_query.RequireSecurityTrim = true;
					this.m_query.RecursiveAll = true;
					this.m_query.PathLike = ActivityUtils.GetServerRelativeUrl(item.Web, item.Url);
					spactivityCollection = new SPActivityCollection(item.Folder, this.m_query, null);
				}
				else
				{
					spactivityCollection = new SPActivityCollection(item, this.m_query, null);
				}
				this.BuildSPActivityEntitySet(spactivityCollection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21500233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPListItem): Failed to fetch activities. Exception: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x001C6464 File Offset: 0x001C4664
		internal SPActivityEntitySet(SPFolder folder)
		{
			try
			{
				this.BuildSPActivityQuery();
				this.m_query.RequireSecurityTrim = true;
				this.m_query.RecursiveAll = true;
				this.m_query.PathLike = ActivityUtils.GetServerRelativeUrl(folder.ParentWeb, folder.Url);
				SPActivityCollection spactivityCollection = new SPActivityCollection(folder, this.m_query, null);
				this.BuildSPActivityEntitySet(spactivityCollection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21780129U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPFolder): Failed to fetch activities. Exception: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x001C6500 File Offset: 0x001C4700
		internal SPActivityEntitySet(SPList list)
		{
			try
			{
				this.BuildSPActivityQuery();
				this.m_query.RequireSecurityTrim = true;
				SPActivityCollection spactivityCollection = new SPActivityCollection(list, this.m_query, null, SPActivityCollection.ActivityQueryScope.List, false);
				this.BuildSPActivityEntitySet(spactivityCollection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21780130U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPList): Failed to fetch activities. Exception: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x001C6578 File Offset: 0x001C4778
		internal SPActivityEntitySet(SPWeb web)
		{
			try
			{
				this.BuildSPActivityQuery();
				this.m_query.RequireSecurityTrim = true;
				SPActivityCollection spactivityCollection = new SPActivityCollection(web, this.m_query, null);
				this.BuildSPActivityEntitySet(spactivityCollection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21780131U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityEntitySet.SPActivityEntitySet(SPWeb): Failed to fetch activities. Exception: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x001C65EC File Offset: 0x001C47EC
		internal static SPActivityEntitySet GetFileExtendedActivityEntitySet(SPList list, List<Guid> docIds, int userId, bool badgingOnly = false)
		{
			SPActivityEntitySet spactivityEntitySet = new SPActivityEntitySet();
			try
			{
				spactivityEntitySet.BuildSPActivityQueryForFileExtendedActivities(docIds, userId);
				spactivityEntitySet.m_query.RequireSecurityTrim = true;
				SPActivityCollection spactivityCollection = new SPActivityCollection(list, spactivityEntitySet.m_query, null, SPActivityCollection.ActivityQueryScope.BadgeQuery, badgingOnly);
				spactivityEntitySet.BuildSPActivityEntitySet(spactivityCollection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34938915U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPActivityEntitySet.GetFileExtendedActivityEntitySet: Failure while fetching activities. Exception: {0}", new object[] { ex });
				throw;
			}
			spactivityEntitySet.BuildSPActivityQuery();
			return spactivityEntitySet;
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x001C666C File Offset: 0x001C486C
		public IEnumerator<SPActivityEntity> GetEnumerator()
		{
			return Enumerable.Empty<SPActivityEntity>().GetEnumerator();
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x001C6678 File Offset: 0x001C4878
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x001C6680 File Offset: 0x001C4880
		private bool BuildSPActivityQuery()
		{
			int? num = null;
			string text = null;
			this.m_curRestCtx = RESTfulOperationContext.Current;
			bool flag;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport))
			{
				this.m_query = ActivityRestUtils.GetSPActivityQueryFromRESTfulOperationContext(this.m_curRestCtx);
				flag = true;
			}
			else
			{
				if (this.m_curRestCtx != null && this.m_curRestCtx.Query != null)
				{
					num = this.m_curRestCtx.Query.QueryableExpression.Take;
					text = this.m_curRestCtx.Query.QueryableExpression.SkipToken;
				}
				int num2 = ((num != null && num.Value < 250) ? num.Value : 250);
				SPActivityToken spactivityToken = (SPActivityToken.IsValid(ref text, true) ? new SPActivityToken(text) : new SPActivityToken());
				this.m_query = new SPActivityQuery
				{
					ActivityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All,
					ActivityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All,
					ObjectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All,
					FetchLimit = num2,
					Token = spactivityToken
				};
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x001C679C File Offset: 0x001C499C
		private bool BuildSPActivityQueryForFileExtendedActivities(List<Guid> docIds, int userId)
		{
			SPActivityQuery fileExtendedActivityQuery = SPActivityQuery.GetFileExtendedActivityQuery(docIds, userId);
			this.m_query = fileExtendedActivityQuery;
			return true;
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x001C67BC File Offset: 0x001C49BC
		private bool BuildSPActivityEntitySet(SPActivityCollection results)
		{
			this.m_activities = new List<SPActivityEntity>();
			ActivityResourceOutputLevel resourceOutputLevel = results.ResourceOutputLevel;
			foreach (object obj in results)
			{
				SPActivity spactivity = (SPActivity)obj;
				ISPActivity ispactivity = spactivity;
				if (results.DictListItems != null && results.DictListItems.ContainsKey(spactivity.UniqueId))
				{
					ActivityResourceListItem activityResourceListItem = new ActivityResourceListItem(results.DictListItems[spactivity.UniqueId]);
					this.m_activities.Add(new SPActivityEntity(ispactivity, activityResourceListItem, resourceOutputLevel));
				}
				else
				{
					this.m_activities.Add(new SPActivityEntity(ispactivity, null, ActivityResourceOutputLevel.Hide));
				}
			}
			if (results.LastActivityToken != null && this.m_curRestCtx != null && this.m_curRestCtx.ProxyContext != null)
			{
				this.m_nextPageSkipToken = results.LastActivityToken.ToStringUrlSafe();
			}
			return true;
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x001C68B4 File Offset: 0x001C4AB4
		internal RESTfulQueryResult<SPActivityEntity> GetActivityResult(RESTfulQuery query)
		{
			return new RESTfulQueryResult<SPActivityEntity>(this.m_activities)
			{
				NextPageSkipToken = this.m_nextPageSkipToken
			};
		}

		// Token: 0x040013B6 RID: 5046
		private const int gMaxLimitFromRest = 250;

		// Token: 0x040013B7 RID: 5047
		private SPActivityQuery m_query;

		// Token: 0x040013B8 RID: 5048
		private RESTfulOperationContext m_curRestCtx;

		// Token: 0x040013B9 RID: 5049
		private string m_nextPageSkipToken;

		// Token: 0x040013BA RID: 5050
		private List<SPActivityEntity> m_activities;
	}
}
