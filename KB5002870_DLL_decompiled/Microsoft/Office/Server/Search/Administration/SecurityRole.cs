using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SecurityRole
{
	private const string AddSecurityRole = "dbo.proc_MSS_AddSecurityRole";

	private const string UpdateSecurityRole = "dbo.proc_MSS_UpdateSecurityRole";

	private const string DeleteSecurityRole = "dbo.proc_MSS_DeleteSecurityRole";

	private const string GetSecurityRole = "dbo.proc_MSS_GetSecurityRole";

	private string m_RoleName;

	private Guid m_Tenant;

	private byte[] m_SPAcl;

	private DateTime m_ModifiedTime;

	private SearchServiceApplication m_SearchApplication;

	public string RoleName
	{
		get
		{
			return m_RoleName;
		}
		set
		{
			m_RoleName = value;
		}
	}

	public Guid TenantId
	{
		get
		{
			return m_Tenant;
		}
		set
		{
			m_Tenant = value;
		}
	}

	public SPAcl<SecurityRoleRights> Acl
	{
		get
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			SPAclFormatter sPAclFormatter = new SPAclFormatter();
			string serializedAcl = ((m_SPAcl != null) ? uTF8Encoding.GetString(m_SPAcl) : null);
			return sPAclFormatter.Deserialize<SecurityRoleRights>(serializedAcl);
		}
		set
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			SPAclFormatter sPAclFormatter = new SPAclFormatter();
			string s = sPAclFormatter.Serialize<SecurityRoleRights>(value);
			m_SPAcl = uTF8Encoding.GetBytes(s);
		}
	}

	public SearchServiceApplication SearchApplication => m_SearchApplication;

	public DateTime ModifiedTime => m_ModifiedTime.ToLocalTime();

	public static string CrawlLogReadRole => "CrawlLogReadRole";

	public SecurityRole(SearchServiceApplication searchApplication)
	{
		m_SearchApplication = searchApplication;
	}

	public SecurityRole(SearchServiceApplication searchApplication, Guid tenant, string roleName)
		: this(searchApplication)
	{
		m_RoleName = roleName;
		m_Tenant = tenant;
	}

	public bool DoesRoleExists()
	{
		CheckForArgNotNull();
		bool result = false;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSecurityRole"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@TenantId", TenantId));
			sqlCommand.Parameters.Add(new SqlParameter("@RoleName", RoleName));
			ULS.SendTraceTag(1352146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Checking if the role with name '{0}' exists in tenant '{1}'", RoleName, TenantId);
			SqlSession sqlSession = SearchApplication.SearchAdminDatabase.SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.HasRows)
			{
				result = true;
			}
		}
		return result;
	}

	public SPAcl<SecurityRoleRights> GetSPAcl()
	{
		Refresh();
		return Acl;
	}

	public void Update()
	{
		CheckForArgNotNull();
		string text = null;
		text = ((!DoesRoleExists()) ? "dbo.proc_MSS_AddSecurityRole" : "dbo.proc_MSS_UpdateSecurityRole");
		using SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@TenantId", TenantId));
		sqlCommand.Parameters.Add(new SqlParameter("@RoleName", RoleName));
		sqlCommand.Parameters.Add(new SqlParameter("@SPAcl", m_SPAcl));
		sqlCommand.Parameters.Add(new SqlParameter("@ModifiedTime", DateTime.UtcNow));
		DateTime modifiedTime = m_ModifiedTime;
		Refresh();
		if (!modifiedTime.Equals(m_ModifiedTime))
		{
			throw new UpdatedConcurrencyException("");
		}
		SqlSession sqlSession = SearchApplication.SearchAdminDatabase.SqlSession;
		sqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(1352147u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating the acl to '{0}' for role '{1}' in tenant '{2}'", m_SPAcl, RoleName, TenantId);
	}

	public void Delete()
	{
		CheckForArgNotNull();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteSecurityRole");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@TenantId", TenantId));
		sqlCommand.Parameters.Add(new SqlParameter("@RoleName", RoleName));
		SqlSession sqlSession = SearchApplication.SearchAdminDatabase.SqlSession;
		sqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(1352148u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting the role '{0}' in tenant '{1}'", RoleName, TenantId);
	}

	private void CheckForArgNotNull()
	{
		Exception ex = null;
		if ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null)
		{
			ex = new ArgumentException("SearchApplication");
		}
		else
		{
			_ = TenantId;
			if (RoleName == null)
			{
				ex = new ArgumentException("RoleName");
			}
		}
		if (ex != null)
		{
			ULS.SendExceptionExTag(1622536u, ULSCat.msoulscat_SEARCH_Admin, ex, "", "Exception stacktrace: {0}", ex.StackTrace);
			throw ex;
		}
	}

	private void Refresh()
	{
		CheckForArgNotNull();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSecurityRole");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@TenantId", TenantId));
		sqlCommand.Parameters.Add(new SqlParameter("@RoleName", RoleName));
		ULS.SendTraceTag(1352149u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Getting the acl for role '{0}' in tenant '{1}'", RoleName, TenantId);
		SqlSession sqlSession = SearchApplication.SearchAdminDatabase.SqlSession;
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if (sqlDataReader.GetValue(0) != null && !typeof(DBNull).IsInstanceOfType(sqlDataReader.GetValue(0)))
			{
				m_SPAcl = (byte[])sqlDataReader.GetValue(0);
			}
			m_ModifiedTime = (DateTime)sqlDataReader.GetValue(1);
		}
	}
}
