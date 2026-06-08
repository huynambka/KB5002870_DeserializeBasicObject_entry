using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LobSystemCollection : IEnumerable<LobSystem>, IEnumerable
{
	private const string SpGetAllSystemsWithCount = "proc_ar_GetAllSystemsWithCount";

	private const string SpGetSystemsLikeNameWithCount = "proc_ar_GetSystemsLikeNameWithCount";

	private IList<LobSystem> lobSystems;

	private string searchLikeName;

	internal LobSystemCollection()
	{
		lobSystems = new List<LobSystem>();
		searchLikeName = null;
	}

	internal LobSystemCollection(string searchLikeName)
	{
		if (searchLikeName == null)
		{
			throw new ArgumentNullException("searchLikeName");
		}
		if (searchLikeName != null && searchLikeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8707));
		}
		lobSystems = new List<LobSystem>();
		this.searchLikeName = searchLikeName;
	}

	public IEnumerator<LobSystem> GetEnumerator()
	{
		EnsureLobSystems(searchLikeName);
		return lobSystems.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<LobSystem>)this).GetEnumerator();
	}

	public LobSystem Create(string name, bool isCached, string systemUtilityTypeName, string connectionManagerTypeName, string entityInstanceTypeName)
	{
		FormDigestWrapper.ValidateFormDigest();
		return LobSystem.Create(name, isCached, systemUtilityTypeName, connectionManagerTypeName, entityInstanceTypeName);
	}

	internal void EnsureLobSystems(string searchLikeName)
	{
		lobSystems.Clear();
		SqlCommand sqlCommand = null;
		if (searchLikeName == null)
		{
			sqlCommand = new SqlCommand("proc_ar_GetAllSystemsWithCount");
		}
		else
		{
			sqlCommand = new SqlCommand("proc_ar_GetSystemsLikeNameWithCount");
			SqlParameter sqlParameter = new SqlParameter("@MetadataObjectName", (searchLikeName != null) ? ((IConvertible)searchLikeName.ToUpper(MetadataObject.MetadataObjectNameCultureInfo)) : ((IConvertible)DBNull.Value));
			sqlParameter.SqlDbType = SqlDbType.NVarChar;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter("@LCID", CultureInfo.CurrentUICulture.LCID);
			sqlParameter2.SqlDbType = SqlDbType.Int;
			sqlCommand.Parameters.Add(sqlParameter2);
		}
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			lobSystems = new List<LobSystem>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				lobSystems.Add(new LobSystem(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], (string)sqlDataReader["SystemUtilityTypeName"], (string)sqlDataReader["ConnectionFactoryTypeName"], (string)sqlDataReader["SystemEntityTypeName"], "1.0"));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
