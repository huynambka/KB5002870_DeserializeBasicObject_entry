using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActionCollection : IEnumerable<Action>, IEnumerable
{
	private const string SpGetActionsForEntityId = "proc_ar_GetActionsForEntityWithCount";

	private Entity entity;

	private IList<Action> actions;

	internal ActionCollection(Entity entity)
	{
		this.entity = entity;
	}

	public IEnumerator<Action> GetEnumerator()
	{
		EnsureActions();
		return actions.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Action>)this).GetEnumerator();
	}

	public Action Create(string name, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
	{
		FormDigestWrapper.ValidateFormDigest();
		return Action.Create(name, isCached, position, isOpenedInNewWindow, url, imageUrl, entity);
	}

	private void EnsureActions()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetActionsForEntityWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@entityId", entity.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			actions = new List<Action>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				Convert.ToUInt32((int)sqlDataReader["Id"]);
				actions.Add(new Action((string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], (byte)sqlDataReader["Position"], (bool)sqlDataReader["IsOpenedInNewWindow"], (string)sqlDataReader["Url"], (sqlDataReader["Icon"] == null || sqlDataReader["Icon"] == DBNull.Value) ? null : ((string)sqlDataReader["Icon"]), Convert.ToUInt32((int)sqlDataReader["EntityId"]), Convert.ToUInt32((int)sqlDataReader["Id"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
