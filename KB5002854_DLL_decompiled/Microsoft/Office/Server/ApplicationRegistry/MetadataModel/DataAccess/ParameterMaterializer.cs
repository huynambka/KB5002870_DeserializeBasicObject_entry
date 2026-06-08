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
internal class ParameterMaterializer : AbstractMaterializer, IParameterMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetParameterById = "proc_ar_GetParameterById";

	private const string SpGetParametersForMethodWithCount = "proc_ar_GetParametersForMethodWithCount";

	private const int MaxParameterCount = 30000;

	private const int MaxParametersPerMethod = 255;

	private static readonly ParameterMaterializer instance = new ParameterMaterializer();

	private static readonly ParameterBuilder builder = new ParameterBuilder();

	public static IParameterMaterializer Value => instance;

	protected override int MaxObjectCount => 30000;

	protected ParameterMaterializer()
	{
	}

	public uint[] GetParameterIdsForMethod(uint methodId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetParametersForMethodWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MethodId", methodId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 255)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8984), new object[2]
				{
					255,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 255);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987686u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Parameter records for Method with Id '{1}'", num, methodId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateParametersForMethod(array);
		return array;
	}

	public ParameterCollection GetParameterCollection(uint[] parameterIds)
	{
		ParameterCollection parameterCollection = new ParameterCollection(parameterIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in parameterIds)
			{
				Parameter item = (Parameter)GetByIdInternal(id);
				parameterCollection.Add(item);
			}
			return parameterCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public ParameterCollection GetInputParameterCollection(uint[] parameterIds)
	{
		ParameterCollection parameterCollection = new ParameterCollection(parameterIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in parameterIds)
			{
				Parameter parameter = (Parameter)GetByIdInternal(id);
				if (parameter.Direction != DirectionType.Return)
				{
					parameterCollection.Add(parameter);
				}
			}
			return parameterCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateParametersForMethod(uint[] parameterIds)
	{
		AcquireCacheReadLock();
		try
		{
			bool flag = false;
			IDictionary<uint, uint> dictionary = new Dictionary<uint, uint>(parameterIds.Length);
			foreach (uint id in parameterIds)
			{
				Parameter parameter = (Parameter)GetByIdInternal(id);
				if (!dictionary.ContainsKey(parameter.OrdinalNumber))
				{
					dictionary[parameter.OrdinalNumber] = parameter.OrdinalNumber;
					if (parameter.Direction == DirectionType.Return)
					{
						if (flag)
						{
							throw new DuplicateMetadataObjectException(parameter, "Direction");
						}
						flag = true;
					}
					continue;
				}
				throw new DuplicateMetadataObjectException(parameter, "OrdinalNumber");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new Parameter();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetParameterById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
