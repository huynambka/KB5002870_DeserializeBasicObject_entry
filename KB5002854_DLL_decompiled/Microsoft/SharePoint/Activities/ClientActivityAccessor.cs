using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities;

internal class ClientActivityAccessor : IActivityAccessor
{
	public const int MaxNoDaysForGetClientActivities = 30;

	internal static DateTime InvalidActivityTime = DateTime.MinValue;

	internal static string InvalidActivityId = string.Empty;

	private SPFile m_file;

	private int m_fetchLimit;

	private bool m_bIsAscending;

	private DateTime m_activityTimeStart = InvalidActivityTime;

	private DateTime m_activityTimeEnd = InvalidActivityTime;

	private string m_activityIdStart = InvalidActivityId;

	internal ClientActivityAccessor(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		m_file = file;
	}

	internal ClientActivityAccessor(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.File == null)
		{
			throw new ArgumentNullException("file");
		}
		m_file = item.File;
	}

	internal ClientActivityAccessor(SPFile file, SPActivityQuery query, DateTime endTime)
		: this(file)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		m_fetchLimit = query.FetchLimit;
		m_bIsAscending = query.IsAscending;
		if (query.Token != null)
		{
			if ((string)query.Token.ActivityIdStart != InvalidActivityId)
			{
				m_activityIdStart = query.Token.ActivityIdStart as string;
			}
			m_activityTimeStart = query.Token.ActivityTimeStart;
			m_activityTimeEnd = endTime;
		}
	}

	public ActivityCreationAttributes AddActivityReturnAttributes(ActivityForStore activityForStore)
	{
		return AddActivityReturnAttributes(new List<ActivityForStore> { activityForStore });
	}

	public ActivityCreationAttributes AddActivityReturnAttributes(List<ActivityForStore> activitiesForStore)
	{
		if (activitiesForStore == null || activitiesForStore.Count == 0)
		{
			throw new ArgumentNullException("Invalid argument: activitiesForStore");
		}
		string activityId = InvalidActivityId;
		DateTime activityTime = InvalidActivityTime;
		try
		{
			ClientActivityForStore clientActivityForStore = activitiesForStore[0] as ClientActivityForStore;
			activityTime = clientActivityForStore.InternalTime;
			activityId = clientActivityForStore.DeliveryId.ToString();
			ClientActivityStreamHelper.Set(m_file, activitiesForStore.ConvertAll((ActivityForStore _) => (ClientActivityForStore)_));
			return new ActivityCreationAttributes(activityTime, activityId);
		}
		catch (SPDuplicateActivityException)
		{
			ULS.SendTraceTag(35726984u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Duplicate activity is attempted to be inserted. Skipped insertion.");
			ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes(activityTime, activityId);
			activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
			return activityCreationAttributes;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(35726985u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not store activities. Skipped insertion. {0}", ex2);
			ActivityCreationAttributes activityCreationAttributes2 = new ActivityCreationAttributes(activityTime, activityId);
			activityCreationAttributes2.CreationResult = ActivityCreationResult.Skipped;
			return activityCreationAttributes2;
		}
	}

	internal JObject GetActivitiesResponseAsJObject()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		bool moreResultsExist = false;
		ActivityToken nextActivityToken;
		JArray activitiesAsJObject = GetActivitiesAsJObject(out nextActivityToken, out moreResultsExist);
		return new JObject(new object[3]
		{
			(object)new JProperty("Activities", (object)activitiesAsJObject),
			(object)new JProperty("SkipToken", (object)nextActivityToken?.ToString()),
			(object)new JProperty("MoreResultsExist", (object)moreResultsExist)
		});
	}

	private JArray GetActivitiesAsJObject(out ActivityToken nextActivityToken, out bool moreResultsExist)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		int num = 0;
		string lastActivityId = m_activityIdStart;
		DateTime lastActivityTime = m_activityTimeStart;
		bool doneWithActivitiesScan = false;
		JArray currentActivities = new JArray();
		while (num < m_fetchLimit && !doneWithActivitiesScan)
		{
			if (lastActivityId != InvalidActivityId)
			{
				m_activityIdStart = lastActivityId;
				m_activityTimeStart = lastActivityTime;
				lastActivityId = InvalidActivityId;
				lastActivityTime = InvalidActivityTime;
			}
			num = GetActivitiesInternal(ref currentActivities, ref lastActivityId, ref lastActivityTime, ref doneWithActivitiesScan, m_fetchLimit - num);
		}
		nextActivityToken = ((lastActivityId != InvalidActivityId) ? new ClientActivityToken(lastActivityTime, lastActivityId) : null);
		moreResultsExist = !doneWithActivitiesScan;
		return currentActivities;
	}

	private int GetActivitiesInternal(ref JArray currentActivities, ref string lastActivityId, ref DateTime lastActivityTime, ref bool doneWithActivitiesScan, long maxCount = 0L)
	{
		int num = 0;
		bool flag = true;
		JArray val = ClientActivityStreamHelper.Get(m_file, m_activityIdStart, m_activityTimeStart, m_bIsAscending, m_activityTimeEnd, m_fetchLimit);
		foreach (JToken item in val)
		{
			currentActivities.Add(item);
			num++;
			if (maxCount > 0 && num >= maxCount)
			{
				flag = false;
				break;
			}
		}
		if (num > 0)
		{
			JToken val2 = currentActivities[num - 1];
			if (val2.HasValues)
			{
				lastActivityId = (string)val2[(object)"Id"].ToObject(typeof(string));
				lastActivityTime = (DateTime)val2[(object)"HostTimestamp"].ToObject(typeof(DateTime));
			}
		}
		if (flag)
		{
			doneWithActivitiesScan = true;
		}
		return num;
	}
}
