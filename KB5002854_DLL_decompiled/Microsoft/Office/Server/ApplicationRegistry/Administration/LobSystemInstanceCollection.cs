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
public class LobSystemInstanceCollection : IEnumerable<LobSystemInstance>, IEnumerable
{
	private const string SpGetAllSystemInstancesWithCount = "proc_ar_GetAllSystemInstancesWithCount";

	private const string SpGetAllSystemInstancesLikeNameWithCount = "proc_ar_GetAllSystemInstancesLikeNameWithCount";

	private const string SpGetSystemInstancesForSystemWithCount = "proc_ar_GetSystemInstancesForSystemWithCount";

	private LobSystem lobSystem;

	private IList<LobSystemInstance> lobSystemInstances;

	private string searchLikeName;

	internal LobSystemInstanceCollection()
	{
		lobSystem = null;
		searchLikeName = null;
	}

	internal LobSystemInstanceCollection(LobSystem lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		this.lobSystem = lobSystem;
		searchLikeName = null;
	}

	internal LobSystemInstanceCollection(string searchLikeName)
	{
		if (searchLikeName == null)
		{
			throw new ArgumentNullException("searchLikeName");
		}
		if (searchLikeName != null && searchLikeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8709), "searchLikeName");
		}
		this.searchLikeName = searchLikeName;
	}

	public IEnumerator<LobSystemInstance> GetEnumerator()
	{
		EnsureLobSystemInstances(lobSystem, searchLikeName);
		return lobSystemInstances.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<LobSystemInstance>)this).GetEnumerator();
	}

	public LobSystemInstance Create(string name, bool isCached)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (lobSystem != null)
		{
			return LobSystemInstance.Create(name, isCached, lobSystem);
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8710));
	}

	public LobSystemInstance Create(string name, bool isCached, LobSystem lobSystem)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (lobSystem != null)
		{
			return LobSystemInstance.Create(name, isCached, lobSystem);
		}
		throw new ArgumentNullException("lobSystem");
	}

	private void EnsureLobSystemInstances(LobSystem lobSystem, string searchLikeName)
	{
		SqlCommand sqlCommand = null;
		if (lobSystem != null)
		{
			sqlCommand = new SqlCommand("proc_ar_GetSystemInstancesForSystemWithCount");
			SqlParameter sqlParameter = new SqlParameter("@SystemId", lobSystem.Id);
			sqlParameter.SqlDbType = SqlDbType.Int;
			sqlCommand.Parameters.Add(sqlParameter);
		}
		else if (searchLikeName == null)
		{
			sqlCommand = new SqlCommand("proc_ar_GetAllSystemInstancesWithCount");
		}
		else
		{
			sqlCommand = new SqlCommand("proc_ar_GetAllSystemInstancesLikeNameWithCount");
			SqlParameter sqlParameter2 = new SqlParameter("@SystemInstanceName", (searchLikeName != null) ? ((IConvertible)searchLikeName.ToUpper(MetadataObject.MetadataObjectNameCultureInfo)) : ((IConvertible)DBNull.Value));
			sqlParameter2.SqlDbType = SqlDbType.NVarChar;
			sqlCommand.Parameters.Add(sqlParameter2);
			SqlParameter sqlParameter3 = new SqlParameter("@LCID", CultureInfo.CurrentUICulture.LCID);
			sqlParameter3.SqlDbType = SqlDbType.Int;
			sqlCommand.Parameters.Add(sqlParameter3);
		}
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			lobSystemInstances = new List<LobSystemInstance>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				lobSystemInstances.Add(new LobSystemInstance(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["SystemId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
