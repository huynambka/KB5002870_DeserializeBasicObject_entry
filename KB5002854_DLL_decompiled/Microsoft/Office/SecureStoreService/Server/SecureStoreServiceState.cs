using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SecureStoreServiceState
{
	private List<Guid> actorsList = new List<Guid>(2);

	private ISecureStoreDatabaseProvider databaseProvider;

	private Guid owner;

	private Guid parent;

	private StateStatus status;

	public Guid[] Actors => actorsList.ToArray();

	public Guid Owner => owner;

	public StateStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	private SecureStoreServiceState(ISecureStoreDatabaseProvider databaseProvider, Guid parent)
	{
		this.databaseProvider = databaseProvider;
		this.parent = parent;
	}

	public static SecureStoreServiceState GetState(ISecureStoreDatabaseProvider databaseProvider, Guid parent)
	{
		ArgumentValidator.Validate(databaseProvider, "databaseProvider");
		SecureStoreServiceState secureStoreServiceState = new SecureStoreServiceState(databaseProvider, parent);
		RefreshState(secureStoreServiceState);
		return secureStoreServiceState;
	}

	public void Refresh()
	{
		RefreshState(this);
	}

	public void SetStatus(StateStatus newStatus)
	{
		SqlCommand sqlCommand = new SqlCommand(string.Empty);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = databaseProvider.SchemaName + ".proc_sss_SetStatus";
		using (sqlCommand)
		{
			sqlCommand.Parameters.Add("@Status", SqlDbType.Int);
			sqlCommand.Parameters.Add("@Owner", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@Status"].Value = newStatus;
			sqlCommand.Parameters["@Owner"].Value = parent;
			try
			{
				SqlSession session = databaseProvider.GetSession(null, forceGetContentDbSession: false);
				session.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException)
			{
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_UnableToSetStatus"));
			}
		}
	}

	private static StateStatus ParseStateStatus(int status)
	{
		StateStatus result = StateStatus.Ready;
		switch (status)
		{
		case 0:
			result = StateStatus.Ready;
			break;
		case 1:
			result = StateStatus.Pending;
			break;
		case 2:
			result = StateStatus.MinDB;
			break;
		case 3:
			result = StateStatus.MinDBPartial;
			break;
		}
		return result;
	}

	private static void RefreshState(SecureStoreServiceState state)
	{
		ArgumentValidator.Validate(state, "state");
		SqlCommand sqlCommand = new SqlCommand(string.Empty);
		using (sqlCommand)
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = state.databaseProvider.SchemaName + ".proc_sss_GetState";
			SqlSession session = state.databaseProvider.GetSession(null, forceGetContentDbSession: false);
			SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				state.status = ParseStateStatus((int)sqlDataReader["STATUS"]);
				state.owner = (Guid)sqlDataReader["OWNER"];
			}
			state.actorsList.Clear();
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				state.actorsList.Add((Guid)sqlDataReader["ACTOR"]);
			}
		}
	}
}
