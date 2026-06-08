using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class PropertyMaterializer : IPropertyMaterializer
{
	private const int MaxPropertyCount = 50;

	private const string SpGetPropertiesForMetadataObject = "proc_ar_GetPropertiesForMetadataObject";

	private const string ColNameName = "Name";

	private const string ColNameValue = "Value";

	private static readonly PropertyMaterializer instance = new PropertyMaterializer();

	private uint cacheInvalidateStamp;

	public static IPropertyMaterializer Value => instance;

	public uint CacheInvalidationStamp => cacheInvalidateStamp;

	protected PropertyMaterializer()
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

	public NamedPropertyDictionary GetPropertiesForObject(uint metadataObjectId)
	{
		NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetPropertiesForMetadataObject");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", metadataObjectId);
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
				string text = (string)sqlDataReader["Name"];
				object obj = sqlDataReader["Value"];
				if (obj is byte[])
				{
					try
					{
						obj = SqlVariantFormatter.FromSqlVariant(obj);
					}
					catch (SerializationException inner)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8985), new object[2]
						{
							sqlDataReader["Name"],
							metadataObjectId
						}), inner);
					}
				}
				if (!namedPropertyDictionary.ContainsKey(text))
				{
					namedPropertyDictionary[text] = obj;
					num = checked(num + 1);
					if (num > 50)
					{
						throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8986), new object[2] { metadataObjectId, 50 }));
					}
					continue;
				}
				throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8987), new object[2] { metadataObjectId, text }), null, "Name");
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		int num2 = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		return num2 switch
		{
			-2 => throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8988), new object[1] { metadataObjectId })), 
			0 => namedPropertyDictionary, 
			_ => throw new MetadataException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8989), new object[1] { num2 }), typeof(Identifier)), 
		};
	}
}
