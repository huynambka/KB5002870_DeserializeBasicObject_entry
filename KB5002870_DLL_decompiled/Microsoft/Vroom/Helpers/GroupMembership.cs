using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Cil;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

internal class GroupMembership
{
	protected string GroupMembershipPreferHeaderValue = "exchange.behavior=\"OfficeGraph\"";

	protected string GroupMembershipPath = "/api/beta/me/groupmembershiptoken";

	protected ItemToItemBase ItemToItem { get; private set; }

	protected TaskManagerErrorData TaskManagerErrorData { get; private set; }

	internal GroupMembership(ItemToItemBase itemToItem, TaskManagerErrorData taskManagerErrorData)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemToItem, "itemToItem");
		ObjectExtensions.ThrowIfArgumentNull((object)taskManagerErrorData, "itemToItemErrorData");
		ItemToItem = itemToItem;
		TaskManagerErrorData = taskManagerErrorData;
	}

	internal async Task<bool> FetchGroupMembershipToken(CancellationToken cancellationToken)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)cancellationToken, "cancellationToken");
		try
		{
			string httpResponse = await ItemToItemHelper.SendHttpRequestToExo(outlookTimeZone: AnalyticsHelper.ExtractMsTimezoneHeader(((ODataQueryOptions)ItemToItem.QueryOptions).Request.Headers), xAnchorMailbox: string.Format(AnalyticsHelper.MailboxIdTemplate, ItemToItem.SiteId.ToString(), ItemToItem.TenantId.ToString()), properties: new Dictionary<string, object>(), requestMethod: "GET", requestBody: null, requestContentType: "application/json", path: GroupMembershipPath, queryString: "", credentials: ItemToItem.CredentialForSession, preferHeaderValue: GroupMembershipPreferHeaderValue, mailboxMapperCacheKey: ItemToItem.SiteId.ToString(), parentOperation: NullableEnum.op_Implicit((Enum)(object)(SPOperationId)30), errorData: TaskManagerErrorData);
			ItemToItem.GroupMembershipToken = await ParseGroupMembershipTokenFromExo(httpResponse);
			if (string.IsNullOrEmpty(ItemToItem.GroupMembershipToken))
			{
				TaskManagerErrorData.ErrorCode = ItemToItemGroupMembershipErrorCodes.GroupMembershipToken_NullOrEmptyString.ToString();
				TaskManagerErrorData.AppendToErrorInfo(" GroupMembershipToken is either null or empty string.");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			if (TaskManagerErrorData.ErrorCode == null)
			{
				TaskManagerErrorData.ErrorCode = string.Concat(ItemToItemGroupMembershipErrorCodes.GroupMembership_InternalError, "_", ex.GetType());
			}
			TaskManagerErrorData.AppendToErrorInfo(" Exception = " + ex);
			ULS.SendTraceTag(36573323u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "SPO SiteId = {0} - SPO TenantId {1} : Exception {2}", new object[3] { ItemToItem.SiteId, ItemToItem.TenantId, ex });
			throw;
		}
	}

	private Task<string> ParseGroupMembershipTokenFromExo(string response)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		string result = string.Empty;
		JObject val = (JObject)JsonConvert.DeserializeObject(response);
		if (val == null)
		{
			TaskManagerErrorData.AppendToErrorInfo(" de-serialized substrate response jobject is null.");
		}
		else
		{
			JToken val2 = val["Token"];
			if (val2 != null)
			{
				result = ((object)val2).ToString();
			}
			else
			{
				TaskManagerErrorData.AppendToErrorInfo(" Subtrate response doesn't have Token field.");
			}
		}
		return Task.FromResult(result);
	}
}
