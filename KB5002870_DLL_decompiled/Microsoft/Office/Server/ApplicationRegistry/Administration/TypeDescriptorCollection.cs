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
public class TypeDescriptorCollection : IEnumerable<TypeDescriptor>, IEnumerable
{
	private const string SpGetChildTypeDescriptorsByTypeDescriptorId = "proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount";

	private TypeDescriptor parentTypeDescriptor;

	private IList<TypeDescriptor> childTypeDescriptors;

	internal TypeDescriptorCollection(TypeDescriptor parentTypeDescriptor)
	{
		this.parentTypeDescriptor = parentTypeDescriptor;
		if (this.parentTypeDescriptor == null)
		{
			throw new ArgumentNullException("parentTypeDescriptor");
		}
	}

	public IEnumerator<TypeDescriptor> GetEnumerator()
	{
		EnsureChildTypeDescriptors();
		return childTypeDescriptors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<TypeDescriptor>)this).GetEnumerator();
	}

	public TypeDescriptor Create(string name, bool isCached, string typeName, Identifier identifier, FilterDescriptor filterDescriptor, bool isCollection)
	{
		FormDigestWrapper.ValidateFormDigest();
		return TypeDescriptor.Create(name, isCached, typeName, identifier, filterDescriptor, isCollection, parentTypeDescriptor.Parameter, parentTypeDescriptor);
	}

	private void EnsureChildTypeDescriptors()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@ParentTypeDescriptorId", parentTypeDescriptor.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			childTypeDescriptors = new List<TypeDescriptor>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				object obj = sqlDataReader["IdentifierId"];
				object obj2 = sqlDataReader["FilterDescriptorId"];
				childTypeDescriptors.Add(new TypeDescriptor(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["ParameterId"]), parentTypeDescriptor.Id, (string)sqlDataReader["TypeName"], (bool)sqlDataReader["ContainsIdentifier"], (obj != DBNull.Value) ? Convert.ToUInt32((int)obj) : 0u, (bool)sqlDataReader["ContainsFilterDescriptor"], (obj2 != DBNull.Value) ? Convert.ToUInt32((int)obj2) : 0u, (bool)sqlDataReader["IsCollection"]));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
