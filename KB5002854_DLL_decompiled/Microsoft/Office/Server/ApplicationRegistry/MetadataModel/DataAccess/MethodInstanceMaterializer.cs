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
internal class MethodInstanceMaterializer : AbstractMaterializer, IMethodInstanceMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetMethodInstanceById = "proc_ar_GetMethodInstanceById";

	private const string SpGetMethodInstancesForDataClassWithCount = "proc_ar_GetMethodInstancesForDataClassWithCount";

	private const int MaxMethodInstanceCount = 15000;

	private const int MaxMethodInstancesPerMethod = 15;

	private static readonly MethodInstanceMaterializer instance = new MethodInstanceMaterializer();

	private static readonly MethodInstanceBuilder builder = new MethodInstanceBuilder();

	private static IAssociationMaterializer associationMaterializer = MaterializerFactory.CreateAssociationMaterializer();

	public static IMethodInstanceMaterializer Value => instance;

	protected override int MaxObjectCount => 15000;

	protected MethodInstanceMaterializer()
	{
	}

	protected override MetadataObject GetByIdInternal(uint id)
	{
		if (TryGetByIdInternal(id))
		{
			return base.GetByIdInternal(id);
		}
		Association association = null;
		try
		{
			association = (Association)associationMaterializer.GetById(id);
		}
		catch (MetadataObjectNotFoundException)
		{
			throw new MetadataObjectNotFoundException(CreateShell().GetType(), "Id=" + id.ToString(NumberFormatInfo.InvariantInfo));
		}
		if (association.IsCached)
		{
			if (SetById(id, association))
			{
				return association;
			}
			return base.GetByIdInternal(id);
		}
		return association;
	}

	protected virtual uint[] CombineAndCacheAssociationIds(uint[] methodInstanceIds, uint[] associationIds)
	{
		uint[] array = new uint[checked(methodInstanceIds.Length + associationIds.Length)];
		methodInstanceIds.CopyTo(array, 0);
		associationIds.CopyTo(array, methodInstanceIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in associationIds)
			{
				Association o = (Association)associationMaterializer.GetById(id);
				SetById(id, o);
			}
			return array;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public NamedMethodInstanceDictionary GetNamedMethodInstanceDictionary(uint[] methodInstanceIds)
	{
		NamedMethodInstanceDictionary namedMethodInstanceDictionary = new NamedMethodInstanceDictionary(methodInstanceIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in methodInstanceIds)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				namedMethodInstanceDictionary[methodInstance.Name] = methodInstance;
			}
			return namedMethodInstanceDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint[] GetMethodInstanceIdsForDataClass(uint dataClassId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodInstancesForDataClassWithCount");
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
			if (num > 15)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8980), new object[2]
				{
					15,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 15);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987641u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} MethodInstance records for Method with Id '{1}'", num, dataClassId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		uint[] associationIdsForDataClassId = associationMaterializer.GetAssociationIdsForDataClassId(dataClassId);
		uint[] array2 = CombineAndCacheAssociationIds(array, associationIdsForDataClassId);
		ValidateMethodInstancesForDataClass(array2);
		return array2;
	}

	public uint[] GetMethodInstanceIdsForMethod(uint methodId)
	{
		DataClass dataClass = Method.GetById(methodId).GetDataClass();
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(dataClass.Id);
		IList<uint> list = new List<uint>();
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				if (methodInstance.GetMethod().Id == methodId)
				{
					list.Add(methodInstance.Id);
				}
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
		uint[] array2 = new uint[list.Count];
		list.CopyTo(array2, 0);
		return array2;
	}

	public uint GetFinderMethodInstanceIdForEntity(uint entityId)
	{
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				if (methodInstance.MethodInstanceType == MethodInstanceType.Finder)
				{
					return methodInstance.Id;
				}
			}
			throw new MetadataObjectNotFoundException(CreateShell().GetType(), "MethodInstanceType=" + MethodInstanceType.Finder);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint GetSpecificFinderMethodInstanceIdForEntity(uint entityId)
	{
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
				{
					return methodInstance.Id;
				}
			}
			throw new MetadataObjectNotFoundException(CreateShell().GetType(), "MethodInstanceType=" + MethodInstanceType.SpecificFinder);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint[] GetViewAccessorMethodInstanceIdsForEntity(uint entityId)
	{
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			IList<uint> list = new List<uint>();
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				if (methodInstance.MethodInstanceType == MethodInstanceType.ViewAccessor)
				{
					list.Add(methodInstance.Id);
				}
			}
			uint[] array2 = new uint[list.Count];
			list.CopyTo(array2, 0);
			return array2;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint GetCheckAccessMethodInstanceIdForEntity(uint entityId)
	{
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				if (methodInstance.MethodInstanceType == MethodInstanceType.AccessChecker)
				{
					return methodInstance.Id;
				}
			}
			throw new MetadataObjectNotFoundException(CreateShell().GetType(), "MethodInstanceType=" + MethodInstanceType.AccessChecker);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateMethodInstancesForDataClass(uint[] methodInstanceIds)
	{
		AcquireCacheReadLock();
		try
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			IDictionary<string, string> dictionary = new Dictionary<string, string>(methodInstanceIds.Length);
			foreach (uint id in methodInstanceIds)
			{
				MethodInstance methodInstance = (MethodInstance)GetByIdInternal(id);
				if (!dictionary.ContainsKey(methodInstance.Name))
				{
					dictionary[methodInstance.Name] = methodInstance.Name;
					if (methodInstance.MethodInstanceType == MethodInstanceType.Finder)
					{
						if (flag)
						{
							throw new DuplicateMetadataObjectException(methodInstance, "MethodInstanceType");
						}
						flag = true;
					}
					if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
					{
						if (flag2)
						{
							throw new DuplicateMetadataObjectException(methodInstance, "MethodInstanceType");
						}
						flag2 = true;
					}
					if (methodInstance.MethodInstanceType != MethodInstanceType.GenericInvoker && !(methodInstance.GetMethod().GetDataClass() is Entity))
					{
						throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8981), methodInstance, "MethodInstanceType");
					}
					if (methodInstance.MethodInstanceType == MethodInstanceType.AccessChecker)
					{
						if (flag3)
						{
							throw new DuplicateMetadataObjectException(methodInstance, "MethodInstanceType");
						}
						flag3 = true;
					}
					continue;
				}
				throw new DuplicateMetadataObjectException(methodInstance, "Name");
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new MethodInstance();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetMethodInstanceById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
