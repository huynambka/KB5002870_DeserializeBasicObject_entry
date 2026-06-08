using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001F4 RID: 500
	internal static class ActivityRestUtils
	{
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001BFA RID: 7162 RVA: 0x001C38EF File Offset: 0x001C1AEF
		internal static bool EnableClientActivitiesStorage
		{
			get
			{
				return !SPKillSwitch.IsActivated(ActivityRestUtils.EnableClientActivitiesStorageKillSwitch, "01/05/2018", "SPActivityAccessor.EnableClientActivitiesStorageKillSwitch");
			}
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x001C3908 File Offset: 0x001C1B08
		private static bool ParseODataOrderBy(RESTfulOperationContext curRestCtx, out bool isAscending)
		{
			bool flag = true;
			isAscending = false;
			if (curRestCtx.Query.QueryableExpression.OrderBys != null)
			{
				if (curRestCtx.Query.QueryableExpression.OrderBys.Count == 1 && curRestCtx.Query.QueryableExpression.OrderBys[0].Exp1.Value.ToLower() == "time")
				{
					isAscending = curRestCtx.Query.QueryableExpression.OrderBys[0].TokenType == Tokens.Asc;
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x001C39BC File Offset: 0x001C1BBC
		private static bool ParseActivityType(EdmParserNode node, out SPActivityAccessor.SPActivityTypeSQLInternal resultActivityTypeInternal, out SPActivityAccessor.SPActivityTypeSQLExternal resultActivityTypeExternal)
		{
			resultActivityTypeInternal = SPActivityAccessor.SPActivityTypeSQLInternal.None;
			resultActivityTypeExternal = SPActivityAccessor.SPActivityTypeSQLExternal.None;
			bool flag = true;
			if (!(node.ValueObject.GetType() != typeof(string)))
			{
				string text = (string)node.ValueObject;
				IEnumerable<string> enumerable = from t in text.Split(new char[] { ',' })
					select t.TrimStart(new char[0]).TrimEnd(new char[0]).ToLower();
				foreach (string text2 in enumerable)
				{
					RESTActivityType restactivityType = RESTActivityType.none;
					try
					{
						restactivityType = (RESTActivityType)Enum.Parse(typeof(RESTActivityType), text2);
					}
					catch (Exception)
					{
						flag = false;
						return flag;
					}
					switch (restactivityType)
					{
					case RESTActivityType.create:
						resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Add;
						continue;
					case RESTActivityType.edit:
						resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
						continue;
					case RESTActivityType.rename:
						resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Rename;
						continue;
					case RESTActivityType.delete:
						resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem;
						continue;
					case RESTActivityType.move:
						resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.MoveAwayChild;
						resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.MoveInto;
						continue;
					}
					flag = false;
				}
				return flag;
			}
			flag = false;
			return flag;
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x001C3B28 File Offset: 0x001C1D28
		private static bool ParseActivityTime(EdmParserNode node, out DateTime time)
		{
			time = SPActivityAccessor.InvalidActivityTime;
			bool flag = true;
			if (node.ValueObject.GetType() != typeof(DateTime))
			{
				flag = false;
			}
			else
			{
				time = (DateTime)node.ValueObject;
			}
			return flag;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x001C3B74 File Offset: 0x001C1D74
		private static bool ParseShowHidden(EdmParserNode node, out bool bShowHidden)
		{
			bShowHidden = false;
			bool flag = true;
			string text = (string)node.ValueObject;
			if (!string.IsNullOrEmpty(text) && (string.Compare(text, "1", StringComparison.InvariantCultureIgnoreCase) == 0 || string.Compare(text, "true", StringComparison.InvariantCultureIgnoreCase) == 0))
			{
				bShowHidden = true;
			}
			return flag;
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x001C3BBC File Offset: 0x001C1DBC
		private static bool ParseODataFilter(RESTfulOperationContext ctx, out DateTime startTime, out DateTime endTime, out SPActivityAccessor.SPActivityTypeSQLInternal activityTypeInternal, out SPActivityAccessor.SPActivityTypeSQLExternal activityTypeExternal, out bool bShowHidden, bool isClientActivities = false)
		{
			startTime = SPActivityAccessor.InvalidActivityTime;
			endTime = SPActivityAccessor.InvalidActivityTime;
			activityTypeInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;
			activityTypeExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;
			bShowHidden = false;
			bool flag = true;
			Stack<EdmParserNode> stack = new Stack<EdmParserNode>();
			if (ctx.Query.QueryableExpression.Filter != null)
			{
				stack.Push(ctx.Query.QueryableExpression.Filter);
			}
			while (stack.Count > 0 && flag)
			{
				EdmParserNode edmParserNode = stack.Pop();
				if (edmParserNode.TokenType == Tokens.And)
				{
					stack.Push(edmParserNode.Exp1);
					stack.Push(edmParserNode.Exp2);
				}
				else if (edmParserNode.TokenType == Tokens.Eq)
				{
					RESTFilterType restfilterType = RESTFilterType.none;
					try
					{
						restfilterType = (RESTFilterType)Enum.Parse(typeof(RESTFilterType), edmParserNode.Exp1.Value.ToLower());
					}
					catch (Exception)
					{
						return false;
					}
					switch (restfilterType)
					{
					case RESTFilterType.starttime:
						flag = !isClientActivities && ActivityRestUtils.ParseActivityTime(edmParserNode.Exp2, out startTime);
						break;
					case RESTFilterType.endtime:
						flag = !isClientActivities && ActivityRestUtils.ParseActivityTime(edmParserNode.Exp2, out endTime);
						break;
					case RESTFilterType.action:
						flag = ActivityRestUtils.ParseActivityType(edmParserNode.Exp2, out activityTypeInternal, out activityTypeExternal);
						break;
					case RESTFilterType.showhidden:
						flag = ActivityRestUtils.ParseShowHidden(edmParserNode.Exp2, out bShowHidden);
						break;
					case RESTFilterType.olderthan:
						flag = isClientActivities && ActivityRestUtils.ParseActivityTime(edmParserNode.Exp2, out startTime);
						break;
					case RESTFilterType.newerthan:
						flag = isClientActivities && ActivityRestUtils.ParseActivityTime(edmParserNode.Exp2, out endTime);
						break;
					default:
						flag = false;
						break;
					}
				}
				else
				{
					flag = false;
				}
			}
			if (startTime != SPActivityAccessor.InvalidActivityTime && endTime != SPActivityAccessor.InvalidActivityTime && startTime > endTime)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x001C3D9C File Offset: 0x001C1F9C
		internal static SPActivityQuery GetSPActivityQueryFromRESTfulOperationContext(RESTfulOperationContext curRestCtx)
		{
			int? num = null;
			DateTime invalidActivityTime = SPActivityAccessor.InvalidActivityTime;
			DateTime invalidActivityTime2 = SPActivityAccessor.InvalidActivityTime;
			SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;
			SPActivityAccessor.SPActivityTypeSQLExternal spactivityTypeSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;
			int num2 = 0;
			bool flag = false;
			bool flag2 = false;
			string text = null;
			if (ActivityRestUtils.EnableClientActivitiesStorage && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileGetClientActivities))
			{
				ActivityRestUtils.GetQueryParams(RESTfulOperationContext.Current, out invalidActivityTime, out invalidActivityTime2, out spactivityTypeSQLInternal, out spactivityTypeSQLExternal, out num2, out flag, out flag2, out text, 250, false);
			}
			else
			{
				int num3 = 250;
				if (curRestCtx != null && curRestCtx.Query != null)
				{
					num = curRestCtx.Query.QueryableExpression.Take;
					text = curRestCtx.Query.QueryableExpression.SkipToken;
					if (curRestCtx.Query.QueryableExpression.OrderBys != null && !ActivityRestUtils.ParseODataOrderBy(curRestCtx, out flag))
					{
						throw new NotSupportedException("Only time is a supported $orderby");
					}
					if (curRestCtx.Query.QueryableExpression.Filter != null && !ActivityRestUtils.ParseODataFilter(curRestCtx, out invalidActivityTime, out invalidActivityTime2, out spactivityTypeSQLInternal, out spactivityTypeSQLExternal, out flag2, false))
					{
						throw new NotSupportedException("Failed to parse $filter");
					}
				}
				num2 = ((num != null && num.Value < num3) ? num.Value : num3);
			}
			SPActivityToken spactivityToken = (SPActivityToken.IsValid(ref text, true) ? new SPActivityToken(text) : new SPActivityToken());
			return new SPActivityQuery
			{
				ActivityTypeMaskSQLExternal = spactivityTypeSQLExternal,
				ActivityTypeMaskSQLInternal = spactivityTypeSQLInternal,
				ObjectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All,
				FetchLimit = num2,
				ActivityTimeStart = invalidActivityTime,
				ActivityTimeEnd = invalidActivityTime2,
				IsAscending = flag,
				Token = spactivityToken,
				ByPassTrimming = flag2
			};
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x001C3F40 File Offset: 0x001C2140
		internal static void GetQueryParamsFromWopiRequest(JObject wopiPayload, out DateTime startTime, out DateTime endTime, out int fetchLimit, out bool bIsAscending, out ActivityToken token)
		{
			startTime = ClientActivityAccessor.InvalidActivityTime;
			endTime = ClientActivityAccessor.InvalidActivityTime;
			token = null;
			bIsAscending = false;
			string text = ((wopiPayload["SkipToken"] != null) ? wopiPayload["SkipToken"].ToString() : null);
			fetchLimit = ((wopiPayload["Top"] != null) ? int.Parse(wopiPayload["Top"].ToString()) : 250);
			if (fetchLimit <= 0)
			{
				throw new NotSupportedException("Invalid value for top parameter");
			}
			DateTime dateTime;
			if (wopiPayload["OlderThan"] != null && DateTime.TryParse(wopiPayload["OlderThan"].ToString(), out dateTime))
			{
				startTime = dateTime;
			}
			if (wopiPayload["NewerThan"] != null && DateTime.TryParse(wopiPayload["NewerThan"].ToString(), out dateTime))
			{
				endTime = dateTime;
			}
			if (!string.IsNullOrEmpty(text))
			{
				token = (ClientActivityToken.IsValid(ref text, true) ? new ClientActivityToken(text) : new ClientActivityToken());
			}
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x001C4044 File Offset: 0x001C2244
		internal static void GetQueryParams(RESTfulOperationContext curRestCtx, out DateTime startTime, out DateTime endTime, out int fetchLimit, out bool bIsAscending, out bool bShowHidden, out string skipToken, int maxLimitFromRest = 250, bool isClientActivities = false)
		{
			SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal;
			SPActivityAccessor.SPActivityTypeSQLExternal spactivityTypeSQLExternal;
			ActivityRestUtils.GetQueryParams(curRestCtx, out startTime, out endTime, out spactivityTypeSQLInternal, out spactivityTypeSQLExternal, out fetchLimit, out bIsAscending, out bShowHidden, out skipToken, maxLimitFromRest, isClientActivities);
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x001C4068 File Offset: 0x001C2268
		internal static void GetQueryParams(RESTfulOperationContext curRestCtx, out DateTime startTime, out DateTime endTime, out SPActivityAccessor.SPActivityTypeSQLInternal activityTypeInternal, out SPActivityAccessor.SPActivityTypeSQLExternal activityTypeExternal, out int fetchLimit, out bool bIsAscending, out bool bShowHidden, out string skipToken, int maxLimitFromRest = 250, bool isClientActivities = false)
		{
			if (curRestCtx == null)
			{
				ULS.SendTraceTag(35726983U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetQueryParams: Invalid curRestCtx");
				throw new UnauthorizedAccessException("GetQueryParams.curRestCtx is null.");
			}
			startTime = ClientActivityAccessor.InvalidActivityTime;
			endTime = ClientActivityAccessor.InvalidActivityTime;
			activityTypeInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;
			activityTypeExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;
			int? num = null;
			bIsAscending = false;
			bShowHidden = false;
			skipToken = null;
			if (curRestCtx.Query != null)
			{
				num = curRestCtx.Query.QueryableExpression.Take;
				skipToken = curRestCtx.Query.QueryableExpression.SkipToken;
				if (curRestCtx.Query.QueryableExpression.OrderBys != null && !ActivityRestUtils.ParseODataOrderBy(curRestCtx, out bIsAscending))
				{
					throw new NotSupportedException("Only time is a supported $orderby");
				}
				if (curRestCtx.Query.QueryableExpression.Filter != null && !ActivityRestUtils.ParseODataFilter(curRestCtx, out startTime, out endTime, out activityTypeInternal, out activityTypeExternal, out bShowHidden, isClientActivities))
				{
					throw new NotSupportedException("Failed to parse $filter");
				}
			}
			fetchLimit = ((num != null && num.Value < maxLimitFromRest) ? num.Value : maxLimitFromRest);
		}

		// Token: 0x0400135B RID: 4955
		public const int MaxNoOfEntriesToRequest = 250;

		// Token: 0x0400135C RID: 4956
		public const int MaxNoOfClientActivityEntriesToRequest = 250;

		// Token: 0x0400135D RID: 4957
		internal static readonly Guid scanLimitBugFix = new Guid("0CCF1E32-9DEF-4F6F-BC0D-6C668BF841D3");

		// Token: 0x0400135E RID: 4958
		internal static readonly Guid EnableClientActivitiesStorageKillSwitch = new Guid("F6B7012A-815E-478C-A2AE-518C84F63402");
	}
}
