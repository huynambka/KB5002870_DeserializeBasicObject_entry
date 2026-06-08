using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FilterDescriptorCollection : IEnumerable<FilterDescriptor>, IEnumerable
{
	private const string SpGetFiltersForMethodId = "proc_ar_GetFilterDescriptorsForMethodWithCount";

	private Method method;

	private IList<FilterDescriptor> filterDescriptors;

	internal FilterDescriptorCollection(Method method)
	{
		this.method = method;
		if (this.method == null)
		{
			throw new ArgumentNullException("method");
		}
	}

	public IEnumerator<FilterDescriptor> GetEnumerator()
	{
		EnsureFilterDescriptors();
		return filterDescriptors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<FilterDescriptor>)this).GetEnumerator();
	}

	public FilterDescriptor Create(string name, bool isCached, string typeName)
	{
		FormDigestWrapper.ValidateFormDigest();
		return FilterDescriptor.Create(name, isCached, typeName, method);
	}

	internal void EnsureFilterDescriptors()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetFilterDescriptorsForMethodWithCount");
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
			filterDescriptors = new List<FilterDescriptor>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				try
				{
					filterDescriptors.Add(new FilterDescriptor(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Type.GetType((string)sqlDataReader["TypeName"], throwOnError: true)));
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
