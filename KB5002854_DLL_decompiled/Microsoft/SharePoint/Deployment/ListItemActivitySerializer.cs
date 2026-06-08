using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Activities.Migration;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemActivitySerializer : DeploymentSerializationSurrogate
{
	private int ActivitiesImportBatchSize = 500;

	private static readonly JsonSerializerSettings jsonSerializerSettings;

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
		GetDataFromDataSet(obj, info, context);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (!(obj is SPListItem sPListItem))
		{
			throw new ArgumentNullException("obj");
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		ArrayList arrayList = null;
		if (base.InfoHelper.Contains("Activities"))
		{
			arrayList = base.InfoHelper.Info.GetValue("Activities", typeof(ArrayList)) as ArrayList;
		}
		if (arrayList == null)
		{
			return null;
		}
		ULS.SendTraceTag(34964250u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Adding {0} activities of list item {1}", arrayList.Count, sPListItem.UniqueId);
		try
		{
			List<ActivityExportImportData> list = new List<ActivityExportImportData>();
			foreach (object item2 in arrayList)
			{
				ActivityExportImportData item = DeserializeActivity(sPListItem, (SerializationInfo)item2);
				list.Add(item);
			}
			ActivityExportImportData activityExportImportData = new ActivityExportImportData();
			activityExportImportData.Id = SPActivityAccessor.InvalidActivityId;
			activityExportImportData.Time = DateTime.UtcNow;
			activityExportImportData.Type = 128L;
			activityExportImportData.ObjectType = 8;
			if (sPListItem.Web != null && base.ImportSettings.UserToken != null)
			{
				string claimsUserLoginName = base.ImportSettings.UserToken.GetClaimsUserLoginName();
				SPUser byLoginNoThrow = sPListItem.Web.SiteUsers.GetByLoginNoThrow(claimsUserLoginName);
				if (byLoginNoThrow != null)
				{
					activityExportImportData.UserId = byLoginNoThrow.ID;
				}
				else if (sPListItem.Web.CurrentUser != null)
				{
					activityExportImportData.UserId = sPListItem.Web.CurrentUser.ID;
				}
			}
			else
			{
				activityExportImportData.UserId = SPActivityAccessor.DefaultUserId;
			}
			string exportObjectRootLevelUrl = base.ImportObjectManager.ExportObjectRootLevelUrl;
			if (!string.IsNullOrEmpty(exportObjectRootLevelUrl))
			{
				activityExportImportData.Url0 = SPResourcePath.FromDecodedUrl(exportObjectRootLevelUrl).DecodedUrl;
			}
			else
			{
				activityExportImportData.Url0 = SPResourcePath.DirectorySeparator.DecodedUrl;
			}
			list.Add(activityExportImportData);
			bool flag = false;
			for (int i = 0; i < list.Count; i += ActivitiesImportBatchSize)
			{
				int count = Math.Min(ActivitiesImportBatchSize, list.Count - i);
				List<ActivityExportImportData> range = list.GetRange(i, count);
				if (!flag)
				{
					SPActivityAccessor.ImportActivities(sPListItem, range, bDeleteBeforeImport: true);
					flag = true;
				}
				else
				{
					SPActivityAccessor.ImportActivities(sPListItem, range);
				}
			}
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
		return null;
	}

	private ActivityExportImportData DeserializeActivity(SPListItem listItem, SerializationInfo info)
	{
		ActivityExportImportData activityExportImportData = new ActivityExportImportData();
		new SerializationInfoHelper(info);
		string text = info.GetString("Value");
		activityExportImportData = JsonConvert.DeserializeObject<ActivityExportImportData>(text);
		SPUser user = base.ImportObjectManager.GetUser(listItem.Web, activityExportImportData.UserId);
		if (user == null)
		{
			ULS.SendTraceTag(34964251u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get user for Activity.");
			activityExportImportData.UserId = SPActivityAccessor.DefaultUserId;
		}
		else
		{
			activityExportImportData.UserId = user.ID;
		}
		if (activityExportImportData.Audience != null && activityExportImportData.Audience.Count > 0)
		{
			foreach (ActivityPeopleExportImportData item in activityExportImportData.Audience)
			{
				if (item.UserId > SPActivityAccessor.DefaultUserId)
				{
					user = base.ImportObjectManager.GetUser(listItem.Web, item.UserId);
					if (user == null)
					{
						ULS.SendTraceTag(34964252u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get user for ActivityPeople.");
						item.UserId = SPActivityAccessor.DefaultUserId;
					}
					else
					{
						item.UserId = user.ID;
					}
				}
			}
		}
		return activityExportImportData;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ActivityExportImportData activityExportImportData = (ActivityExportImportData)obj;
		string value = JsonConvert.SerializeObject((object)activityExportImportData, (Formatting)0, jsonSerializerSettings);
		info.AddValue("Value", value);
	}

	static ListItemActivitySerializer()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.NullValueHandling = (NullValueHandling)1;
		val.DateFormatHandling = (DateFormatHandling)0;
		val.DateTimeZoneHandling = (DateTimeZoneHandling)1;
		val.ContractResolver = (IContractResolver)new CamelCasePropertyNamesContractResolver();
		jsonSerializerSettings = val;
	}
}
