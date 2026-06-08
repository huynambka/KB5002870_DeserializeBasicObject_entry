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
internal class ActionParameterMaterializer : AbstractMaterializer, IActionParameterMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetActionById = "proc_ar_GetActionParameterById";

	private const string SpGetActionsForEntityWithCount = "proc_ar_GetActionParametersForActionWithCount";

	private const int MaxActionParameterCount = 1000;

	private const int MaxActionParametersPerAction = 10;

	private static readonly ActionParameterMaterializer instance = new ActionParameterMaterializer();

	private static readonly ActionParameterBuilder builder = new ActionParameterBuilder();

	public static IActionParameterMaterializer Value => instance;

	protected override int MaxObjectCount => 1000;

	protected ActionParameterMaterializer()
	{
	}

	public uint[] GetActionParameterIdsForAction(uint actionId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetActionParametersForActionWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@actionId", actionId);
		sqlParameter.SqlDbType = SqlDbType.Int;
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
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8958), new object[2]
				{
					10,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 10);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987439u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} ActionParameters records for Action with Id '{1}'", num, actionId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateActionParametersForAction(array);
		return array;
	}

	public NamedActionParameterDictionary GetNamedActionParameterDictionary(uint[] actionParameterIds)
	{
		NamedActionParameterDictionary namedActionParameterDictionary = new NamedActionParameterDictionary(actionParameterIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in actionParameterIds)
			{
				ActionParameter actionParameter = (ActionParameter)GetByIdInternal(id);
				namedActionParameterDictionary[actionParameter.Name] = actionParameter;
			}
			return namedActionParameterDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateActionParametersForAction(uint[] actionParameterIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(actionParameterIds.Length);
			foreach (uint id in actionParameterIds)
			{
				ActionParameter actionParameter = (ActionParameter)GetByIdInternal(id);
				if (!dictionary.ContainsKey(actionParameter.Name))
				{
					dictionary[actionParameter.Name] = actionParameter.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(actionParameter, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new ActionParameter();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetActionParameterById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
