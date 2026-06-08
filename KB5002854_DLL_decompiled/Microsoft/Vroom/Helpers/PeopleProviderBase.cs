using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Helpers;

internal abstract class PeopleProviderBase
{
	protected static char[] TestRelevantPeopleHeaderDelimiter = new char[1] { ',' };

	protected static string TestRelevantPeopleKey = "TestRelevantPeople";

	internal ConcurrentDictionary<string, RankedPerson> RelevantPeople = new ConcurrentDictionary<string, RankedPerson>();

	internal ItemToItemBase ItemtoItem { get; set; }

	internal abstract Task<bool> GetRelevantPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken);

	protected virtual async Task<bool> GetItemViewers(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		bool operationStatus = true;
		try
		{
			ItemActivityStat allTime = await RelevantPeopleHelper.RetrieveActivityStatsAsync(isSiteApi: false, ItemtoItem.SiteId, ItemtoItem.WebId, ItemtoItem.ListId, ItemtoItem.ItemId, ItemtoItem.TenantId, "AllTimeAnalyticsStats", ItemtoItem.ISPWeb.WebTemplateId, ItemtoItem.GroupId, ((ODataQueryOptions)ItemtoItem.QueryOptions).Request, ItemtoItem.ISPWeb, null, ItemtoItem.CredentialForSession);
			if (allTime.Activities != null)
			{
				foreach (ItemActivity activity in allTime.Activities)
				{
					if (activity.Actor != null && activity.Actor.User != null)
					{
						string id = activity.Actor.User.Id;
						if (!UpdateRelevantPeopleDictionary(id, PersonRole.ItemViewer))
						{
							RankedPerson rankedPerson = new RankedPerson();
							rankedPerson.Email = activity.Actor.User.Email;
							rankedPerson.DisplayName = activity.Actor.User.DisplayName;
							rankedPerson.UserAADId = id;
							rankedPerson.Roles = PersonRole.ItemViewer;
							rankedPerson.LastViewedDateTime = activity.ActivityDateTime;
							RelevantPeople.TryAdd(id.ToLower(), rankedPerson);
						}
					}
				}
				if (RelevantPeople.Count == 0)
				{
					errorData.ErrorCode = string.Format("{0}:{1}", PeopleProviderErrorCodes.PeopleProvider_GetItemViewers_NoPeopleFound.ToString(), "Activities.Actor or Activity.users are null");
					errorData.AppendToErrorInfo(" GetItemViewers Activities retrieved = " + allTime.Activities.Count);
					ULS.SendTraceTag(36778394u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPO SiteId = {0} - SPO TenantId {1} :GetItemViewers {2}", new object[3] { ItemtoItem.SiteId, ItemtoItem.TenantId, "Activities.Actor or Activity.users are null" });
				}
			}
			else
			{
				errorData.ErrorCode = PeopleProviderErrorCodes.PeopleProvider_GetItemViewers_NoActivitiesFound.ToString();
			}
		}
		catch (Exception ex)
		{
			errorData.ErrorCode = $"{PeopleProviderErrorCodes.PeopleProvider_GetItemViewers_Failed.ToString()}:{ex.GetType().ToString()}";
			errorData.AppendToErrorInfo(" GetItemViewers Exception = " + ex);
			ULS.SendTraceTag(36778395u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "SPO SiteId = {0} - SPO TenantId {1} :GetItemViewers Exception {2}", new object[3] { ItemtoItem.SiteId, ItemtoItem.TenantId, ex });
			operationStatus = false;
		}
		return operationStatus;
	}

	protected virtual Task<bool> GetTrendingPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		return Task.FromResult(result: true);
	}

	protected virtual Task<bool> GetManagerChain(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		return Task.FromResult(result: true);
	}

	protected virtual void GetTestRelevantPeopleOverrideFromRequestHeaders(string relevantPeople)
	{
		try
		{
			string[] array = relevantPeople.Split(TestRelevantPeopleHeaderDelimiter);
			string[] array2 = array;
			foreach (string text in array2)
			{
				RankedPerson rankedPerson = new RankedPerson();
				rankedPerson.UserAADId = text.Trim();
				rankedPerson.RankScore = 1.0;
				rankedPerson.DisplayName = "test";
				rankedPerson.Email = "test@microsoft.com";
				rankedPerson.Roles = PersonRole.ItemViewer;
				RelevantPeople.TryAdd(text, rankedPerson);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36778396u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, ex.ToString());
		}
	}

	private bool UpdateRelevantPeopleDictionary(string userAADID, PersonRole additionalRole)
	{
		bool result = false;
		if (RelevantPeople.ContainsKey(userAADID.ToLower()))
		{
			RelevantPeople[userAADID].Roles = RelevantPeople[userAADID].Roles | additionalRole;
			result = true;
		}
		return result;
	}
}
