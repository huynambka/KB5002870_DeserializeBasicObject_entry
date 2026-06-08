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
internal class ActionMaterializer : AbstractMaterializer, IActionMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetActionById = "proc_ar_GetActionById";

	private const string SpGetActionsForEntityWithCount = "proc_ar_GetActionsForEntityWithCount";

	private const int MaxActionCount = 1000;

	private const int MaxActionsPerEntity = 20;

	private static readonly ActionMaterializer instance = new ActionMaterializer();

	private static readonly ActionBuilder builder = new ActionBuilder();

	public static IActionMaterializer Value => instance;

	protected override int MaxObjectCount => 1000;

	protected ActionMaterializer()
	{
	}

	public uint[] GetActionIdsForEntity(uint entityId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetActionsForEntityWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@entityId", entityId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8957), new object[2]
				{
					20,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 20);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987438u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Action records for Entity with Id '{1}'", num, entityId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateActionsForEntity(array);
		return array;
	}

	public NamedActionDictionary GetNamedActionDictionary(uint[] actionIds)
	{
		NamedActionDictionary namedActionDictionary = new NamedActionDictionary(actionIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in actionIds)
			{
				Action action = (Action)GetByIdInternal(id);
				namedActionDictionary[action.Name] = action;
			}
			return namedActionDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateActionsForEntity(uint[] actionIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(actionIds.Length);
			foreach (uint id in actionIds)
			{
				Action action = (Action)GetByIdInternal(id);
				if (!dictionary.ContainsKey(action.Name))
				{
					dictionary[action.Name] = action.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(action, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new Action();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetActionById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
