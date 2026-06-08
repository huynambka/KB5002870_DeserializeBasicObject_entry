using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class UserDelegationDalBase : DAL.SubDal
{
	[Serializable]
	private class GetAllActiveUsersResCanViewResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetAllActiveUsersResCanViewResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadAvailableDelegates_NONCLAIMSCOMPLIANTResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadAvailableDelegates_NONCLAIMSCOMPLIANTResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal UserDelegationDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetUserDelegationData(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_DELEGATION_DATA", sqlParameter);
		dataSet.Tables[0].TableName = "DelegationData";
		return dataSet;
	}

	public void DeleteDelegations(string delegations)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@delegations", delegations, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_USER_DELEGATION_DeleteDelegations", sqlParameter);
	}

	public void DeleteDelegationsBefore(DateTime endDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@endDate", endDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_USER_DELEGATION_DeleteDelegationsBefore", sqlParameter);
	}

	public ResourceDataSet GetAllActiveUsersResCanView(ISet<string> claims, Guid resUid, Guid feaActUid)
	{
		ResourceDataSet resourceDataSet = new GetAllActiveUsersResCanViewResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_USER_DELEGATION_GetAllActiveUsersResCanView", sqlParameter, sqlParameter2, sqlParameter3);
		return resourceDataSet;
	}

	public UserDelegationDataSet ReadAllDelegations()
	{
		UserDelegationDataSet userDelegationDataSet = new UserDelegationDataSet();
		userDelegationDataSet.EnforceConstraints = false;
		FillTypedDataSet(userDelegationDataSet, new string[1] { "ResourceDelegations" }, "MSP_USER_DELEGATION_ReadAllDelegations");
		return userDelegationDataSet;
	}

	public UserDelegationDataSet ReadDelegatesActingFor(Guid userUid)
	{
		UserDelegationDataSet userDelegationDataSet = new UserDelegationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUid", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		userDelegationDataSet.EnforceConstraints = false;
		FillTypedDataSet(userDelegationDataSet, new string[1] { "ResourceDelegations" }, "MSP_USER_DELEGATION_ReadDelegatesActingFor", sqlParameter);
		return userDelegationDataSet;
	}

	public UserDelegationDataSet ReadDelegatesFor(Guid delegateUid)
	{
		UserDelegationDataSet userDelegationDataSet = new UserDelegationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DelegateUid", delegateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		userDelegationDataSet.EnforceConstraints = false;
		FillTypedDataSet(userDelegationDataSet, new string[1] { "ResourceDelegations" }, "MSP_USER_DELEGATION_ReadDelegatesFor", sqlParameter);
		return userDelegationDataSet;
	}

	public UserDelegationDataSet ReadDelegation(Guid delegationUid)
	{
		UserDelegationDataSet userDelegationDataSet = new UserDelegationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@delegationUid", delegationUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		userDelegationDataSet.EnforceConstraints = false;
		FillTypedDataSet(userDelegationDataSet, new string[1] { "ResourceDelegations" }, "MSP_USER_DELEGATION_ReadDelegation", sqlParameter);
		return userDelegationDataSet;
	}

	public UserDelegationDataSet ReadDelegations(string delegations)
	{
		UserDelegationDataSet userDelegationDataSet = new UserDelegationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@delegations", delegations, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		userDelegationDataSet.EnforceConstraints = false;
		FillTypedDataSet(userDelegationDataSet, new string[1] { "ResourceDelegations" }, "MSP_USER_DELEGATION_ReadDelegations", sqlParameter);
		return userDelegationDataSet;
	}

	public ResourceDataSet ReadAvailableDelegates_NONCLAIMSCOMPLIANT()
	{
		ResourceDataSet resourceDataSet = new ReadAvailableDelegates_NONCLAIMSCOMPLIANTResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_USER_DELEGATION_ReadResources_NONCLAIMSCOMPLIANT");
		return resourceDataSet;
	}
}
