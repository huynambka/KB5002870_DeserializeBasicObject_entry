using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteSequence : SPActionSequence, ISchemaVersioned
{
	private SPSite m_site;

	private SPContentDatabase m_contentDatabase;

	private Version m_verSchema;

	private Version m_verSchemaPrevious;

	public SPSite Site
	{
		get
		{
			if (m_site == null)
			{
				m_site = base.UpgradableObject as SPSite;
				if (m_site != null)
				{
					Invalidate();
				}
			}
			return m_site;
		}
	}

	public SPContentDatabase ContentDatabase
	{
		get
		{
			if (m_contentDatabase == null)
			{
				m_contentDatabase = Site.ContentDatabase;
			}
			return m_contentDatabase;
		}
	}

	public int TargetCompatibilityLevel
	{
		get
		{
			if (!base.Session.V2VSiteUpgrade)
			{
				return Site.CompatibilityLevel;
			}
			return 15;
		}
	}

	public Version TargetSchemaVersion
	{
		get
		{
			if (Site != null && !base.Session.V2VSiteUpgrade && Site.CompatibilityLevel < 15)
			{
				return PreviousTargetSchemaVersion;
			}
			if (m_verSchema == null)
			{
				m_verSchema = (SPUtility.GetAttribute(GetType(), typeof(TargetSchemaVersionAttribute), bRequired: true) as TargetSchemaVersionAttribute).TargetSchemaVersion;
			}
			return m_verSchema;
		}
	}

	internal Version PreviousTargetSchemaVersion
	{
		get
		{
			if (m_verSchemaPrevious == null)
			{
				m_verSchemaPrevious = SPUtility.GetLatestTargetSchemaVersionBeforeMajorVersion(GetType(), 15);
			}
			return m_verSchemaPrevious;
		}
	}

	public Version SchemaVersion
	{
		get
		{
			return GetVersion(base.Id, null);
		}
		set
		{
			SetVersion(base.Id, value);
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			if (Site.ContentDatabase.NeedsUpgradeOutOfCompatibilityRange)
			{
				return false;
			}
			return base.CanUpgrade;
		}
	}

	public override bool ContinueOnFailure => true;

	internal SPUpgradeSiteSession SiteSession => base.Session as SPUpgradeSiteSession;

	public virtual int ApplicableRootWebTemplate => 0;

	public override bool IsApplicable
	{
		get
		{
			if (ApplicableRootWebTemplate == 0)
			{
				return true;
			}
			return IsRootWebTemplate(ApplicableRootWebTemplate);
		}
	}

	public virtual string ContentDatabaseConnectionString
	{
		get
		{
			SPManager instance = SPManager.Instance;
			string text = instance.UpgradeContext["SPContentDatabase3ConnectionString"];
			if (text == null)
			{
				text = Site.ContentDatabase.DatabaseConnectionString;
			}
			return text;
		}
	}

	protected bool IsRootWebTemplate(int templateId)
	{
		SqlSession sqlSession = Site.ContentDatabase.SqlSession;
		string cmdText = "\r\n                SELECT\r\n                    Webs.WebTemplate\r\n                FROM\r\n                    Sites\r\n                INNER JOIN\r\n                    Webs\r\n                ON\r\n                    Sites.Id = Webs.SiteId\r\n                WHERE\r\n                    Sites.Id = @SiteId AND\r\n                    Webs.ParentWebId IS NULL\r\n                ";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = Site.ID;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
			{
				int @int = sqlDataReader.GetInt32(0);
				return templateId == @int;
			}
		}
		return false;
	}

	internal void Invalidate()
	{
		m_verSchema = null;
		m_verSchemaPrevious = null;
	}

	protected internal Version GetVersion(Guid id, Version defaultVersion)
	{
		Version value = defaultVersion;
		if (Site.UpgradeVersionsCache.Count == 0)
		{
			GetAllVersions();
		}
		if (Site.UpgradeVersionsCache.TryGetValue(id, out value))
		{
			if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304156u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {1} for site [{0}] from cache with version Id {2}.", new object[3] { Site, value, id }));
			}
			return value;
		}
		SqlSession sqlSession = Site.ContentDatabase.SqlSession;
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSiteVersion");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = Site.ID;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
		sqlParameter2.Value = Guid.Empty;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
		sqlParameter3.Value = id;
		SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
		sqlParameter4.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		if (sqlParameter4.Value != null && sqlParameter4.Value != DBNull.Value)
		{
			value = new Version((string)sqlParameter4.Value);
		}
		else
		{
			base.Log.DebugTag(2454475u, string.Format(CultureInfo.InvariantCulture, "Missing Version, Id = {0}.", new object[1] { id }));
			if (defaultVersion != null)
			{
				base.Log.DebugTag(2454476u, string.Format(CultureInfo.InvariantCulture, "Defaulting to Version = {0}, Id = {1}.", new object[2] { defaultVersion, id }));
				try
				{
					SetVersion(id, defaultVersion);
				}
				catch (Exception ex)
				{
					base.Log.InfoTag(2454477u, string.Format(CultureInfo.InvariantCulture, "Could not set version to {0} for version ID = {1}: {2}.", new object[3] { defaultVersion, id, ex }));
				}
			}
		}
		if (base.Log.ShouldLog(LogLevel.Debug))
		{
			base.Log.DebugTag(21304157u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {1} for site [{2}] with version Id [{0}] from database.", new object[3] { id, value, Site }));
		}
		Site.UpgradeVersionsCache[id] = value;
		return value;
	}

	protected internal void GetAllVersions()
	{
		SqlSession sqlSession = Site.ContentDatabase.SqlSession;
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetAllSiteVersionsForWeb");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = Site.ID;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
		sqlParameter2.Value = Guid.Empty;
		Version version = null;
		try
		{
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
				{
					Guid guid = sqlDataReader.GetGuid(0);
					version = new Version(sqlDataReader.GetString(1));
					Site.UpgradeVersionsCache[guid] = version;
				}
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454478u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Could not get all versions for site {0} [{1}]: {2}.", new object[3] { Site, Site.ID, ex }));
		}
	}

	protected internal void SetVersion(Guid id, Version version)
	{
		if (null == version)
		{
			throw new ArgumentNullException();
		}
		Version version2 = GetVersion(id, null);
		if (version == version2)
		{
			if (base.Log.ShouldLog(LogLevel.Info))
			{
				base.Log.InfoTag(2454479u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} == {2} on Site Collection [{0}], ID {3} with version Id {4} -- skipping.", Site, version, version2, Site.ID, id));
			}
			return;
		}
		if (version != null && version < version2)
		{
			if (base.Log.ShouldLog(LogLevel.Warning))
			{
				base.Log.WarningTag(2454480u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} < {2} on Site Collection [{0}], ID {3} with version id {4} -- skipping.", Site, version, version2, Site.ID, id));
			}
			return;
		}
		if (base.Log.ShouldLog(LogLevel.Debug))
		{
			base.Log.DebugTag(21304158u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} from {2} on Site Collection [{0}], ID {3} with version Id {4}.", Site, version, version2, Site.ID, id));
		}
		SqlSession sqlSession = Site.ContentDatabase.SqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSiteVersion"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = Site.ID;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = Guid.Empty;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = id;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
			sqlParameter4.Value = version.ToString();
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		if (Site != null)
		{
			Site.UpgradeVersionsCache[id] = version;
		}
	}
}
