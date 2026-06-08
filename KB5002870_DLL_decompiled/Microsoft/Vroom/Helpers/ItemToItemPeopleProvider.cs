using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Vroom.Helpers;

internal class ItemToItemPeopleProvider : PeopleProviderBase
{
	private const int ItemViewerWeight = 500;

	private const int TrendingPersonWeight = 200;

	private const int ManagerChainWeight = 100;

	internal ItemToItemPeopleProvider(ItemToItem itemToItem)
	{
		if (itemToItem == null)
		{
			throw new ArgumentNullException("ItemToItem");
		}
		base.ItemtoItem = itemToItem;
	}

	internal override async Task<bool> GetRelevantPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		bool operationSucceeded = false;
		bool testUsersOverride = false;
		TimeSpan timeout = TimeSpan.FromSeconds(30.0);
		IncomingRequestQosEvent monitor = base.ItemtoItem.CreateQosEvent((SPOperationId)52);
		TaskManager taskManager = new TaskManager((SPOperationId)52, base.ItemtoItem.SiteId, base.ItemtoItem.TenantId);
		HttpContext currentHttpContext = HttpContext.Current;
		if (currentHttpContext != null)
		{
			string text = currentHttpContext.Request.Headers[PeopleProviderBase.TestRelevantPeopleKey];
			if (!string.IsNullOrWhiteSpace(text))
			{
				GetTestRelevantPeopleOverrideFromRequestHeaders(text);
				testUsersOverride = true;
			}
		}
		if (!testUsersOverride)
		{
			Task<TaskManagerOperationStatus> getItemViewersTask = taskManager.PerformTaskWithTimeOut(GetItemViewers, timeout, reThrowOperationException: true, (SPOperationId)53);
			try
			{
				Task<TaskManagerOperationStatus[]> combinedTask = Task.WhenAll<TaskManagerOperationStatus>(getItemViewersTask);
				await combinedTask;
			}
			catch (Exception ex)
			{
				string taskErrorStatus = TaskManager.GetTaskErrorStatus("GetItemViewers", getItemViewersTask);
				if (getItemViewersTask.Result != TaskManagerOperationStatus.Succeeded)
				{
					ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, string.Format("{0} + {1}", "PeopleProvider_GetItemViewers_", taskErrorStatus));
					errorData.AppendToErrorInfo($"{PeopleProviderErrorCodes.PeopleProvider_AllDataSources_Failed.ToString()}, {ex.ToString()}");
					return operationSucceeded;
				}
			}
		}
		if (RelevantPeople.Count > 0)
		{
			operationSucceeded = RankPeople();
			if (operationSucceeded)
			{
				string loggedInUserInfo = AnalyticsHelper.GetLoggedInUserInfo(UserInfo.Email);
				StringBuilder stringBuilder = new StringBuilder();
				List<ItemToItemPerson> list = new List<ItemToItemPerson>();
				foreach (RankedPerson value in RelevantPeople.Values)
				{
					if (loggedInUserInfo == null || (!string.IsNullOrEmpty(value.Email) && !string.Equals(loggedInUserInfo, value.Email, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(new ItemToItemPerson(value));
						stringBuilder.Append($"{value.UserAADId}:{value.Email},");
					}
					else
					{
						stringBuilder.Append($"Skipped adding person {value.UserAADId},");
					}
				}
				base.ItemtoItem.ItemToItemPersonList = list;
				string arg = (testUsersOverride ? "RelevantPeople test override applied" : stringBuilder.ToString());
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, "Success", $"People Fetched:{RelevantPeople.Count}, People Recommended:{list.Count}, {arg}");
			}
			else
			{
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, PeopleProviderErrorCodes.PeopleProvider_RankPeople_Failed.ToString());
			}
		}
		else
		{
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, PeopleProviderErrorCodes.PeopleProvider_GetRelevantPeople_NoPeopleFound.ToString(), "No People Fetched");
		}
		return operationSucceeded;
	}

	private bool RankPeople()
	{
		bool result = true;
		IncomingRequestQosEvent monitor = base.ItemtoItem.CreateQosEvent((SPOperationId)58);
		try
		{
			foreach (RankedPerson value in RelevantPeople.Values)
			{
				if ((value.Roles & PersonRole.ItemViewer) == PersonRole.ItemViewer)
				{
					RelevantPeople[value.UserAADId].RelevanceWeight += 500;
				}
				if ((value.Roles & PersonRole.Trending) == PersonRole.Trending)
				{
					RelevantPeople[value.UserAADId].RelevanceWeight += 200;
				}
				if ((value.Roles & PersonRole.ManagerChain) == PersonRole.ManagerChain)
				{
					RelevantPeople[value.UserAADId].RelevanceWeight += 100;
				}
			}
			double average = RelevantPeople.Values.Average((RankedPerson x) => x.RelevanceWeight);
			double num = RelevantPeople.Values.Sum((RankedPerson x) => ((double)x.RelevanceWeight - average) * ((double)x.RelevanceWeight - average));
			double num2 = Math.Sqrt(num / (double)RelevantPeople.Count);
			foreach (RankedPerson value2 in RelevantPeople.Values)
			{
				if (num2 != 0.0)
				{
					RelevantPeople[value2.UserAADId].RankScore = (double)value2.RelevanceWeight - average / num2;
				}
				else
				{
					RelevantPeople[value2.UserAADId].RankScore = 1.0;
				}
			}
			double num3 = RelevantPeople.Values.Min((RankedPerson x) => x.RankScore);
			double num4 = RelevantPeople.Values.Max((RankedPerson x) => x.RankScore);
			double num5 = num4 - num3;
			foreach (RankedPerson value3 in RelevantPeople.Values)
			{
				RelevantPeople[value3.UserAADId].RankScore = ((num5 == 0.0) ? 1.0 : ((RelevantPeople[value3.UserAADId].RankScore - num3) / num5));
			}
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, "Success");
		}
		catch (Exception ex)
		{
			result = false;
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, string.Format("{0} + {1}", "PeopleProvider_RankPeople_Failed", ex.GetType().ToString()), ex.ToString());
		}
		return result;
	}
}
