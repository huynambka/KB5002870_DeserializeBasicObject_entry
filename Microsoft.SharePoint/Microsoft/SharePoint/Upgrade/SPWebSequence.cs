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
	// Token: 0x0200335C RID: 13148
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPWebSequence : SPActionSequence, ISchemaVersioned
	{
		// Token: 0x17009F55 RID: 40789
		// (get) Token: 0x0601ED4A RID: 126282 RVA: 0x00A9D2C6 File Offset: 0x00A9B4C6
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = base.UpgradableObject as SPWeb;
					if (this.m_web != null)
					{
						this.Invalidate();
					}
				}
				return this.m_web;
			}
		}

		// Token: 0x17009F56 RID: 40790
		// (get) Token: 0x0601ED4B RID: 126283 RVA: 0x00A9D2F5 File Offset: 0x00A9B4F5
		public SPSite Site
		{
			get
			{
				if (this.Web == null)
				{
					return null;
				}
				return this.Web.Site;
			}
		}

		// Token: 0x17009F57 RID: 40791
		// (get) Token: 0x0601ED4C RID: 126284 RVA: 0x00A9D30C File Offset: 0x00A9B50C
		public virtual Version SwitchoverVersionFromSiteSequence15
		{
			get
			{
				return new Version(0, 0, 0, 0);
			}
		}

		// Token: 0x17009F58 RID: 40792
		// (get) Token: 0x0601ED4D RID: 126285 RVA: 0x00A9D317 File Offset: 0x00A9B517
		public virtual Version SwitchoverVersionFromSiteSequence14
		{
			get
			{
				return new Version(0, 0, 0, 0);
			}
		}

		// Token: 0x17009F59 RID: 40793
		// (get) Token: 0x0601ED4E RID: 126286 RVA: 0x00A9D322 File Offset: 0x00A9B522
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

		// Token: 0x17009F5A RID: 40794
		// (get) Token: 0x0601ED4F RID: 126287 RVA: 0x00A9D349 File Offset: 0x00A9B549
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

		// Token: 0x17009F5B RID: 40795
		// (get) Token: 0x0601ED50 RID: 126288 RVA: 0x00A9D368 File Offset: 0x00A9B568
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

		// Token: 0x17009F5C RID: 40796
		// (get) Token: 0x0601ED51 RID: 126289 RVA: 0x00A9D3DA File Offset: 0x00A9B5DA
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

		// Token: 0x17009F5D RID: 40797
		// (get) Token: 0x0601ED52 RID: 126290 RVA: 0x00A9D403 File Offset: 0x00A9B603
		// (set) Token: 0x0601ED53 RID: 126291 RVA: 0x00A9D412 File Offset: 0x00A9B612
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

		// Token: 0x17009F5E RID: 40798
		// (get) Token: 0x0601ED54 RID: 126292 RVA: 0x00A9D421 File Offset: 0x00A9B621
		public override bool CanUpgrade
		{
			get
			{
				return !this.Site.ContentDatabase.NeedsUpgradeOutOfCompatibilityRange && base.CanUpgrade;
			}
		}

		// Token: 0x17009F5F RID: 40799
		// (get) Token: 0x0601ED55 RID: 126293 RVA: 0x00A9D43D File Offset: 0x00A9B63D
		public override bool ContinueOnFailure
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009F60 RID: 40800
		// (get) Token: 0x0601ED56 RID: 126294 RVA: 0x00A9D440 File Offset: 0x00A9B640
		internal SPUpgradeSiteSession SiteSession
		{
			get
			{
				return base.Session as SPUpgradeSiteSession;
			}
		}

		// Token: 0x17009F61 RID: 40801
		// (get) Token: 0x0601ED57 RID: 126295 RVA: 0x00A9D44D File Offset: 0x00A9B64D
		public virtual int ApplicableWebTemplate
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17009F62 RID: 40802
		// (get) Token: 0x0601ED58 RID: 126296 RVA: 0x00A9D450 File Offset: 0x00A9B650
		public virtual bool RootWebOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009F63 RID: 40803
		// (get) Token: 0x0601ED59 RID: 126297 RVA: 0x00A9D454 File Offset: 0x00A9B654
		public override bool IsApplicable
		{
			get
			{
				if (this.RootWebOnly)
				{
					return this.Web.IsRootWeb && (this.ApplicableWebTemplate == 0 || this.ApplicableWebTemplate == this.Web.WebTemplateId);
				}
				return this.ApplicableWebTemplate == 0 || this.ApplicableWebTemplate == this.Web.WebTemplateId;
			}
		}

		// Token: 0x17009F64 RID: 40804
		// (get) Token: 0x0601ED5A RID: 126298 RVA: 0x00A9D4B4 File Offset: 0x00A9B6B4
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

		// Token: 0x0601ED5B RID: 126299 RVA: 0x00A9D4ED File Offset: 0x00A9B6ED
		internal void Invalidate()
		{
			this.m_verSchema = null;
			this.m_verSchemaPrevious = null;
		}

		// Token: 0x0601ED5C RID: 126300 RVA: 0x00A9D500 File Offset: 0x00A9B700
		protected internal Version GetVersion(Guid id, Version defaultVersion)
		{
			Version version = defaultVersion;
			SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSiteVersion");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = this.Site.ID;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = this.Web.ID;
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
				base.Log.DebugTag(2459669U, string.Format(CultureInfo.InvariantCulture, "Missing Version, Id = {0}.", new object[] { id }));
				if (defaultVersion != null)
				{
					base.Log.DebugTag(2459670U, string.Format(CultureInfo.InvariantCulture, "Defaulting to Version = {0}, Id = {1}.", new object[] { defaultVersion, id }));
					try
					{
						this.SetVersion(id, defaultVersion);
					}
					catch (Exception ex)
					{
						base.Log.InfoTag(2459671U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Could not set version to {0} for version ID = {1}: {2}.", new object[] { defaultVersion, id, ex }));
					}
				}
			}
			if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304159U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {2} for [{0}], ID {1} with version Id {3}", new object[]
				{
					this.Site,
					this.Site.ID,
					version,
					id
				}));
			}
			return version;
		}

		// Token: 0x0601ED5D RID: 126301 RVA: 0x00A9D734 File Offset: 0x00A9B934
		protected internal void SetVersion(Guid id, Version version)
		{
			if (null == version)
			{
				throw new ArgumentNullException("version");
			}
			Version version2 = this.GetVersion(id, null);
			if (version == version2)
			{
				if (base.Log.ShouldLog(LogLevel.Info))
				{
					base.Log.InfoTag(2459672U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} == {2} on Web {0} -- skipping.", new object[] { this.Web, version, version2 }));
				}
				return;
			}
			if (version != null && version < version2)
			{
				if (base.Log.ShouldLog(LogLevel.Warning))
				{
					base.Log.WarningTag(2459673U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {1} < {2} on Web {0}, Status = {1} -- skipping.", new object[] { this.Web, version, version2 }));
				}
				return;
			}
			SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSiteVersion"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
				sqlParameter.Value = this.Site.ID;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
				sqlParameter2.Value = this.Web.ID;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
				sqlParameter3.Value = id;
				SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
				sqlParameter4.Value = version.ToString();
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x040195DB RID: 103899
		private SPWeb m_web;

		// Token: 0x040195DC RID: 103900
		private SPContentDatabase m_contentDatabase;

		// Token: 0x040195DD RID: 103901
		private Version m_verSchema;

		// Token: 0x040195DE RID: 103902
		private Version m_verSchemaPrevious;
	}
}
