using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Activities.Migration;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200179D RID: 6045
	internal class ListItemActivitySerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB0F RID: 64271 RVA: 0x0062A574 File Offset: 0x00628774
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.GetDataFromDataSet(obj, info, context);
		}

		// Token: 0x0600FB10 RID: 64272 RVA: 0x0062A5A4 File Offset: 0x006287A4
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPListItem splistItem = obj as SPListItem;
			if (splistItem == null)
			{
				throw new ArgumentNullException("obj");
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			ArrayList arrayList = null;
			if (base.InfoHelper.Contains("Activities"))
			{
				arrayList = base.InfoHelper.Info.GetValue("Activities", typeof(ArrayList)) as ArrayList;
			}
			if (arrayList == null)
			{
				return null;
			}
			ULS.SendTraceTag(34964250U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Adding {0} activities of list item {1}", new object[] { arrayList.Count, splistItem.UniqueId });
			try
			{
				List<ActivityExportImportData> list = new List<ActivityExportImportData>();
				foreach (object obj2 in arrayList)
				{
					ActivityExportImportData activityExportImportData = this.DeserializeActivity(splistItem, (SerializationInfo)obj2);
					list.Add(activityExportImportData);
				}
				ActivityExportImportData activityExportImportData2 = new ActivityExportImportData();
				activityExportImportData2.Id = SPActivityAccessor.InvalidActivityId;
				activityExportImportData2.Time = DateTime.UtcNow;
				activityExportImportData2.Type = 128L;
				activityExportImportData2.ObjectType = 8;
				if (splistItem.Web != null && base.ImportSettings.UserToken != null)
				{
					string claimsUserLoginName = base.ImportSettings.UserToken.GetClaimsUserLoginName();
					SPUser byLoginNoThrow = splistItem.Web.SiteUsers.GetByLoginNoThrow(claimsUserLoginName);
					if (byLoginNoThrow != null)
					{
						activityExportImportData2.UserId = byLoginNoThrow.ID;
					}
					else if (splistItem.Web.CurrentUser != null)
					{
						activityExportImportData2.UserId = splistItem.Web.CurrentUser.ID;
					}
				}
				else
				{
					activityExportImportData2.UserId = SPActivityAccessor.DefaultUserId;
				}
				string exportObjectRootLevelUrl = base.ImportObjectManager.ExportObjectRootLevelUrl;
				if (!string.IsNullOrEmpty(exportObjectRootLevelUrl))
				{
					activityExportImportData2.Url0 = SPResourcePath.FromDecodedUrl(exportObjectRootLevelUrl).DecodedUrl;
				}
				else
				{
					activityExportImportData2.Url0 = SPResourcePath.DirectorySeparator.DecodedUrl;
				}
				list.Add(activityExportImportData2);
				bool flag = false;
				for (int i = 0; i < list.Count; i += this.ActivitiesImportBatchSize)
				{
					int num = Math.Min(this.ActivitiesImportBatchSize, list.Count - i);
					List<ActivityExportImportData> range = list.GetRange(i, num);
					if (!flag)
					{
						SPActivityAccessor.ImportActivities(splistItem, range, true);
						flag = true;
					}
					else
					{
						SPActivityAccessor.ImportActivities(splistItem, range, false);
					}
				}
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600FB11 RID: 64273 RVA: 0x0062A85C File Offset: 0x00628A5C
		private ActivityExportImportData DeserializeActivity(SPListItem listItem, SerializationInfo info)
		{
			ActivityExportImportData activityExportImportData = new ActivityExportImportData();
			new SerializationInfoHelper(info);
			string @string = info.GetString("Value");
			activityExportImportData = JsonConvert.DeserializeObject<ActivityExportImportData>(@string);
			SPUser spuser = base.ImportObjectManager.GetUser(listItem.Web, activityExportImportData.UserId);
			if (spuser == null)
			{
				ULS.SendTraceTag(34964251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get user for Activity.");
				activityExportImportData.UserId = SPActivityAccessor.DefaultUserId;
			}
			else
			{
				activityExportImportData.UserId = spuser.ID;
			}
			if (activityExportImportData.Audience != null && activityExportImportData.Audience.Count > 0)
			{
				foreach (ActivityPeopleExportImportData activityPeopleExportImportData in activityExportImportData.Audience)
				{
					if (activityPeopleExportImportData.UserId > SPActivityAccessor.DefaultUserId)
					{
						spuser = base.ImportObjectManager.GetUser(listItem.Web, activityPeopleExportImportData.UserId);
						if (spuser == null)
						{
							ULS.SendTraceTag(34964252U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get user for ActivityPeople.");
							activityPeopleExportImportData.UserId = SPActivityAccessor.DefaultUserId;
						}
						else
						{
							activityPeopleExportImportData.UserId = spuser.ID;
						}
					}
				}
			}
			return activityExportImportData;
		}

		// Token: 0x0600FB12 RID: 64274 RVA: 0x0062A988 File Offset: 0x00628B88
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ActivityExportImportData activityExportImportData = (ActivityExportImportData)obj;
			string text = JsonConvert.SerializeObject(activityExportImportData, Formatting.None, ListItemActivitySerializer.jsonSerializerSettings);
			info.AddValue("Value", text);
		}

		// Token: 0x04009B21 RID: 39713
		private int ActivitiesImportBatchSize = 500;

		// Token: 0x04009B22 RID: 39714
		private static readonly JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			DateFormatHandling = DateFormatHandling.IsoDateFormat,
			DateTimeZoneHandling = DateTimeZoneHandling.Utc,
			ContractResolver = new CamelCasePropertyNamesContractResolver()
		};
	}
}
