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
internal class IdentifierMaterializer : AbstractMaterializer, IIdentifierMaterializer, IMetadataObjectMaterializer
{
	private const string SpGetIdentifierById = "proc_ar_GetIdentifierById";

	private const string SpGetIdentifiersForEntityWithCount = "proc_ar_GetIdentifiersForEntityWithCount";

	private const int MaxIdentifierCount = 2000;

	private const int MaxIdentifiersPerEntity = 20;

	private static readonly IdentifierMaterializer instance = new IdentifierMaterializer();

	private static readonly IdentifierBuilder builder = new IdentifierBuilder();

	public static IIdentifierMaterializer Value => instance;

	protected override int MaxObjectCount => 2000;

	protected IdentifierMaterializer()
	{
	}

	public uint[] GetIdentifierIdsForEntity(uint entityId)
	{
		uint[] array = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetIdentifiersForEntityWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@EntityId", entityId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int num = (int)sqlDataReader[0];
			if (num > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8974), new object[2]
				{
					20,
					CreateShell().GetType().Name
				}), CreateShell().GetType(), 20);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987633u, ULSCat.msoulscat_SPS_BusinessData, "Queried {0} Identifier records for Entity with Id '{1}'", num, entityId);
			}
			array = new uint[num];
			sqlDataReader.NextResult();
			ProcessRecordSet(array, sqlDataReader);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		ValidateIdentifiersForEntity(array);
		return array;
	}

	public IdentifierCollection GetIdentifierCollection(uint[] identifierIds)
	{
		IdentifierCollection identifierCollection = new IdentifierCollection(identifierIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in identifierIds)
			{
				Identifier item = (Identifier)GetByIdInternal(id);
				identifierCollection.Add(item);
			}
			return identifierCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateIdentifiersForEntity(uint[] identifierIds)
	{
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(identifierIds.Length);
			uint num = 0u;
			foreach (uint id in identifierIds)
			{
				Identifier identifier = (Identifier)GetByIdInternal(id);
				if (dictionary.ContainsKey(identifier.Name))
				{
					throw new DuplicateMetadataObjectException(identifier, "Name");
				}
				dictionary[identifier.Name] = identifier.Name;
				if (identifier.OrdinalNumber != num)
				{
					throw new InvalidMetadataObjectException(identifier, "OrdinalNumber");
				}
				num = checked(num + 1);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObject CreateShell()
	{
		return new Identifier();
	}

	protected override string GetLoadByIdStoredProcName()
	{
		return "proc_ar_GetIdentifierById";
	}

	protected override MetadataObjectBuilder GetBuilder()
	{
		return builder;
	}
}
