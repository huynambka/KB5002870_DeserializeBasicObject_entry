using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class FilterDescriptorMaterializer : AbstractMaterializer, IFilterDescriptorMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetFilterDescriptorsForMethodWithCount = "proc_ar_GetFilterDescriptorsForMethodWithCount";

	private const string SpGetFilterDescriptorById = "proc_ar_GetFilterDescriptorById";

	private const int MaxFilterDescriptorCount = 20000;

	private const int MaxFilterDescriptorsPerMethod = 200;

	private static readonly FilterDescriptorMaterializer instance = new FilterDescriptorMaterializer();

	private static readonly FilterDescriptorBuilder builder = new FilterDescriptorBuilder();

	public static IFilterDescriptorMaterializer Value => instance;

	protected override int MaxObjectCount => 20000;

	protected FilterDescriptorMaterializer()
	{
	}

	public uint[] GetFilterDescriptorIdsForMethod(uint methodId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetFilterDescriptorsForMethodWithCount");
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
			if (num > 200)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8973), new object[2]
				{
					200,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 200);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987632u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} FilterDescriptor records for Method with Id '{1}'", num, methodId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateFilterDescriptorsForMethod(array);
		return array;
	}

	public FilterDescriptorCollection GetUserInputFilterDescriptorCollection(uint[] filterDescriptorIds)
	{
		FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in filterDescriptorIds)
			{
				FilterDescriptor filterDescriptor = (FilterDescriptor)GetByIdInternal(id);
				if (filterDescriptor.FilterType.IsSubclassOf(typeof(UserInputFilter)))
				{
					filterDescriptorCollection.Add(filterDescriptor);
				}
			}
			return filterDescriptorCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public FilterDescriptorCollection GetSystemFilterDescriptorCollection(uint[] filterDescriptorIds)
	{
		FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in filterDescriptorIds)
			{
				FilterDescriptor filterDescriptor = (FilterDescriptor)GetByIdInternal(id);
				if (!filterDescriptor.FilterType.IsSubclassOf(typeof(UserInputFilter)))
				{
					filterDescriptorCollection.Add(filterDescriptor);
				}
			}
			return filterDescriptorCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateFilterDescriptorsForMethod(uint[] filterDescriptorIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(filterDescriptorIds.Length);
			foreach (uint id in filterDescriptorIds)
			{
				FilterDescriptor filterDescriptor = (FilterDescriptor)GetByIdInternal(id);
				if (dictionary.ContainsKey(filterDescriptor.Name))
				{
					throw new DuplicateMetadataObjectException(filterDescriptor, "Name");
				}
				dictionary[filterDescriptor.Name] = filterDescriptor.Name;
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new FilterDescriptor();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetFilterDescriptorById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
