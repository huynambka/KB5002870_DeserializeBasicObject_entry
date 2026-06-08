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
public abstract class SPWebSequence : SPActionSequence, ISchemaVersioned
{
	private SPWeb m_web;

	private SPContentDatabase m_contentDatabase;

	private Version m_verSchema;

	private Version m_verSchemaPrevious;

	public SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = base.UpgradableObject as SPWeb;
				if (m_web != null)
				{
					Invalidate();
				}
			}
			return m_web;
		}
	}

	public SPSite Site
	{
		get
		{
			if (Web == null)
			{
				return null;
			}
			return Web.Site;
		}
	}

	public virtual Version SwitchoverVersionFromSiteSequence15 => new Version(0, 0, 0, 0);

	public virtual Version SwitchoverVersionFromSiteSequence14 => new Version(0, 0, 0, 0);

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

	public virtual int ApplicableWebTemplate => 0;

	public virtual bool RootWebOnly => false;

	public override bool IsApplicable
	{
		get
		{
			if (RootWebOnly)
			{
				if (Web.IsRootWeb)
				{
					if (ApplicableWebTemplate != 0)
					{
						return ApplicableWebTemplate == Web.WebTemplateId;
					}
					return true;
				}
				return false;
			}
			if (ApplicableWebTemplate != 0)
			{
				return ApplicableWebTemplate == Web.WebTemplateId;
			}
			return true;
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

	internal void Invalidate()
	{
		m_verSchema = null;
		m_verSchemaPrevious = null;
	}

	protected internal Version GetVersion(Guid id, Version defaultVersion)
	{
		Version version = defaultVersion;
		SqlSession sqlSession = Site.ContentDatabase.SqlSession;
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSiteVersion");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = Site.ID;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
		sqlParameter2.Value = Web.ID;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
		sqlParameter3.Value = id;
		SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
		sqlParameter4.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		if (sqlParameter4.Value != null && sqlParameter4.Value != DBNull.Value)
		{
			version = new Version((string)sqlParameter4.Value);
		}
		else
		{
			base.Log.DebugTag(2459669u, string.Format(CultureInfo.InvariantCulture, "Missing Version, Id = {0}.", new object[1] { id }));
			if (defaultVersion != null)
			{
				base.Log.DebugTag(2459670u, string.Format(CultureInfo.InvariantCulture, "Defaulting to Version = {0}, Id = {1}.", new object[2] { defaultVersion, id }));
				try
				{
					SetVersion(id, defaultVersion);
				}
				catch (Exception ex)
				{
					base.Log.InfoTag(2459671u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Could not set version to {0} for version ID = {1}: {2}.", new object[3] { defaultVersion, id, ex }));
				}
			}
		}
		if (base.Log.ShouldLog(LogLevel.Debug))
		{
			base.Log.DebugTag(21304159u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {2} for [{0}], ID {1} with version Id {3}", Site, Site.ID, version, id));
		}
		return version;
	}

	protected internal void SetVersion(Guid id, Version version)
	{
		if (null == version)
		{
			throw new ArgumentNullException("version");
		}
		Version version2 = GetVersion(id, null);
		if (version == version2)
		{
			if (base.Log.ShouldLog(LogLevel.Info))
			{
				base.Log.InfoTag(2459672u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} == {2} on Web {0} -- skipping.", new object[3] { Web, version, version2 }));
			}
			return;
		}
		if (version != null && version < version2)
		{
			if (base.Log.ShouldLog(LogLevel.Warning))
			{
				base.Log.WarningTag(2459673u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} < {2} on Web {0}, Status = {1} -- skipping.", new object[3] { Web, version, version2 }));
			}
			return;
		}
		SqlSession sqlSession = Site.ContentDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSiteVersion");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = Site.ID;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
		sqlParameter2.Value = Web.ID;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
		sqlParameter3.Value = id;
		SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
		sqlParameter4.Value = version.ToString();
		sqlSession.ExecuteNonQuery(sqlCommand);
	}
}
