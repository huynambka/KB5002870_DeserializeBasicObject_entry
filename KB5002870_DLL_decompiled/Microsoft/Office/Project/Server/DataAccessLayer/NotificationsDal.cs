using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class NotificationsDal : NotificationsDalBase
{
	internal NotificationsDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void StoreReminderTempData(Guid reminderSessionUid, Guid emailTypeUid, Guid recipientResourceUid, byte[] notificationData)
	{
		if (reminderSessionUid == Guid.Empty)
		{
			throw new ArgumentNullException("reminderSessionUid");
		}
		if (emailTypeUid == Guid.Empty)
		{
			throw new ArgumentNullException("emailTypeUid");
		}
		if (recipientResourceUid == Guid.Empty)
		{
			throw new ArgumentNullException("recipientResourceUid");
		}
		if (notificationData == null)
		{
			throw new ArgumentNullException("notificationData");
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReminderSessionUid", reminderSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EmailTypeUid", emailTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RecipientResourceUid", recipientResourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@NotificationData", notificationData, SqlDbType.Image, ParameterDirection.Input);
		SqlParameter[] parameters = new SqlParameter[4] { sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4 };
		ExecuteStoredProcedureNoResult("MSP_Reminder_StoreTempData", parameters);
	}

	public bool IsRecipientSubscribedToAlertAndHaveEmail(Guid alertTypeUid, Guid resourceUID)
	{
		if (alertTypeUid == Guid.Empty)
		{
			throw new ArgumentException("alertTypeUid");
		}
		if (resourceUID == Guid.Empty)
		{
			throw new ArgumentException("resourceUID");
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceIsSubscribed", false, SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Notification_IsRecipientSubscribedToAlertAndHaveEmail", DAL.SubDal.CreateStoredProcedureParameter("@AlertUID", alertTypeUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (bool)sqlParameter.Value;
	}

	public DataSet RunReminderSProc(DateTime crtTime, string strReminderSProc)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.CurrentCulture;
		FillTypedDataSet(dataSet, new string[0], strReminderSProc, DAL.SubDal.CreateStoredProcedureParameter("@ReminderNowTime", crtTime, DbType.DateTime, ParameterDirection.Input));
		return dataSet;
	}

	public StatusReportsDataSet RunSRReminderSProc(DateTime crtTime, string strSRReminderSProc)
	{
		StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
		FillTypedDataSet(statusReportsDataSet, new string[4] { "Reports", "Requests", "Frequencies", "Responses" }, strSRReminderSProc, DAL.SubDal.CreateStoredProcedureParameter("@ReminderNowTime", crtTime, DbType.DateTime, ParameterDirection.Input));
		return statusReportsDataSet;
	}

	public int GetResourceEmailLanguageId(Guid resourceUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUID, DbType.Guid, ParameterDirection.Input);
		object obj = ExecuteStoredProcedureScalar("MSP_NOTIFICATION_GetResourceEmailLanguageID", sqlParameter);
		if (obj == null)
		{
			throw new NotificationException(string.Format(CultureInfo.InvariantCulture, "GetResourceEmailLanguageId called for a resource that was not found in MSP_RESOURCES: {0}", new object[1] { resourceUID.ToString(string.Empty, CultureInfo.InvariantCulture) }));
		}
		return (int)obj;
	}

	public string GetNotificationTypeName(Guid notificationTypeUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@NotificationTypeUid", notificationTypeUid, DbType.Guid, ParameterDirection.Input);
		object obj = ExecuteStoredProcedureScalar("MSP_NOTIFICATION_GetNotificationTypeName", sqlParameter);
		if (obj == null || obj == DBNull.Value)
		{
			return "Notification???";
		}
		return (string)obj;
	}
}
