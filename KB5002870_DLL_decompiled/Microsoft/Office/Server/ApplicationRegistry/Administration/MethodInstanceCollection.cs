using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MethodInstanceCollection : IEnumerable<MethodInstance>, IEnumerable
{
	private const string SpGetMethodInstancesForDataClassId = "proc_ar_GetMethodInstancesForDataClassWithCount";

	private const string SpGetMethodInstancesByMethodId = "proc_ar_GetMethodInstancesForMethodWithCount";

	private const string SpGetAssociationsForDataClassWithCount = "proc_ar_GetAssociationsForDataClassWithCount";

	private const string SpGetAssociationsForMethodWithCount = "proc_ar_GetAssociationsForMethodWithCount";

	private Method method;

	private Entity entity;

	private IList<MethodInstance> methodInstances;

	internal MethodInstanceCollection(Method method)
	{
		this.method = method;
		if (this.method == null)
		{
			throw new ArgumentNullException("method");
		}
	}

	internal MethodInstanceCollection(Entity entity)
	{
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
	}

	public IEnumerator<MethodInstance> GetEnumerator()
	{
		if (method != null)
		{
			EnsureMethodInstances(method);
		}
		else if (entity != null)
		{
			EnsureMethodInstances(entity);
		}
		return methodInstances.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<MethodInstance>)this).GetEnumerator();
	}

	public MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (method != null)
		{
			return MethodInstance.Create(name, isCached, returnTypeDescriptor, type, method);
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8731));
	}

	public MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, Method method)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (method != null)
		{
			return MethodInstance.Create(name, isCached, returnTypeDescriptor, type, method);
		}
		throw new ArgumentNullException("method");
	}

	private void EnsureMethodInstances(Method method)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodInstancesForMethodWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@methodId", method.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			methodInstances = new List<MethodInstance>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				byte b = (byte)sqlDataReader["Type"];
				if (!Enum.IsDefined(typeof(MethodInstanceType), (int)b))
				{
					throw new InvalidMetadataObjectException(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "MethodInstanceType", GetType());
				}
				methodInstances.Add(new MethodInstance(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), (MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), b), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		sqlCommand = new SqlCommand("proc_ar_GetAssociationsForMethodWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlParameter = new SqlParameter("@methodId", method.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				methodInstances.Add(new Association(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	private void EnsureMethodInstances(Entity entity)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodInstancesForDataClassWithCount");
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
			methodInstances = new List<MethodInstance>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				methodInstances.Add(new MethodInstance(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), (MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)sqlDataReader["Type"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		sqlCommand = new SqlCommand("proc_ar_GetAssociationsForDataClassWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlParameter = new SqlParameter("@classId", entity.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				methodInstances.Add(new Association(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
