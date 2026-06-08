using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DefaultValueMaterializer : IDefaultValueMaterializer
{
	private const int MaxDefaultValueCount = 15;

	private const string SpGetDefaultValuesForTypeDescriptor = "proc_ar_GetDefaultValuesForTypeDescriptor";

	private const string ColNameId = "Id";

	private const string ColNameValue = "Value";

	private const string ColNameMethodInstanceId = "MethodInstanceId";

	private static readonly DefaultValueMaterializer instance = new DefaultValueMaterializer();

	private uint cacheInvalidateStamp;

	public static IDefaultValueMaterializer Value => instance;

	public uint CacheInvalidationStamp => cacheInvalidateStamp;

	protected DefaultValueMaterializer()
	{
	}

	public void InvalidateCachedRelationships()
	{
		checked
		{
			if (cacheInvalidateStamp < uint.MaxValue)
			{
				cacheInvalidateStamp++;
			}
			else
			{
				cacheInvalidateStamp = 0u;
			}
		}
	}

	public IDictionary GetDefaultValuesForTypeDescriptor(uint typeDescriptorId)
	{
		IDictionary dictionary = new HybridDictionary();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetDefaultValuesForTypeDescriptor");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@TypeDescriptorId", typeDescriptorId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			int num = 0;
			while (sqlDataReader.Read())
			{
				if ((int)sqlDataReader["MethodInstanceId"] < 1)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8962), new object[1] { (int)sqlDataReader["Id"] }));
				}
				uint num2 = Convert.ToUInt32((int)sqlDataReader["MethodInstanceId"]);
				if (!dictionary.Contains(num2))
				{
					object obj = sqlDataReader["Value"];
					if (obj is byte[])
					{
						try
						{
							obj = SqlVariantFormatter.FromSqlVariant(obj);
						}
						catch (SerializationException inner)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8963), new object[1] { sqlDataReader["Id"] }), inner);
						}
					}
					dictionary[num2] = obj;
					if (dictionary[num2] is string text && text.StartsWith("__pvtSerial", StringComparison.Ordinal))
					{
						string[] array = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						TypeDescriptor byId = TypeDescriptor.GetById(typeDescriptorId);
						LobSystem lobSystem = byId.GetParameter().GetMethod().GetDataClass()
							.GetLobSystem();
						ITypeReflector typeReflector = byId.GetParameter().TypeReflector;
						Type enumType = typeReflector.ResolveDotNetType(array[2] + "," + lobSystem.Name);
						dictionary[num2] = Enum.ToObject(enumType, Convert.ToInt64(array[1], CultureInfo.CurrentCulture));
					}
					num = checked(num + 1);
					if (num > 15)
					{
						throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8964), new object[2] { typeDescriptorId, 15 }));
					}
					continue;
				}
				throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8965), new object[1] { (int)sqlDataReader["Id"] }));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		int num3 = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		return num3 switch
		{
			-2 => throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8966), new object[1] { typeDescriptorId }), GetType(), "Id="), 
			0 => dictionary, 
			_ => throw new MetadataException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8967), new object[1] { num3 }), typeof(Identifier)), 
		};
	}
}
