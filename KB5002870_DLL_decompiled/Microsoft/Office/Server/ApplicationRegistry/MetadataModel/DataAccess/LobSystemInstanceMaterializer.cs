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
internal class LobSystemInstanceMaterializer : AbstractMaterializer, ILobSystemInstanceMaterializer, IMetadataObjectMaterializer
{
	private const int MaxLobSystemInstanceCount = 1000;

	private const int MaxLobSystemInstancesPerLobSystem = 300;

	private const string SpGetAllSystemInstancesWithCount = "proc_ar_GetAllSystemInstancesWithCount";

	private const string SpGetSystemInstancesForSystemWithCount = "proc_ar_GetSystemInstancesForSystemWithCount";

	private const string SpGetSystemInstanceById = "proc_ar_GetSystemInstanceById";

	private static readonly LobSystemInstanceMaterializer instance = new LobSystemInstanceMaterializer();

	private static readonly LobSystemInstanceBuilder builder = new LobSystemInstanceBuilder();

	public static ILobSystemInstanceMaterializer Value => instance;

	protected override int MaxObjectCount => 1000;

	private LobSystemInstanceMaterializer()
	{
	}

	public uint[] GetLobSystemInstanceIds()
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAllSystemInstancesWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987636u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} LobSystemInstance records", num);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateLobSystemInstances(array);
		return array;
	}

	public uint[] GetLobSystemInstanceIdsForSystem(uint lobSystemId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetSystemInstancesForSystemWithCount");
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
			if (num > 300)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8977), new object[2]
				{
					300,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 300);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987637u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} SystemInstance records for LobSystem with Id '{1}'", num, lobSystemId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateLobSystemInstances(array);
		return array;
	}

	public NamedLobSystemInstanceDictionary GetNamedLobSystemInstanceDictionary(uint[] lobSystemInstanceIds)
	{
		NamedLobSystemInstanceDictionary namedLobSystemInstanceDictionary = new NamedLobSystemInstanceDictionary(lobSystemInstanceIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in lobSystemInstanceIds)
			{
				LobSystemInstance lobSystemInstance = (LobSystemInstance)GetByIdInternal(id);
				namedLobSystemInstanceDictionary[lobSystemInstance.Name] = lobSystemInstance;
			}
			return namedLobSystemInstanceDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public LobSystemInstance GetLobSystemInstanceByName(string name, uint[] lobSystemInstanceIds)
	{
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in lobSystemInstanceIds)
			{
				LobSystemInstance lobSystemInstance = (LobSystemInstance)GetByIdInternal(id);
				if (lobSystemInstance.Name.Equals(name))
				{
					return lobSystemInstance;
				}
			}
			throw new MetadataObjectNotFoundException(CreateShell().GetType(), "Name=" + name);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateLobSystemInstances(uint[] lobSystemInstanceIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(lobSystemInstanceIds.Length);
			foreach (uint id in lobSystemInstanceIds)
			{
				LobSystemInstance lobSystemInstance = (LobSystemInstance)GetByIdInternal(id);
				if (!dictionary.ContainsKey(lobSystemInstance.Name))
				{
					dictionary[lobSystemInstance.Name] = lobSystemInstance.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(lobSystemInstance, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new LobSystemInstance();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetSystemInstanceById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
