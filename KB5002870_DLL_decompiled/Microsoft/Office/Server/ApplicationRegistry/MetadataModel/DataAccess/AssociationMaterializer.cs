using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class AssociationMaterializer : AbstractMaterializer, IAssociationMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetAssociationById = "proc_ar_GetAssociationById";

	private const string SpGetAssociationByName = "proc_ar_GetAssociationByName";

	private const string SpGetAssociationsForDataClassWithCount = "proc_ar_GetAssociationsForDataClassWithCount";

	private const string SpGetAssociationsForEntityAndRoleWithCount = "proc_ar_GetAssociationsForEntityAndRoleWithCount";

	private const int MaxAssociationCount = 1000;

	private static readonly AssociationMaterializer instance = new AssociationMaterializer();

	private static readonly AssociationBuilder builder = new AssociationBuilder();

	public static IAssociationMaterializer Value => instance;

	protected override int MaxObjectCount => 1000;

	protected AssociationMaterializer()
	{
	}

	public override void InvalidateCachedObjects()
	{
		MaterializerFactory.CreateMethodInstanceMaterializer().InvalidateCachedObjects();
		base.InvalidateCachedObjects();
	}

	public override void InvalidateCachedRelationships()
	{
		MaterializerFactory.CreateMethodInstanceMaterializer().InvalidateCachedRelationships();
		base.InvalidateCachedRelationships();
	}

	public uint GetAssociationIdByNameAndLobSystem(string associationName, uint lobSystemId)
	{
		uint[] array = new uint[1];
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationByName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@AssociationName", associationName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@SystemId", lobSystemId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (!sqlDataReader.Read())
			{
				throw new MetadataObjectNotFoundException(CreateShell().GetType(), "Name=" + associationName);
			}
			MetadataObject metadataObject = CreateShell();
			GetBuilder().MaterializeInto(metadataObject, sqlDataReader);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987441u, ULSCat.msoulscat_SPS_BusinessData, "Materialized {0} with Id '{1}' from database", metadataObject.GetType().Name, metadataObject.Id);
			}
			SetById(metadataObject.Id, metadataObject);
			array[0] = metadataObject.Id;
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateAssociations(array);
		return array[0];
	}

	public uint[] GetAssociationIdsForDestinationEntityId(uint entityId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationsForEntityAndRoleWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@EntityId", entityId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@EntityRole", Association.EntityRoleDestination);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 1000)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8959), new object[2]
				{
					1000,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 1000);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987442u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Association records for Destination Entity with Id '{1}'", num, entityId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateAssociations(array);
		return array;
	}

	public uint[] GetAssociationIdsForSourceEntityId(uint entityId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationsForEntityAndRoleWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@EntityId", entityId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@EntityRole", Association.EntityRoleSource);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 1000)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8959), new object[2]
				{
					1000,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 1000);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987443u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Association records for Source Entity with Id '{1}'", num, entityId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateAssociations(array);
		return array;
	}

	public uint[] GetAssociationIdsForDataClassId(uint classId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationsForDataClassWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@ClassId", classId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 1000)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8959), new object[2]
				{
					1000,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 1000);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987444u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Association records for Data Class with Id '{1}'", num, classId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateAssociations(array);
		return array;
	}

	public NamedAssociationDictionary GetNamedAssociationDictionary(uint[] associationIds)
	{
		NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary(associationIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in associationIds)
			{
				Association association = (Association)GetByIdInternal(id);
				namedAssociationDictionary[association.Name] = association;
			}
			return namedAssociationDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateAssociations(uint[] associationIds)
	{
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in associationIds)
			{
				Association association = (Association)GetByIdInternal(id);
				if (association.MethodInstanceType != MethodInstanceType.GenericInvoker)
				{
					throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8960), association, "MethodInstanceType");
				}
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new Association();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetAssociationById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
