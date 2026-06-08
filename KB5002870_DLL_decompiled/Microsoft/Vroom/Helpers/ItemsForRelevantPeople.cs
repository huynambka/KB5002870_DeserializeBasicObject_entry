using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

internal class ItemsForRelevantPeople
{
	private static readonly string SubtrateUriPrefixString = "https://substrate.office.com/";

	protected string UserBatchPathPrefix = "/api/beta/users('{0}')/$batch";

	private static readonly string ItemsForRelevantPeoplePreferHeaderValue = "odata.continue-on-error,exchange.behavior=\"FilesRead,ExtensionsAsCvt,officegraphinsights,officegraph,EhamJitProvisioning\"";

	private static readonly int MaxFanOutParallelism = 10;

	private static readonly int MaxFanOutParallelismWhenLimitFanOutToFiveKillSwitchActive = 5;

	private static readonly int MaxFanOutParallelismWhenLimitFanOutToOneKillSwitchActive = 1;

	protected ItemToItemBase ItemToItem { get; private set; }

	protected TaskManagerErrorData TaskManagerErrorData { get; private set; }

	private IList<RequestQueryTemplate> FanOutQueryTemplateList { get; set; }

	internal ItemsForRelevantPeople(ItemToItemBase itemToItem, TaskManagerErrorData taskManagerErrorData)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemToItem, "itemToItem");
		ObjectExtensions.ThrowIfArgumentNull((object)taskManagerErrorData, "taskManagerErrorData");
		ItemToItem = itemToItem;
		TaskManagerErrorData = taskManagerErrorData;
		FanOutQueryTemplateList = ItemToItem.FanOutQueryTemplateList;
		ObjectExtensions.ThrowIfArgumentNull((object)FanOutQueryTemplateList, "ItemToItem.FanOutQueryTemplateList");
		ObjectExtensions.ThrowIfArgumentNull((object)ItemToItem.ItemToItemPersonList, "ItemToItem.ItemToItemPersonList");
	}

	internal async Task<bool> FanOut(CancellationToken cancellationToken)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			ObjectExtensions.ThrowIfArgumentNull((object)cancellationToken, "cancellationToken");
			await FanOutDriver(ItemToItem.ItemToItemPersonList, MaxFanOutParallelism, cancellationToken);
			return true;
		}
		catch (Exception ex)
		{
			if (TaskManagerErrorData.ErrorCode == null)
			{
				TaskManagerErrorData.ErrorCode = string.Concat(ItemToItemItemsForRelevantPeopleErrorCodes.ItemsForRelevantPeople_InternalError, "_", ex.GetType());
			}
			TaskManagerErrorData.AppendToErrorInfo(" Exception = " + ex);
			ULS.SendTraceTag(36573324u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "SPO SiteId = {0} - SPO TenantId {1} : Exception {2}", new object[3] { ItemToItem.SiteId, ItemToItem.TenantId, ex });
			throw;
		}
	}

	private async Task FanOutDriver(IList<ItemToItemPerson> itemToItemPersonList, int maxParallel, CancellationToken cancellationToken)
	{
		if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.ItemToItemLimitFanOutToFiveKillSwitch, "3/26/2018", "Analytics item to item feature"))
		{
			maxParallel = MaxFanOutParallelismWhenLimitFanOutToFiveKillSwitchActive;
		}
		if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.ItemToItemLimitFanOutToOneKillSwitch, "3/26/2018", "Analytics item to item feature"))
		{
			maxParallel = MaxFanOutParallelismWhenLimitFanOutToOneKillSwitchActive;
		}
		IList<Task> globalTaskList = new List<Task>();
		IList<Task> executingTaskList = new List<Task>(maxParallel);
		foreach (ItemToItemPerson itemToItemPerson in itemToItemPersonList)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				TaskManagerErrorData.ErrorCode = "Cancelled";
				cancellationToken.ThrowIfCancellationRequested();
			}
			Task temptask = GetItemsViaBatchCallForItemToItemPerson(itemToItemPerson);
			globalTaskList.Add(temptask);
			executingTaskList.Add(temptask);
			if (executingTaskList.Count != maxParallel)
			{
				continue;
			}
			await Task.WhenAny(executingTaskList);
			IList<Task> newExecutingTaskList = new List<Task>(maxParallel);
			foreach (Task item in executingTaskList)
			{
				if (!item.IsCompleted)
				{
					newExecutingTaskList.Add(item);
				}
			}
			executingTaskList = newExecutingTaskList;
		}
		try
		{
			await Task.WhenAll(globalTaskList);
		}
		catch (Exception)
		{
		}
	}

	private async Task GetItemsViaBatchCallForItemToItemPerson(ItemToItemPerson itemToItemPerson)
	{
		IncomingRequestQosEvent monitor = ItemToItem.CreateQosEvent((SPOperationId)50);
		string targetMailbox = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[2]
		{
			itemToItemPerson.RankedPerson.UserAADId,
			ItemToItem.TenantId
		});
		TaskManagerErrorData errorDataForThisBatch = new TaskManagerErrorData();
		try
		{
			Dictionary<string, string> loggingProperties = new Dictionary<string, string>();
			GroupMembershipToken groupMembershipToken = new GroupMembershipToken
			{
				Token = ItemToItem.GroupMembershipToken
			};
			Request patchRequest = new Request.Builder(DataProvider.Substrate, "Patch_GroupMembershipToken").Uri(SubtrateUriPrefixString, QueryTemplates.UserGroupMembershipTokenTemplate, targetMailbox).Patch(JsonConvert.SerializeObject((object)groupMembershipToken)).TargetMailboxOid(targetMailbox)
				.LoggingProperties(loggingProperties)
				.Build();
			IList<Request> batchSubRequestList = new List<Request> { patchRequest };
			for (int i = 0; i < FanOutQueryTemplateList.Count; i++)
			{
				Request item = new Request.Builder(DataProvider.Substrate, "FanOutQueryTemplate" + (i + 1)).Uri(SubtrateUriPrefixString, FanOutQueryTemplateList[i], targetMailbox).TargetMailboxOid(targetMailbox).LoggingProperties(loggingProperties)
					.Build();
				batchSubRequestList.Add(item);
			}
			string batchSeparatorString = ODataBatchRequestUtils.GetBatchSeparator(Guid.NewGuid());
			string httpResponse = await ItemToItemHelper.SendHttpRequestToExo(requestBody: ODataBatchRequestUtils.CreateBatchRequestContent(batchSubRequestList, batchSeparatorString), requestContentType: ODataBatchRequestUtils.GetBatchContentTypeString(batchSeparatorString), outlookTimeZone: AnalyticsHelper.ExtractMsTimezoneHeader(((ODataQueryOptions)ItemToItem.QueryOptions).Request.Headers), path: string.Format(UserBatchPathPrefix, targetMailbox), properties: new Dictionary<string, object>(), requestMethod: "POST", queryString: "", credentials: ItemToItem.CredentialForSession, xAnchorMailbox: targetMailbox, preferHeaderValue: ItemsForRelevantPeoplePreferHeaderValue, mailboxMapperCacheKey: ItemToItem.SiteId.ToString(), parentOperation: NullableEnum.op_Implicit((Enum)(object)(SPOperationId)51), errorData: errorDataForThisBatch);
			if (string.IsNullOrEmpty(httpResponse))
			{
				errorDataForThisBatch.AppendToErrorInfo(targetMailbox + " got empty http response. ");
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "NullOrEmptyHttpResponse", errorDataForThisBatch.GetErrorInfo());
				return;
			}
			BatchResponseSplitter batchResponseSplitter = new BatchResponseSplitter(httpResponse);
			string[] operationResults = batchResponseSplitter.Content.ToArray();
			if (operationResults.Count() != batchSubRequestList.Count)
			{
				errorDataForThisBatch.AppendToErrorInfo(string.Format(CultureInfo.InvariantCulture, "{0} : Batch sub-request count {1} != batch sub-response count {2}", new object[3] { targetMailbox, batchSubRequestList.Count, operationResults.Length }));
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "BatchSubOperationResponsesMisMatch", errorDataForThisBatch.GetErrorInfo());
				return;
			}
			IList<JObject> jObjectList;
			bool result = await ParseBatchResponseAndDeserializeJson(targetMailbox, operationResults, out jObjectList, errorDataForThisBatch);
			itemToItemPerson.RelevantItemsJObjectList = jObjectList;
			if (result)
			{
				if (jObjectList != null)
				{
					if (jObjectList.Count == batchSubRequestList.Count - 1)
					{
						ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, "Success", errorDataForThisBatch.GetErrorInfo());
					}
					else
					{
						ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "DeserializedJObjectCountNotEqualToSubRequestCount", errorDataForThisBatch.GetErrorInfo());
					}
				}
				else
				{
					ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "JObjectListNull", errorDataForThisBatch.GetErrorInfo());
				}
			}
			else
			{
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "AtLeastOneDeserializationFailed", errorDataForThisBatch.GetErrorInfo());
			}
		}
		catch (Exception ex)
		{
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "InternalError_" + ex.GetType(), string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2]
			{
				ex,
				errorDataForThisBatch.GetErrorInfo()
			}));
			ULS.SendTraceTag(36573327u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "TargetMailBox = {0} : Exception = {1}", new object[2] { targetMailbox, ex });
		}
	}

	private Task<bool> ParseBatchResponseAndDeserializeJson(string targetMailbox, string[] operationResults, out IList<JObject> jObjectList, TaskManagerErrorData errorDataForThisBatch)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		string text = operationResults[0];
		IncomingRequestQosEvent monitor = ItemToItem.CreateQosEvent((SPOperationId)56);
		if (text == null || text.IndexOf("{\"@odata.context", StringComparison.InvariantCultureIgnoreCase) < 0)
		{
			errorDataForThisBatch.AppendToErrorInfo("Patch response isn't right :" + text);
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "Failed");
		}
		else
		{
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, "Succeeded");
		}
		jObjectList = new List<JObject>(operationResults.Length);
		bool result = true;
		for (int i = 1; i < operationResults.Length; i++)
		{
			errorDataForThisBatch.AppendToErrorInfo(string.Format(CultureInfo.InvariantCulture, "Payload {0} : ", new object[1] { i }));
			IncomingRequestQosEvent monitor2 = ItemToItem.CreateQosEvent((SPOperationId)57);
			try
			{
				string text2 = operationResults[i];
				if (text2 == null || text2.IndexOf("{\"@odata.context", StringComparison.InvariantCultureIgnoreCase) < 0)
				{
					errorDataForThisBatch.AppendToErrorInfo("Response isn't right :" + text2);
					result = false;
					jObjectList.Add(null);
					ItemToItemHelper.LogQosEvent(monitor2, (QosErrorType)2, "Failed");
				}
				else
				{
					JsonSerializerSettings val = new JsonSerializerSettings();
					val.DateParseHandling = (DateParseHandling)0;
					JObject item = (JObject)JsonConvert.DeserializeObject(text2, val);
					errorDataForThisBatch.AppendToErrorInfo("Deserialized");
					jObjectList.Add(item);
					ItemToItemHelper.LogQosEvent(monitor2, (QosErrorType)0, "Succeeded");
				}
			}
			catch (Exception ex)
			{
				result = false;
				jObjectList.Add(null);
				string text3 = string.Format(CultureInfo.InvariantCulture, "{0} response parsing threw {1}", new object[2] { targetMailbox, ex });
				errorDataForThisBatch.AppendToErrorInfo(text3);
				ULS.SendTraceTag(36709582u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, text3);
				text3 = string.Format(CultureInfo.InvariantCulture, "{0} - Payload  {1}", new object[2]
				{
					targetMailbox,
					operationResults[i]
				});
				errorDataForThisBatch.AppendToErrorInfo(text3);
				ULS.SendTraceTag(36709583u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, text3);
				ItemToItemHelper.LogQosEvent(monitor2, (QosErrorType)2, ex.GetType().ToString());
			}
		}
		return Task.FromResult(result);
	}
}
