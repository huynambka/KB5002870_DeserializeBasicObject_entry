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
public class ActionParameterCollection : IEnumerable<ActionParameter>, IEnumerable
{
	private const string SpGetActionParametersForActionId = "proc_ar_GetActionParametersForActionWithCount";

	private Action action;

	private IList<ActionParameter> actionParameters;

	internal ActionParameterCollection(Action a)
	{
		action = a;
	}

	public IEnumerator<ActionParameter> GetEnumerator()
	{
		EnsureActionParameters();
		return actionParameters.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<ActionParameter>)this).GetEnumerator();
	}

	public ActionParameter Create(string name, bool isCached, byte index)
	{
		FormDigestWrapper.ValidateFormDigest();
		return Create(name, isCached, index, resolveName: true);
	}

	public ActionParameter Create(byte idOrdinal, bool isCached, byte index)
	{
		FormDigestWrapper.ValidateFormDigest();
		return ActionParameter.Create(idOrdinal, isCached, index, action);
	}

	internal ActionParameter Create(string name, bool isCached, byte index, bool resolveName)
	{
		FormDigestWrapper.ValidateFormDigest();
		return ActionParameter.Create(name, isCached, index, action, resolveName);
	}

	internal void EnsureActionParameters()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetActionParametersForActionWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@actionId", action.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			actionParameters = new List<ActionParameter>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				actionParameters.Add(new ActionParameter((string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], (byte)sqlDataReader["Index"], Convert.ToUInt32((int)sqlDataReader["ActionId"]), Convert.ToUInt32((int)sqlDataReader["Id"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
