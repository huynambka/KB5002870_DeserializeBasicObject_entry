using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200334F RID: 13135
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPSiteSequence : SPActionSequence, ISchemaVersioned
	{
		// Token: 0x17009F2F RID: 40751
		// (get) Token: 0x0601ED01 RID: 126209 RVA: 0x00A9BC87 File Offset: 0x00A99E87
		public SPSite Site
		{
			get
			{
				if (this.m_site == null)
				{
					this.m_site = base.UpgradableObject as SPSite;
					if (this.m_site != null)
					{
						this.Invalidate();
					}
				}
				return this.m_site;
			}
		}

		// Token: 0x17009F30 RID: 40752
		// (get) Token: 0x0601ED02 RID: 126210 RVA: 0x00A9BCB6 File Offset: 0x00A99EB6
		public SPContentDatabase ContentDatabase
		{
			get
			{
				if (this.m_contentDatabase == null)
				{
					this.m_contentDatabase = this.Site.ContentDatabase;
				}
				return this.m_contentDatabase;
			}
		}

		// Token: 0x0601ED03 RID: 126211 RVA: 0x00A9BCE0 File Offset: 0x00A99EE0
		protected bool IsRootWebTemplate(int templateId)
		{
			SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
			string text = "\r\n                SELECT\r\n                    Webs.WebTemplate\r\n                FROM\r\n                    Sites\r\n                INNER JOIN\r\n                    Webs\r\n                ON\r\n                    Sites.Id = Webs.SiteId\r\n                WHERE\r\n                    Sites.Id = @SiteId AND\r\n                    Webs.ParentWebId IS NULL\r\n                ";
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
				sqlParameter.Value = this.Site.ID;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
					{
						int @int = sqlDataReader.GetInt32(0);
						return templateId == @int;
					}
				}
			}
			return false;
		}

		// Token: 0x17009F31 RID: 40753
		// (get) Token: 0x0601ED04 RID: 126212 RVA: 0x00A9BDA0 File Offset: 0x00A99FA0
		public int TargetCompatibilityLevel
		{
			get
			{
				if (!base.Session.V2VSiteUpgrade)
				{
					return this.Site.CompatibilityLevel;
				}
				return 15;
			}
		}

		// Token: 0x17009F32 RID: 40754
		// (get) Token: 0x0601ED05 RID: 126213 RVA: 0x00A9BDC0 File Offset: 0x00A99FC0
		public Version TargetSchemaVersion
		{
			get
			{
				if (this.Site != null && !base.Session.V2VSiteUpgrade && this.Site.CompatibilityLevel < 15)
				{
					return this.PreviousTargetSchemaVersion;
				}
				if (this.m_verSchema == null)
				{
					this.m_verSchema = (SPUtility.GetAttribute(base.GetType(), typeof(TargetSchemaVersionAttribute), true) as TargetSchemaVersionAttribute).TargetSchemaVersion;
				}
				return this.m_verSchema;
			}
		}

		// Token: 0x17009F33 RID: 40755
		// (get) Token: 0x0601ED06 RID: 126214 RVA: 0x00A9BE32 File Offset: 0x00A9A032
		internal Version PreviousTargetSchemaVersion
		{
			get
			{
				if (this.m_verSchemaPrevious == null)
				{
					this.m_verSchemaPrevious = SPUtility.GetLatestTargetSchemaVersionBeforeMajorVersion(base.GetType(), 15);
				}
				return this.m_verSchemaPrevious;
			}
		}

		// Token: 0x17009F34 RID: 40756
		// (get) Token: 0x0601ED07 RID: 126215 RVA: 0x00A9BE5B File Offset: 0x00A9A05B
		// (set) Token: 0x0601ED08 RID: 126216 RVA: 0x00A9BE6A File Offset: 0x00A9A06A
		public Version SchemaVersion
		{
			get
			{
				return this.GetVersion(base.Id, null);
			}
			set
			{
				this.SetVersion(base.Id, value);
			}
		}

		// Token: 0x17009F35 RID: 40757
		// (get) Token: 0x0601ED09 RID: 126217 RVA: 0x00A9BE79 File Offset: 0x00A9A079
		public override bool CanUpgrade
		{
			get
			{
				return !this.Site.ContentDatabase.NeedsUpgradeOutOfCompatibilityRange && base.CanUpgrade;
			}
		}

		// Token: 0x17009F36 RID: 40758
		// (get) Token: 0x0601ED0A RID: 126218 RVA: 0x00A9BE95 File Offset: 0x00A9A095
		public override bool ContinueOnFailure
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009F37 RID: 40759
		// (get) Token: 0x0601ED0B RID: 126219 RVA: 0x00A9BE98 File Offset: 0x00A9A098
		internal SPUpgradeSiteSession SiteSession
		{
			get
			{
				return base.Session as SPUpgradeSiteSession;
			}
		}

		// Token: 0x17009F38 RID: 40760
		// (get) Token: 0x0601ED0C RID: 126220 RVA: 0x00A9BEA5 File Offset: 0x00A9A0A5
		public virtual int ApplicableRootWebTemplate
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17009F39 RID: 40761
		// (get) Token: 0x0601ED0D RID: 126221 RVA: 0x00A9BEA8 File Offset: 0x00A9A0A8
		public override bool IsApplicable
		{
			get
			{
				return this.ApplicableRootWebTemplate == 0 || this.IsRootWebTemplate(this.ApplicableRootWebTemplate);
			}
		}

		// Token: 0x17009F3A RID: 40762
		// (get) Token: 0x0601ED0E RID: 126222 RVA: 0x00A9BEC0 File Offset: 0x00A9A0C0
		public virtual string ContentDatabaseConnectionString
		{
			get
			{
				SPManager instance = SPManager.Instance;
				string text = instance.UpgradeContext["SPContentDatabase3ConnectionString"];
				if (text == null)
				{
					text = this.Site.ContentDatabase.DatabaseConnectionString;
				}
				return text;
			}
		}

		// Token: 0x0601ED0F RID: 126223 RVA: 0x00A9BEF9 File Offset: 0x00A9A0F9
		internal void Invalidate()
		{
			this.m_verSchema = null;
			this.m_verSchemaPrevious = null;
		}

		// Token: 0x0601ED10 RID: 126224 RVA: 0x00A9BF0C File Offset: 0x00A9A10C
		protected internal Version GetVersion(Guid id, Version defaultVersion)
		{
			Version version = defaultVersion;
			if (this.Site.UpgradeVersionsCache.Count == 0)
			{
				this.GetAllVersions();
			}
			if (this.Site.UpgradeVersionsCache.TryGetValue(id, out version))
			{
				if (base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(21304156U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {1} for site [{0}] from cache with version Id {2}.", new object[] { this.Site, version, id }));
				}
				return version;
			}
			SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSiteVersion");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = this.Site.ID;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = Guid.Empty;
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
				base.Log.DebugTag(2454475U, string.Format(CultureInfo.InvariantCulture, "Missing Version, Id = {0}.", new object[] { id }));
				if (defaultVersion != null)
				{
					base.Log.DebugTag(2454476U, string.Format(CultureInfo.InvariantCulture, "Defaulting to Version = {0}, Id = {1}.", new object[] { defaultVersion, id }));
					try
					{
						this.SetVersion(id, defaultVersion);
					}
					catch (Exception ex)
					{
						base.Log.InfoTag(2454477U, string.Format(CultureInfo.InvariantCulture, "Could not set version to {0} for version ID = {1}: {2}.", new object[] { defaultVersion, id, ex }));
					}
				}
			}
			if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304157U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {1} for site [{2}] with version Id [{0}] from database.", new object[] { id, version, this.Site }));
			}
			this.Site.UpgradeVersionsCache[id] = version;
			return version;
		}

		// Token: 0x0601ED11 RID: 126225 RVA: 0x00A9C1B8 File Offset: 0x00A9A3B8
		protected internal void GetAllVersions()
		{
			SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetAllSiteVersionsForWeb");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = this.Site.ID;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = Guid.Empty;
			try
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
						{
							Guid guid = sqlDataReader.GetGuid(0);
							Version version = new Version(sqlDataReader.GetString(1));
							this.Site.UpgradeVersionsCache[guid] = version;
						}
					}
				}
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(2454478U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Could not get all versions for site {0} [{1}]: {2}.", new object[]
				{
					this.Site,
					this.Site.ID,
					ex
				}));
			}
		}

		// Token: 0x0601ED12 RID: 126226 RVA: 0x00A9C30C File Offset: 0x00A9A50C
		protected internal void SetVersion(Guid id, Version version)
		{
			if (null == version)
			{
				throw new ArgumentNullException();
			}
			Version version2 = this.GetVersion(id, null);
			if (version == version2)
			{
				if (base.Log.ShouldLog(LogLevel.Info))
				{
					base.Log.InfoTag(2454479U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} == {2} on Site Collection [{0}], ID {3} with version Id {4} -- skipping.", new object[]
					{
						this.Site,
						version,
						version2,
						this.Site.ID,
						id
					}));
				}
				return;
			}
			if (version != null && version < version2)
			{
				if (base.Log.ShouldLog(LogLevel.Warning))
				{
					base.Log.WarningTag(2454480U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} < {2} on Site Collection [{0}], ID {3} with version id {4} -- skipping.", new object[]
					{
						this.Site,
						version,
						version2,
						this.Site.ID,
						id
					}));
				}
				return;
			}
			if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304158U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} from {2} on Site Collection [{0}], ID {3} with version Id {4}.", new object[]
				{
					this.Site,
					version,
					version2,
					this.Site.ID,
					id
				}));
			}
			SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSiteVersion"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
				sqlParameter.Value = this.Site.ID;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
				sqlParameter2.Value = Guid.Empty;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
				sqlParameter3.Value = id;
				SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
				sqlParameter4.Value = version.ToString();
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
			if (this.Site != null)
			{
				this.Site.UpgradeVersionsCache[id] = version;
			}
		}

		// Token: 0x040195C3 RID: 103875
		private SPSite m_site;

		// Token: 0x040195C4 RID: 103876
		private SPContentDatabase m_contentDatabase;

		// Token: 0x040195C5 RID: 103877
		private Version m_verSchema;

		// Token: 0x040195C6 RID: 103878
		private Version m_verSchemaPrevious;
	}
}
