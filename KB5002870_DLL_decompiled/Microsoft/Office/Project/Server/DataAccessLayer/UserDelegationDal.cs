using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class UserDelegationDal : UserDelegationDalBase
{
	private static TableInfo _ResourceDelegations = new TableInfo("ResourceDelegations", "MSP_RESOURCE_DELEGATIONS", new string[5] { "DELEGATION_UID", "RES_UID", "DELEGATE_UID", "DELEGATION_START", "DELEGATION_FINISH" }, new string[1] { "DELEGATION_UID" }, hasShadowTable: false, hasTimestamps: false);

	internal UserDelegationDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public bool CheckDuplicateDelegation(Guid delegationUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retVal", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_USER_DELEGATION_CheckDuplicateDelegates", DAL.SubDal.CreateStoredProcedureParameter("@DelegationUid", delegationUid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public void UpdateUserDelegationViaADONET(UserDelegationDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(new TableInfo[1] { _ResourceDelegations }, ds);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void SetDelegate(Guid resUid, Guid delegateUid)
	{
		ExecuteStoredProcedureScalar("MSP_USER_DELEGATION_SetDelegate", DAL.SubDal.CreateStoredProcedureParameter("@DelegateUid", delegateUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ResUid", resUid, DbType.Guid, ParameterDirection.Input));
	}
}
