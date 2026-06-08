using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class EntityLinkDalBase : DAL.SubDal
{
	public class EntityLinkInfo2UdtRecord
	{
		internal Guid ENTITY_LINK_UID;

		internal Guid ENTITY_UID;

		internal short PROPERTY_TYPE;

		internal string PROPERTY_VALUE;

		internal string ENTITY_LINK_LABEL;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<EntityLinkInfo2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ENTITY_LINK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ENTITY_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROPERTY_TYPE", SqlDbType.SmallInt), new SqlMetaData("PROPERTY_VALUE", SqlDbType.NVarChar, -1L), new SqlMetaData("ENTITY_LINK_LABEL", SqlDbType.NVarChar, -1L));
			foreach (EntityLinkInfo2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ENTITY_LINK_UID, udtRecord.ENTITY_UID, udtRecord.PROPERTY_TYPE, udtRecord.PROPERTY_VALUE, udtRecord.ENTITY_LINK_LABEL);
				yield return sqlRecord;
			}
		}
	}

	internal EntityLinkDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet CreateEntityLinks(IEnumerable<EntityLinkInfo2UdtRecord> entityLinkData)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_link_data", EntityLinkInfo2UdtRecord.ToSqlDataRecords(entityLinkData), "EntityLinkInfo2");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENTITY_LINKS_CreateEntityLinks2", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> CreateEntityLinks(ISqlBatchRequest batch, IEnumerable<EntityLinkInfo2UdtRecord> entityLinkData, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_link_data", EntityLinkInfo2UdtRecord.ToSqlDataRecords(entityLinkData), "EntityLinkInfo2");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENTITY_LINKS_CreateEntityLinks2", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet DeleteEntityLinks(ISet<Guid> entityLinkUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_link_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityLinkUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENTITY_LINKS_DeleteEntityLinks", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> DeleteEntityLinks(ISqlBatchRequest batch, ISet<Guid> entityLinkUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_link_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityLinkUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENTITY_LINKS_DeleteEntityLinks", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public EntityLinksDataSet ReadEntityLinksForEntities(ISet<Guid> entityUidList)
	{
		EntityLinksDataSet entityLinksDataSet = new EntityLinksDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		entityLinksDataSet.EnforceConstraints = false;
		FillTypedDataSet(entityLinksDataSet, new string[1] { "EntityLinks" }, "MSP_ENTITY_LINKS_ReadEntityLinksForEntities", sqlParameter);
		return entityLinksDataSet;
	}

	public BatchResultForQuery<EntityLinksDataSet> ReadEntityLinksForEntities(ISqlBatchRequest batch, ISet<Guid> entityUidList, Action<BatchResultForQuery<EntityLinksDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "EntityLinks" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENTITY_LINKS_ReadEntityLinksForEntities", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EntityLinksDataSet>, EntityLinksDataSet>(command, tableNames, callback);
	}

	public DataSet ReadLinkCountsForEntities(ISet<Guid> entityUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENTITY_LINKS_ReadLinkCountsForEntities", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> ReadLinkCountsForEntities(ISqlBatchRequest batch, ISet<Guid> entityUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@entity_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENTITY_LINKS_ReadLinkCountsForEntities", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}
}
