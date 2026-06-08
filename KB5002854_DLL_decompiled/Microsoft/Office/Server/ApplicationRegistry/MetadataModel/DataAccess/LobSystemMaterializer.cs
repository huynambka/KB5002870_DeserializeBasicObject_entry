using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class LobSystemMaterializer : AbstractMaterializer, ILobSystemMaterializer, IMetadataObjectMaterializer
{
	private const int MaxLobSystemCount = 100;

	private const string SpGetSystemById = "proc_ar_GetSystemById";

	private const string SpGetAllSystemsWithCount = "proc_ar_GetAllSystemsWithCount";

	private static readonly LobSystemMaterializer instance = new LobSystemMaterializer();

	private static readonly LobSystemBuilder builder = new LobSystemBuilder();

	public static ILobSystemMaterializer Value => instance;

	protected override int MaxObjectCount => 100;

	private LobSystemMaterializer()
	{
	}

	public uint[] GetLobSystemIds()
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAllSystemsWithCount");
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
				PortalLog.LogStringTag(926250809u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} LobSystem records", num);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateLobSystems(array);
		return array;
	}

	public NamedLobSystemDictionary GetNamedLobSystemDictionary(uint[] lobSystemIds)
	{
		NamedLobSystemDictionary namedLobSystemDictionary = new NamedLobSystemDictionary(lobSystemIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in lobSystemIds)
			{
				LobSystem lobSystem = (LobSystem)GetByIdInternal(id);
				namedLobSystemDictionary[lobSystem.Name] = lobSystem;
			}
			return namedLobSystemDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateLobSystems(uint[] lobSystemIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(lobSystemIds.Length);
			foreach (uint id in lobSystemIds)
			{
				LobSystem lobSystem = (LobSystem)GetByIdInternal(id);
				if (!dictionary.ContainsKey(lobSystem.Name))
				{
					dictionary[lobSystem.Name] = lobSystem.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(lobSystem, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new LobSystem();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetSystemById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
