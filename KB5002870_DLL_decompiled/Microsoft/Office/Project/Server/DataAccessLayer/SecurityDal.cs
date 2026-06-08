using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SecurityDal : SecurityDalBase
{
	private static readonly DataStoreEnum _securityStore = DataStoreEnum.PublishedStore;

	internal SecurityDal(DAL dal)
		: base(dal, _securityStore)
	{
		GC.SuppressFinalize(this);
		_dal = dal;
	}

	public DataSet GetTimingDataForAllObjectsUserCanViewByViewIdJobletInjected(ISet<string> claims, Guid resUid, Guid objTypeUid, Guid feaActUid, Guid viewUid, Guid correlationUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@obj_type_uid", objTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@correlationUid", correlationUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_GetAllObjectsUserCanViewByViewID_Injected", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return dataSet;
	}
}
