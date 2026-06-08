using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class LocalizedNameMaterializer : ILocalizedNameMaterializer
{
	private const int MaxLocalizedNameCount = 100;

	private const string SpGetLocalizedNamesForMetadataObject = "proc_ar_GetAllLocalizedNamesForMetadataObjectWithCount";

	private const string ColNameLcid = "LCID";

	private const string ColNameLocalizedName = "LocalizedName";

	private static readonly LocalizedNameMaterializer instance = new LocalizedNameMaterializer();

	public static ILocalizedNameMaterializer Value => instance;

	protected LocalizedNameMaterializer()
	{
	}

	public IDictionary GetLocalizedNamesForObject(uint metadataObjectId)
	{
		IDictionary dictionary = null;
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAllLocalizedNamesForMetadataObjectWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", metadataObjectId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			int num = 0;
			sqlDataReader.Read();
			num = sqlDataReader.GetInt32(0);
			dictionary = new HybridDictionary(num);
			sqlDataReader.Read();
			if (num > 100)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8978), new object[2] { metadataObjectId, 100 }));
			}
			sqlDataReader.NextResult();
			for (int i = 0; i < num; i = checked(i + 1))
			{
				sqlDataReader.Read();
				int num2 = (int)sqlDataReader["LCID"];
				string value = (string)sqlDataReader["LocalizedName"];
				if (!dictionary.Contains(num2))
				{
					dictionary[num2] = value;
					continue;
				}
				throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8979), new object[2] { metadataObjectId, num2 }), null, "LocalizedNames");
			}
			return dictionary;
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
