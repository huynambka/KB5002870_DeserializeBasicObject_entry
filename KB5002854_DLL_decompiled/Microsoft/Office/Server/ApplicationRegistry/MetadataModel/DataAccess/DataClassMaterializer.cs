using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DataClassMaterializer : AbstractMaterializer, IDataClassMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetDataClassById = "proc_ar_GetDataClassById";

	private const string SpGetDataClassesForSystemWithCount = "proc_ar_GetDataClassesForSystemWithCount";

	private const int MaxDataClassCount = 1200;

	private const int MaxDataClassesPerLobSystem = 100;

	private static readonly DataClassMaterializer instance = new DataClassMaterializer();

	private static readonly DataClassBuilder builder = new DataClassBuilder();

	private static IEntityMaterializer entityMaterializer = MaterializerFactory.CreateEntityMaterializer();

	public static IDataClassMaterializer Value => instance;

	protected override int MaxObjectCount => 1200;

	protected DataClassMaterializer()
	{
	}

	public uint[] GetDataClassIdsForSystem(uint lobSystemId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetDataClassesForSystemWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@SystemId", lobSystemId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 100)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8961), new object[2]
				{
					100,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 100);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987446u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} DataClass records for LobSystem with Id '{1}'", num, lobSystemId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		uint[] entityIdsForSystem = entityMaterializer.GetEntityIdsForSystem(lobSystemId);
		uint[] array2 = CombineAndCacheEntityIds(array, entityIdsForSystem);
		ValidateDataClassesForSystem(array2);
		return array2;
	}

	public NamedDataClassDictionary GetNamedDataClassDictionary(uint[] dataClassIds)
	{
		NamedDataClassDictionary namedDataClassDictionary = new NamedDataClassDictionary(dataClassIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in dataClassIds)
			{
				DataClass dataClass = (DataClass)GetByIdInternal(id);
				namedDataClassDictionary[dataClass.Name] = dataClass;
			}
			return namedDataClassDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject GetByIdInternal(uint id)
	{
		if (TryGetByIdInternal(id))
		{
			return base.GetByIdInternal(id);
		}
		Entity entity = (Entity)entityMaterializer.GetById(id);
		if (entity.IsCached)
		{
			if (SetById(id, entity))
			{
				return entity;
			}
			return base.GetByIdInternal(id);
		}
		return entity;
	}

	protected virtual uint[] CombineAndCacheEntityIds(uint[] dataClassIds, uint[] entityIds)
	{
		uint[] array = new uint[checked(dataClassIds.Length + entityIds.Length)];
		dataClassIds.CopyTo(array, 0);
		entityIds.CopyTo(array, dataClassIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in entityIds)
			{
				Entity o = (Entity)entityMaterializer.GetById(id);
				SetById(id, o);
			}
			return array;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateDataClassesForSystem(uint[] dataClassIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(dataClassIds.Length);
			foreach (uint id in dataClassIds)
			{
				DataClass dataClass = (DataClass)GetByIdInternal(id);
				if (!dictionary.ContainsKey(dataClass.Name))
				{
					dictionary[dataClass.Name] = dataClass.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(dataClass, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new DataClass();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetDataClassById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
