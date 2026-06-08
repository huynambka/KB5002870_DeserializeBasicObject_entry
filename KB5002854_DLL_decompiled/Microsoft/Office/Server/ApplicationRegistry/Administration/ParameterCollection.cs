using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ParameterCollection : IEnumerable<Parameter>, IEnumerable
{
	private const string SpGetParametersByMethodId = "proc_ar_GetParametersForMethodWithCount";

	private Method method;

	private IList<Parameter> parameters;

	internal ParameterCollection(Method method)
	{
		this.method = method;
		if (this.method == null)
		{
			throw new ArgumentNullException("method");
		}
	}

	public IEnumerator<Parameter> GetEnumerator()
	{
		EnsureParameters();
		return parameters.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Parameter>)this).GetEnumerator();
	}

	public Parameter Create(string name, bool isCached, DirectionType direction, string typeReflectorTypeName)
	{
		FormDigestWrapper.ValidateFormDigest();
		return Parameter.Create(name, isCached, direction, typeReflectorTypeName, method);
	}

	private void EnsureParameters()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetParametersForMethodWithCount");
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
			parameters = new List<Parameter>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				uint num = Convert.ToUInt32((int)sqlDataReader["Id"]);
				try
				{
					byte b = (byte)sqlDataReader["Direction"];
					if (!Enum.IsDefined(typeof(DirectionType), (int)b))
					{
						throw new InvalidMetadataObjectException(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "Direction", typeof(Parameter));
					}
					parameters.Add(new Parameter(num, (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), (byte)sqlDataReader["OrdinalNumber"], (DirectionType)Enum.ToObject(typeof(DirectionType), b), Type.GetType((string)sqlDataReader["TypeReflectorTypeName"], throwOnError: true)));
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, num, (string)sqlDataReader["Name"], "TypeReflectorTypeName", typeof(Parameter));
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, num, (string)sqlDataReader["Name"], "TypeReflectorTypeName", typeof(Parameter));
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, num, (string)sqlDataReader["Name"], "TypeReflectorTypeName", typeof(Parameter));
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, num, (string)sqlDataReader["Name"], "TypeReflectorTypeName", typeof(Parameter));
				}
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
