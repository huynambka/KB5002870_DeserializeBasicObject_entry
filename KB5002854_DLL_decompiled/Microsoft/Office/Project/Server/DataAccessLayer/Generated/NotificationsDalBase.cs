using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class NotificationsDalBase : DAL.SubDal
{
	internal NotificationsDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetUserAlertUnsubscriptionData(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_ALERT_UNSUBSCRIPTION_DATA", sqlParameter);
		dataSet.Tables[0].TableName = "UnsubscribedAlertData";
		return dataSet;
	}

	public DataSet GetUserReminderSubscriptionData(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_REMINDER_SUBSCRIPTION_DATA", sqlParameter);
		dataSet.Tables[0].TableName = "SubscribedReminderData";
		return dataSet;
	}

	public DataSet GetUserReminderTempStorageData(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_REMINDER_TEMP_STORAGE_DATA", sqlParameter);
		dataSet.Tables[0].TableName = "ReminderEmailData";
		return dataSet;
	}

	public ReminderListDataset GetReminderList()
	{
		ReminderListDataset reminderListDataset = new ReminderListDataset();
		reminderListDataset.EnforceConstraints = false;
		FillTypedDataSet(reminderListDataset, new string[1] { "ReminderList" }, "MSP_Notification_GetReminderList");
		return reminderListDataset;
	}

	public DataSet GetResourceNotificationSettings(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_NOTIFICATION_GetResourceNotificationSettings", sqlParameter);
		return dataSet;
	}

	public bool IsRecipientSubscribedToAlert(Guid alertUid, Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AlertUID", alertUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceIsSubscribed", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Notification_IsRecipientSubscribedToAlert", sqlParameter, sqlParameter2, sqlParameter3);
		return (bool)sqlParameter3.Value;
	}

	public AlertDefinitionDataset ReadAlertDefinition()
	{
		AlertDefinitionDataset alertDefinitionDataset = new AlertDefinitionDataset();
		alertDefinitionDataset.EnforceConstraints = false;
		FillTypedDataSet(alertDefinitionDataset, new string[1] { "AlertDefinitionData" }, "MSP_Notification_ReadAlertDefinition");
		return alertDefinitionDataset;
	}

	public AlertSubscriptionInfoDataSet ReadAlertSubscriptionInfo(Guid resourceUid)
	{
		AlertSubscriptionInfoDataSet alertSubscriptionInfoDataSet = new AlertSubscriptionInfoDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		alertSubscriptionInfoDataSet.EnforceConstraints = false;
		FillTypedDataSet(alertSubscriptionInfoDataSet, new string[1] { "AlertSubscriptionInfo" }, "MSP_Notification_ReadAlertSubscriptionInfo", sqlParameter);
		return alertSubscriptionInfoDataSet;
	}

	public ReminderSubscriptionInfoDataSet ReadReminderSubscriptionInfo(Guid resourceUid)
	{
		ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = new ReminderSubscriptionInfoDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reminderSubscriptionInfoDataSet.EnforceConstraints = false;
		FillTypedDataSet(reminderSubscriptionInfoDataSet, new string[1] { "ReminderSubscriptionInfo" }, "MSP_Notification_ReadReminderSubscriptionInfo", sqlParameter);
		return reminderSubscriptionInfoDataSet;
	}

	public void SetResourceEmailLanguageId(Guid resourceUid, int emailLcid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EmailLcid", emailLcid, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_NOTIFICATION_SetResourceEmailLanguage", sqlParameter, sqlParameter2);
	}

	public void SubscribeToAlert(Guid alertUid, Guid resourceUid, bool subscribe)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AlertUID", alertUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@Subscribe", subscribe, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Notification_SubscribeToAlert", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void SubscribeToReminder(DateTime reminderNowTime, Guid reminderTypeUid, Guid resourceUid, int recipientType, int frequencyPeriod, int frequencyValue)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderNowTime", reminderNowTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ReminderTypeUID", reminderTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@RecipientType", recipientType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@FrequencyPeriod", frequencyPeriod, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@FrequencyValue", frequencyValue, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Notification_SubscribeToReminder", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	public void UnsubscribeFromReminder(Guid reminderTypeUid, Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderTypeUID", reminderTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Notification_UnsubscribeFromReminder", sqlParameter, sqlParameter2);
	}

	public void CleanDirtyReminderTempData()
	{
		ExecuteStoredProcedureNoResult("MSP_Reminder_DeleteDirtyTempData");
	}

	public void DeleteReminderTempData(Guid reminderSessionUid, Guid emailTypeUid, Guid recipientResourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderSessionUid", reminderSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EmailTypeUid", emailTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RecipientResourceUid", recipientResourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Reminder_DeleteTempData", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public DataSet GetAllSubscribers(Guid reminderUid, DateTime reminderNowTime)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderUID", reminderUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ReminderNowTime", reminderNowTime, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_Reminder_GetReminderSubscription", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetTempReminderDataReady()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_Reminder_GetTempReminderDataReady");
		return dataSet;
	}

	public void MarkReminderTempDataReady(Guid reminderSessionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderSessionUid", reminderSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Reminder_MarkTempDataReady", sqlParameter);
	}

	public void UpdateNextRunForAllReminders(DateTime reminderNowTime)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderNowTime", reminderNowTime, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Reminder_UpdateNextRunForAll", sqlParameter);
	}
}
