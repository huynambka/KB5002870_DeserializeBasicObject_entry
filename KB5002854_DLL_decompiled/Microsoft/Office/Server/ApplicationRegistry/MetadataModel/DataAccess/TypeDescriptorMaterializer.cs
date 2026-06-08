using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class TypeDescriptorMaterializer : AbstractMaterializer, ITypeDescriptorMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetTypeDescriptorById = "proc_ar_GetTypeDescriptorById";

	private const string SpGetRootTypeDescriptorForParameter = "proc_ar_GetRootTypeDescriptorForParameter";

	private const string SpGetChildTypeDescriptorsForTypeDescriptorWithCount = "proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount";

	private const string SpGetTypeDescriptorsForFilterDescriptorWithCount = "proc_ar_GetTypeDescriptorsForFilterDescriptorWithCount";

	private const int MaxTypeDescriptorCount = 150000;

	private const int MaxTypeDescriptorsPerTypeDescriptor = 300;

	private const int MaxTypeDescriptorsPerFilterDescriptor = 10;

	private static readonly TypeDescriptorMaterializer instance = new TypeDescriptorMaterializer();

	private static readonly TypeDescriptorBuilder builder = new TypeDescriptorBuilder();

	public static ITypeDescriptorMaterializer Value => instance;

	protected override int MaxObjectCount => 150000;

	protected TypeDescriptorMaterializer()
	{
	}

	public uint GetRootTypeDescriptorId(uint parameterId)
	{
		TypeDescriptor typeDescriptor = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetRootTypeDescriptorForParameter");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@ParameterId", parameterId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (!sqlDataReader.Read())
			{
				throw new MetadataObjectNotFoundException(CreateShell().GetType(), "ParameterId=" + parameterId);
			}
			typeDescriptor = (TypeDescriptor)CreateShell();
			GetBuilder().MaterializeInto(typeDescriptor, sqlDataReader);
			if (sqlDataReader.Read())
			{
				throw new DuplicateMetadataObjectException(typeDescriptor, "ParameterId");
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		return typeDescriptor.Id;
	}

	public uint[] GetChildTypeDescriptorIds(uint parentTypeDescriptorId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@ParentTypeDescriptorId", parentTypeDescriptorId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 300)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8990), new object[2]
				{
					300,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 300);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987688u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} TypeDescriptor records for TypeDescriptor with Id '{1}'", num, parentTypeDescriptorId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateChildTypeDescriptorsForParent(array, parentTypeDescriptorId);
		return array;
	}

	public uint[] GetTypeDescriptorIdsForFilterDescriptor(uint filterDescriptorId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetTypeDescriptorsForFilterDescriptorWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@FilterDescriptorId", filterDescriptorId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 10)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8991), new object[2]
				{
					10,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 10);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987689u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} TypeDescriptor records for FilterDescriptor with Id '{1}'", num, filterDescriptorId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
			return array;
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	public TypeDescriptorCollection GetTypeDescriptorCollection(uint[] typeDescriptorIds)
	{
		TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection(typeDescriptorIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in typeDescriptorIds)
			{
				TypeDescriptor item = (TypeDescriptor)GetByIdInternal(id);
				typeDescriptorCollection.Add(item);
			}
			return typeDescriptorCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateChildTypeDescriptorsForParent(uint[] childTypeDescriptorIds, uint parentTypeDescriptorId)
	{
		Parameter parameter = TypeDescriptor.GetById(parentTypeDescriptorId).GetParameter();
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in childTypeDescriptorIds)
			{
				TypeDescriptor typeDescriptor = (TypeDescriptor)GetByIdInternal(id);
				if (typeDescriptor.GetParameter().Id != parameter.Id)
				{
					throw new InvalidMetadataObjectException(typeDescriptor, "Parameter");
				}
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new TypeDescriptor();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetTypeDescriptorById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
