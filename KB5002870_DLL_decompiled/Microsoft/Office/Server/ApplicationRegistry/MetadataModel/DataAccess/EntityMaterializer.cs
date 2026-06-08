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
internal class EntityMaterializer : AbstractMaterializer, IEntityMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetEntityById = "proc_ar_GetEntityById";

	private const string SpGetEntitiesForSystemWithCount = "proc_ar_GetEntitiesForSystemWithCount";

	private const string SpGetEntitiesForAssociationAndRoleWithCount = "proc_ar_GetEntitiesForAssociationAndRoleWithCount";

	private const int MaxEntityCount = 1000;

	private const int MaxEntitiesPerLobSystem = 200;

	private const int MaxSourceEntitiesPerAssociation = 10;

	private static readonly EntityMaterializer instance = new EntityMaterializer();

	private static readonly EntityBuilder builder = new EntityBuilder();

	public static IEntityMaterializer Value => instance;

	protected override int MaxObjectCount => 1000;

	protected EntityMaterializer()
	{
	}

	public override void InvalidateCachedObjects()
	{
		MaterializerFactory.CreateDataClassMaterializer().InvalidateCachedObjects();
		base.InvalidateCachedObjects();
	}

	public override void InvalidateCachedRelationships()
	{
		MaterializerFactory.CreateDataClassMaterializer().InvalidateCachedRelationships();
		base.InvalidateCachedRelationships();
	}

	public uint[] GetEntityIdsForSystem(uint lobSystemId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntitiesForSystemWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@systemId", lobSystemId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 200)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8968), new object[2]
				{
					200,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 200);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987448u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Entity records for LobSystem with Id '{1}'", num, lobSystemId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateEntitiesForSystem(array);
		return array;
	}

	public uint[] GetSourceEntityIdsForAssociation(uint associationId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntitiesForAssociationAndRoleWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@associationId", associationId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@entityRole", Association.EntityRoleSource);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 10)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8969), new object[2]
				{
					10,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 10);
			}
			if (num < 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8970), new object[1] { CreateShell().GetType().Name }));
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987449u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Source Entity records for Association with Id '{1}'", num, associationId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateSourceEntitiesForAssociation(array);
		return array;
	}

	public uint GetDestinationEntityIdForAssociation(uint associationId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntitiesForAssociationAndRoleWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@associationId", associationId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@entityRole", Association.EntityRoleDestination);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8971), new object[1] { CreateShell().GetType().Name }));
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987450u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Destination Entity records for Association with Id '{1}'", num, associationId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		return array[0];
	}

	public NamedEntityDictionary GetNamedEntityDictionary(uint[] entityIds)
	{
		NamedEntityDictionary namedEntityDictionary = new NamedEntityDictionary(entityIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in entityIds)
			{
				Entity entity = (Entity)GetByIdInternal(id);
				namedEntityDictionary[entity.Name] = entity;
			}
			return namedEntityDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateEntitiesForSystem(uint[] entityIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(entityIds.Length);
			foreach (uint id in entityIds)
			{
				Entity entity = (Entity)GetByIdInternal(id);
				if (!dictionary.ContainsKey(entity.Name))
				{
					dictionary[entity.Name] = entity.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(entity, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateSourceEntitiesForAssociation(uint[] entityIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(entityIds.Length);
			foreach (uint id in entityIds)
			{
				Entity entity = (Entity)GetByIdInternal(id);
				if (!dictionary.ContainsKey(entity.Name))
				{
					dictionary[entity.Name] = entity.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(entity, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new Entity();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetEntityById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
