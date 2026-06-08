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
internal class MethodMaterializer : AbstractMaterializer, IMethodMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetMethodById = "proc_ar_GetMethodById";

	private const string SpGetMethodsForDataClassWithCount = "proc_ar_GetMethodsForDataClassWithCount";

	private const int MaxMethodCount = 10000;

	private const int MaxMethodsPerDataClass = 50;

	private static readonly MethodMaterializer instance = new MethodMaterializer();

	private static readonly MethodBuilder builder = new MethodBuilder();

	public static IMethodMaterializer Value => instance;

	protected override int MaxObjectCount => 10000;

	protected MethodMaterializer()
	{
	}

	public uint[] GetMethodIdsForDataClass(uint dataClassId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodsForDataClassWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@ClassId", dataClassId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 50)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8982), new object[2]
				{
					50,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 50);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987681u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Method records for DataClass with Id '{1}'", num, dataClassId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateMethodsForDataClass(array);
		return array;
	}

	public NamedMethodDictionary GetNamedMethodDictionary(uint[] methodIds)
	{
		NamedMethodDictionary namedMethodDictionary = new NamedMethodDictionary(methodIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in methodIds)
			{
				Method method = (Method)GetByIdInternal(id);
				namedMethodDictionary[method.Name] = method;
			}
			return namedMethodDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateMethodsForDataClass(uint[] methodIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(methodIds.Length);
			foreach (uint id in methodIds)
			{
				Method method = (Method)GetByIdInternal(id);
				if (!dictionary.ContainsKey(method.Name))
				{
					dictionary[method.Name] = method.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException(method, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new Method();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetMethodById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
