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

namespace Microsoft.SharePoint.Activities;

internal static class ActivityRestUtils
{
	public const int MaxNoOfEntriesToRequest = 250;

	public const int MaxNoOfClientActivityEntriesToRequest = 250;

	internal static readonly Guid scanLimitBugFix = new Guid("0CCF1E32-9DEF-4F6F-BC0D-6C668BF841D3");

	internal static readonly Guid EnableClientActivitiesStorageKillSwitch = new Guid("F6B7012A-815E-478C-A2AE-518C84F63402");

	internal static bool EnableClientActivitiesStorage => !SPKillSwitch.IsActivated(EnableClientActivitiesStorageKillSwitch, "01/05/2018", "SPActivityAccessor.EnableClientActivitiesStorageKillSwitch");

	private static bool ParseODataOrderBy(RESTfulOperationContext curRestCtx, out bool isAscending)
	{
		bool result = true;
		isAscending = false;
		if (curRestCtx.Query.QueryableExpression.OrderBys != null)
		{
			if (curRestCtx.Query.QueryableExpression.OrderBys.Count == 1 && curRestCtx.Query.QueryableExpression.OrderBys[0].Exp1.Value.ToLower() == "time")
			{
				isAscending = curRestCtx.Query.QueryableExpression.OrderBys[0].TokenType == Tokens.Asc;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private static bool ParseActivityType(EdmParserNode node, out SPActivityAccessor.SPActivityTypeSQLInternal resultActivityTypeInternal, out SPActivityAccessor.SPActivityTypeSQLExternal resultActivityTypeExternal)
	{
		resultActivityTypeInternal = SPActivityAccessor.SPActivityTypeSQLInternal.None;
		resultActivityTypeExternal = SPActivityAccessor.SPActivityTypeSQLExternal.None;
		bool result = true;
		if (node.ValueObject.GetType() != typeof(string))
		{
			result = false;
		}
		else
		{
			string text = (string)node.ValueObject;
			IEnumerable<string> enumerable = from t in text.Split(',')
				select t.TrimStart().TrimEnd().ToLower();
			foreach (string item in enumerable)
			{
				RESTActivityType rESTActivityType = RESTActivityType.none;
				try
				{
					rESTActivityType = (RESTActivityType)Enum.Parse(typeof(RESTActivityType), item);
				}
				catch (Exception)
				{
					result = false;
					return result;
				}
				switch (rESTActivityType)
				{
				case RESTActivityType.create:
					resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Add;
					break;
				case RESTActivityType.edit:
					resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
					break;
				case RESTActivityType.rename:
					resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Rename;
					break;
				case RESTActivityType.delete:
					resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem;
					break;
				case RESTActivityType.move:
					resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.MoveAwayChild;
					resultActivityTypeInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.MoveInto;
					break;
				default:
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private static bool ParseActivityTime(EdmParserNode node, out DateTime time)
	{
		time = SPActivityAccessor.InvalidActivityTime;
		bool result = true;
		if (node.ValueObject.GetType() != typeof(DateTime))
		{
			result = false;
		}
		else
		{
			time = (DateTime)node.ValueObject;
		}
		return result;
	}

	private static bool ParseShowHidden(EdmParserNode node, out bool bShowHidden)
	{
		bShowHidden = false;
		bool result = true;
		string text = (string)node.ValueObject;
		if (!string.IsNullOrEmpty(text) && (string.Compare(text, "1", StringComparison.InvariantCultureIgnoreCase) == 0 || string.Compare(text, "true", StringComparison.InvariantCultureIgnoreCase) == 0))
		{
			bShowHidden = true;
		}
		return result;
	}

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
				RESTFilterType rESTFilterType = RESTFilterType.none;
				try
				{
					rESTFilterType = (RESTFilterType)Enum.Parse(typeof(RESTFilterType), edmParserNode.Exp1.Value.ToLower());
				}
				catch (Exception)
				{
					return false;
				}
				flag = rESTFilterType switch
				{
					RESTFilterType.action => ParseActivityType(edmParserNode.Exp2, out activityTypeInternal, out activityTypeExternal), 
					RESTFilterType.starttime => !isClientActivities && ParseActivityTime(edmParserNode.Exp2, out startTime), 
					RESTFilterType.olderthan => isClientActivities && ParseActivityTime(edmParserNode.Exp2, out startTime), 
					RESTFilterType.endtime => !isClientActivities && ParseActivityTime(edmParserNode.Exp2, out endTime), 
					RESTFilterType.newerthan => isClientActivities && ParseActivityTime(edmParserNode.Exp2, out endTime), 
					RESTFilterType.showhidden => ParseShowHidden(edmParserNode.Exp2, out bShowHidden), 
					_ => false, 
				};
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

	internal static SPActivityQuery GetSPActivityQueryFromRESTfulOperationContext(RESTfulOperationContext curRestCtx)
	{
		int? num = null;
		DateTime startTime = SPActivityAccessor.InvalidActivityTime;
		DateTime endTime = SPActivityAccessor.InvalidActivityTime;
		SPActivityAccessor.SPActivityTypeSQLInternal activityTypeInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;
		SPActivityAccessor.SPActivityTypeSQLExternal activityTypeExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;
		int fetchLimit = 0;
		bool isAscending = false;
		bool bShowHidden = false;
		string skipToken = null;
		if (EnableClientActivitiesStorage && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileGetClientActivities))
		{
			GetQueryParams(RESTfulOperationContext.Current, out startTime, out endTime, out activityTypeInternal, out activityTypeExternal, out fetchLimit, out isAscending, out bShowHidden, out skipToken);
		}
		else
		{
			int num2 = 250;
			if (curRestCtx != null && curRestCtx.Query != null)
			{
				num = curRestCtx.Query.QueryableExpression.Take;
				skipToken = curRestCtx.Query.QueryableExpression.SkipToken;
				if (curRestCtx.Query.QueryableExpression.OrderBys != null && !ParseODataOrderBy(curRestCtx, out isAscending))
				{
					throw new NotSupportedException("Only time is a supported $orderby");
				}
				if (curRestCtx.Query.QueryableExpression.Filter != null && !ParseODataFilter(curRestCtx, out startTime, out endTime, out activityTypeInternal, out activityTypeExternal, out bShowHidden))
				{
					throw new NotSupportedException("Failed to parse $filter");
				}
			}
			fetchLimit = ((num.HasValue && num.Value < num2) ? num.Value : num2);
		}
		SPActivityToken token = (SPActivityToken.IsValid(ref skipToken, isUrlSafe: true) ? new SPActivityToken(skipToken) : new SPActivityToken());
		SPActivityQuery sPActivityQuery = new SPActivityQuery();
		sPActivityQuery.ActivityTypeMaskSQLExternal = activityTypeExternal;
		sPActivityQuery.ActivityTypeMaskSQLInternal = activityTypeInternal;
		sPActivityQuery.ObjectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All;
		sPActivityQuery.FetchLimit = fetchLimit;
		sPActivityQuery.ActivityTimeStart = startTime;
		sPActivityQuery.ActivityTimeEnd = endTime;
		sPActivityQuery.IsAscending = isAscending;
		sPActivityQuery.Token = token;
		sPActivityQuery.ByPassTrimming = bShowHidden;
		return sPActivityQuery;
	}

	internal static void GetQueryParamsFromWopiRequest(JObject wopiPayload, out DateTime startTime, out DateTime endTime, out int fetchLimit, out bool bIsAscending, out ActivityToken token)
	{
		startTime = ClientActivityAccessor.InvalidActivityTime;
		endTime = ClientActivityAccessor.InvalidActivityTime;
		token = null;
		bIsAscending = false;
		string token2 = ((wopiPayload["SkipToken"] != null) ? ((object)wopiPayload["SkipToken"]).ToString() : null);
		fetchLimit = ((wopiPayload["Top"] != null) ? int.Parse(((object)wopiPayload["Top"]).ToString()) : 250);
		if (fetchLimit <= 0)
		{
			throw new NotSupportedException("Invalid value for top parameter");
		}
		if (wopiPayload["OlderThan"] != null && DateTime.TryParse(((object)wopiPayload["OlderThan"]).ToString(), out var result))
		{
			startTime = result;
		}
		if (wopiPayload["NewerThan"] != null && DateTime.TryParse(((object)wopiPayload["NewerThan"]).ToString(), out result))
		{
			endTime = result;
		}
		if (!string.IsNullOrEmpty(token2))
		{
			token = (ClientActivityToken.IsValid(ref token2, isUrlSafe: true) ? new ClientActivityToken(token2) : new ClientActivityToken());
		}
	}

	internal static void GetQueryParams(RESTfulOperationContext curRestCtx, out DateTime startTime, out DateTime endTime, out int fetchLimit, out bool bIsAscending, out bool bShowHidden, out string skipToken, int maxLimitFromRest = 250, bool isClientActivities = false)
	{
		GetQueryParams(curRestCtx, out startTime, out endTime, out var _, out var _, out fetchLimit, out bIsAscending, out bShowHidden, out skipToken, maxLimitFromRest, isClientActivities);
	}

	internal static void GetQueryParams(RESTfulOperationContext curRestCtx, out DateTime startTime, out DateTime endTime, out SPActivityAccessor.SPActivityTypeSQLInternal activityTypeInternal, out SPActivityAccessor.SPActivityTypeSQLExternal activityTypeExternal, out int fetchLimit, out bool bIsAscending, out bool bShowHidden, out string skipToken, int maxLimitFromRest = 250, bool isClientActivities = false)
	{
		if (curRestCtx == null)
		{
			ULS.SendTraceTag(35726983u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetQueryParams: Invalid curRestCtx");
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
			if (curRestCtx.Query.QueryableExpression.OrderBys != null && !ParseODataOrderBy(curRestCtx, out bIsAscending))
			{
				throw new NotSupportedException("Only time is a supported $orderby");
			}
			if (curRestCtx.Query.QueryableExpression.Filter != null && !ParseODataFilter(curRestCtx, out startTime, out endTime, out activityTypeInternal, out activityTypeExternal, out bShowHidden, isClientActivities))
			{
				throw new NotSupportedException("Failed to parse $filter");
			}
		}
		fetchLimit = ((num.HasValue && num.Value < maxLimitFromRest) ? num.Value : maxLimitFromRest);
	}
}
