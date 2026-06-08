using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class RulesDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadRulesNoListsForMgrRulesDataSet : RulesDataSet, ISerializable
	{
		public ReadRulesNoListsForMgrRulesDataSet()
		{
			DataColumnCollection columns = base.RulesLists.Columns;
			columns.Remove("ITEM_UID");
			columns.Remove("ITEM_TYPE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(RulesDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal RulesDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void CopyRule(Guid ruleuid, string prefix)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@prefix", prefix, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RULES_CopyRule", sqlParameter, sqlParameter2);
	}

	public void DeleteRule(Guid ruleuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RULES_DeleteRule", sqlParameter);
	}

	public DataSet GetMgrResourcesOrderByName(Guid resuidmgr)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuidmgr", resuidmgr, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_GetMgrResourcesOrderByName", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_RESOURCES";
		return dataSet;
	}

	public DataSet GetProjectsForOwner(Guid resuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_GetProjectsForOwner", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_PROJECTS";
		return dataSet;
	}

	public RulesDataSet ReadAutoRulesForMgr(Guid resuid)
	{
		RulesDataSet rulesDataSet = new RulesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		rulesDataSet.EnforceConstraints = false;
		FillTypedDataSet(rulesDataSet, new string[2] { "Rules", "RulesLists" }, "MSP_RULES_ReadAutoRulesForMgr", sqlParameter);
		return rulesDataSet;
	}

	public RulesFieldListDataSet ReadCustomFieldNames()
	{
		RulesFieldListDataSet rulesFieldListDataSet = new RulesFieldListDataSet();
		rulesFieldListDataSet.EnforceConstraints = false;
		FillTypedDataSet(rulesFieldListDataSet, new string[1] { "RulesFieldList" }, "MSP_RULES_ReadCustomFieldNames");
		return rulesFieldListDataSet;
	}

	public DataSet ReadDelegToResourcesForRule(Guid ruleuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadDelegToResourcesForRule", sqlParameter);
		dataSet.Tables[0].TableName = "Resources";
		return dataSet;
	}

	public DataSet ReadFieldData()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadFieldData");
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WFIELD_UID"] };
		dataSet.Tables[0].TableName = "Fields";
		return dataSet;
	}

	public DataSet ReadFieldDataLoc(int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadFieldDataLoc", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WFIELD_UID"] };
		dataSet.Tables[0].TableName = "Fields";
		return dataSet;
	}

	public DataSet ReadProjectsForRule(Guid ruleuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadProjectsForRule", sqlParameter);
		dataSet.Tables[0].TableName = "Projects";
		return dataSet;
	}

	public DataSet ReadResourcesForRule(Guid ruleuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadResourcesForRule", sqlParameter);
		dataSet.Tables[0].TableName = "Resources";
		return dataSet;
	}

	public DataSet ReadRevertedDelegToResourcesForRule(Guid ruleuid, Guid resuidmgr)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resuidmgr", resuidmgr, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadRevertedDelegToResourcesForRule", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "Resources";
		return dataSet;
	}

	public DataSet ReadRevertedProjectsForRule(Guid ruleuid, Guid resuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadRevertedProjectsForRule", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "Projects";
		return dataSet;
	}

	public DataSet ReadRevertedResourcesForRule(Guid ruleuid, Guid resuidmgr)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resuidmgr", resuidmgr, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadRevertedResourcesForRule", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "Resources";
		return dataSet;
	}

	public IProjectServerDataReader ReadRuleOwner(Guid ruleuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_RULES_ReadRuleOwner", sqlParameter);
	}

	public RulesDataSet ReadRulesForMgr(Guid resuid)
	{
		RulesDataSet rulesDataSet = new RulesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		rulesDataSet.EnforceConstraints = false;
		FillTypedDataSet(rulesDataSet, new string[2] { "Rules", "RulesLists" }, "MSP_RULES_ReadRulesForMgr", sqlParameter);
		return rulesDataSet;
	}

	public RulesDataSet ReadRulesNoListsForMgr(Guid resuid)
	{
		RulesDataSet rulesDataSet = new ReadRulesNoListsForMgrRulesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		rulesDataSet.EnforceConstraints = false;
		FillTypedDataSet(rulesDataSet, new string[2] { "Rules", "RulesLists" }, "MSP_RULES_ReadRulesNoListsForMgr", sqlParameter);
		return rulesDataSet;
	}

	public DataSet ReadRulesSummaryForMgr(Guid resuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RULES_ReadRulesSummaryForMgr", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RULE_UID"] };
		dataSet.Tables[0].TableName = "MSP_RULES";
		return dataSet;
	}

	public RulesDataSet ReadSingleRuleForMgr(Guid resuid, Guid ruleuid)
	{
		RulesDataSet rulesDataSet = new RulesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ruleuid", ruleuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		rulesDataSet.EnforceConstraints = false;
		FillTypedDataSet(rulesDataSet, new string[2] { "Rules", "RulesLists" }, "MSP_RULES_ReadSingleRuleForMgr", sqlParameter, sqlParameter2);
		return rulesDataSet;
	}
}
