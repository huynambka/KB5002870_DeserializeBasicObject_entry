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
public class MethodCollection : IEnumerable<Method>, IEnumerable
{
	private const string SpGetMethodsForDataClassId = "proc_ar_GetMethodsForDataClassWithCount";

	private Entity entity;

	private IList<Method> methods;

	internal MethodCollection(Entity entity)
	{
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
	}

	public IEnumerator<Method> GetEnumerator()
	{
		EnsureMethods();
		return methods.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Method>)this).GetEnumerator();
	}

	public Method Create(string name, bool isCached, bool isStatic)
	{
		FormDigestWrapper.ValidateFormDigest();
		return Method.Create(name, isCached, isStatic, entity);
	}

	private void EnsureMethods()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodsForDataClassWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@classId", entity.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			methods = new List<Method>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				methods.Add(new Method(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["ClassId"]), (bool)sqlDataReader["IsStatic"]));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
