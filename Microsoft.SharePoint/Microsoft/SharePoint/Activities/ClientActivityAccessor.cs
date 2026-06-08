using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001FC RID: 508
	internal class ClientActivityAccessor : IActivityAccessor
	{
		// Token: 0x06001C20 RID: 7200 RVA: 0x001C4993 File Offset: 0x001C2B93
		internal ClientActivityAccessor(SPFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.m_file = file;
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x001C49D4 File Offset: 0x001C2BD4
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
			this.m_file = item.File;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x001C4A38 File Offset: 0x001C2C38
		internal ClientActivityAccessor(SPFile file, SPActivityQuery query, DateTime endTime)
			: this(file)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.m_fetchLimit = query.FetchLimit;
			this.m_bIsAscending = query.IsAscending;
			if (query.Token != null)
			{
				if ((string)query.Token.ActivityIdStart != ClientActivityAccessor.InvalidActivityId)
				{
					this.m_activityIdStart = query.Token.ActivityIdStart as string;
				}
				this.m_activityTimeStart = query.Token.ActivityTimeStart;
				this.m_activityTimeEnd = endTime;
			}
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x001C4AC4 File Offset: 0x001C2CC4
		public ActivityCreationAttributes AddActivityReturnAttributes(ActivityForStore activityForStore)
		{
			return this.AddActivityReturnAttributes(new List<ActivityForStore> { activityForStore });
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x001C4AF0 File Offset: 0x001C2CF0
		public ActivityCreationAttributes AddActivityReturnAttributes(List<ActivityForStore> activitiesForStore)
		{
			if (activitiesForStore == null || activitiesForStore.Count == 0)
			{
				throw new ArgumentNullException("Invalid argument: activitiesForStore");
			}
			string text = ClientActivityAccessor.InvalidActivityId;
			DateTime dateTime = ClientActivityAccessor.InvalidActivityTime;
			ActivityCreationAttributes activityCreationAttributes;
			try
			{
				ClientActivityForStore clientActivityForStore = activitiesForStore[0] as ClientActivityForStore;
				dateTime = clientActivityForStore.InternalTime;
				text = clientActivityForStore.DeliveryId.ToString();
				ClientActivityStreamHelper.Set(this.m_file, activitiesForStore.ConvertAll<ClientActivityForStore>((ActivityForStore _) => (ClientActivityForStore)_));
				activityCreationAttributes = new ActivityCreationAttributes(dateTime, text);
			}
			catch (SPDuplicateActivityException)
			{
				ULS.SendTraceTag(35726984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Duplicate activity is attempted to be inserted. Skipped insertion.");
				activityCreationAttributes = new ActivityCreationAttributes(dateTime, text)
				{
					CreationResult = ActivityCreationResult.Duplicate
				};
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35726985U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not store activities. Skipped insertion. {0}", new object[] { ex });
				activityCreationAttributes = new ActivityCreationAttributes(dateTime, text)
				{
					CreationResult = ActivityCreationResult.Skipped
				};
			}
			return activityCreationAttributes;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x001C4C0C File Offset: 0x001C2E0C
		internal JObject GetActivitiesResponseAsJObject()
		{
			bool flag = false;
			ActivityToken activityToken;
			JArray activitiesAsJObject = this.GetActivitiesAsJObject(out activityToken, out flag);
			return new JObject(new object[]
			{
				new JProperty("Activities", activitiesAsJObject),
				new JProperty("SkipToken", (activityToken == null) ? null : activityToken.ToString()),
				new JProperty("MoreResultsExist", flag)
			});
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x001C4C70 File Offset: 0x001C2E70
		private JArray GetActivitiesAsJObject(out ActivityToken nextActivityToken, out bool moreResultsExist)
		{
			int num = 0;
			string text = this.m_activityIdStart;
			DateTime dateTime = this.m_activityTimeStart;
			bool flag = false;
			JArray jarray = new JArray();
			while (num < this.m_fetchLimit && !flag)
			{
				if (text != ClientActivityAccessor.InvalidActivityId)
				{
					this.m_activityIdStart = text;
					this.m_activityTimeStart = dateTime;
					text = ClientActivityAccessor.InvalidActivityId;
					dateTime = ClientActivityAccessor.InvalidActivityTime;
				}
				num = this.GetActivitiesInternal(ref jarray, ref text, ref dateTime, ref flag, (long)(this.m_fetchLimit - num));
			}
			nextActivityToken = ((text != ClientActivityAccessor.InvalidActivityId) ? new ClientActivityToken(dateTime, text) : null);
			moreResultsExist = !flag;
			return jarray;
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x001C4D04 File Offset: 0x001C2F04
		private int GetActivitiesInternal(ref JArray currentActivities, ref string lastActivityId, ref DateTime lastActivityTime, ref bool doneWithActivitiesScan, long maxCount = 0L)
		{
			int num = 0;
			bool flag = true;
			JArray jarray = ClientActivityStreamHelper.Get(this.m_file, this.m_activityIdStart, this.m_activityTimeStart, this.m_bIsAscending, this.m_activityTimeEnd, this.m_fetchLimit);
			foreach (JToken jtoken in jarray)
			{
				currentActivities.Add(jtoken);
				num++;
				if (maxCount > 0L && (long)num >= maxCount)
				{
					flag = false;
					break;
				}
			}
			if (num > 0)
			{
				JToken jtoken2 = currentActivities[num - 1];
				if (jtoken2.HasValues)
				{
					lastActivityId = (string)jtoken2["Id"].ToObject(typeof(string));
					lastActivityTime = (DateTime)jtoken2["HostTimestamp"].ToObject(typeof(DateTime));
				}
			}
			if (flag)
			{
				doneWithActivitiesScan = true;
			}
			return num;
		}

		// Token: 0x04001368 RID: 4968
		public const int MaxNoDaysForGetClientActivities = 30;

		// Token: 0x04001369 RID: 4969
		internal static DateTime InvalidActivityTime = DateTime.MinValue;

		// Token: 0x0400136A RID: 4970
		internal static string InvalidActivityId = string.Empty;

		// Token: 0x0400136B RID: 4971
		private SPFile m_file;

		// Token: 0x0400136C RID: 4972
		private int m_fetchLimit;

		// Token: 0x0400136D RID: 4973
		private bool m_bIsAscending;

		// Token: 0x0400136E RID: 4974
		private DateTime m_activityTimeStart = ClientActivityAccessor.InvalidActivityTime;

		// Token: 0x0400136F RID: 4975
		private DateTime m_activityTimeEnd = ClientActivityAccessor.InvalidActivityTime;

		// Token: 0x04001370 RID: 4976
		private string m_activityIdStart = ClientActivityAccessor.InvalidActivityId;
	}
}
