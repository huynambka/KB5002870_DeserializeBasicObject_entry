using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200306E RID: 12398
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPContentDatabaseIntegrity
	{
		// Token: 0x17009A5A RID: 39514
		// (get) Token: 0x0601DFC4 RID: 122820 RVA: 0x00A59C4D File Offset: 0x00A57E4D
		private string UserName
		{
			get
			{
				return this.m_userName;
			}
		}

		// Token: 0x17009A5B RID: 39515
		// (get) Token: 0x0601DFC5 RID: 122821 RVA: 0x00A59C55 File Offset: 0x00A57E55
		private string Password
		{
			get
			{
				return this.m_password;
			}
		}

		// Token: 0x17009A5C RID: 39516
		// (get) Token: 0x0601DFC6 RID: 122822 RVA: 0x00A59C5D File Offset: 0x00A57E5D
		private SqlSession SqlSession
		{
			get
			{
				return this.m_session;
			}
		}

		// Token: 0x17009A5D RID: 39517
		// (get) Token: 0x0601DFC7 RID: 122823 RVA: 0x00A59C65 File Offset: 0x00A57E65
		private Version SchemaVersion
		{
			get
			{
				return this.m_schemaVersion;
			}
		}

		// Token: 0x17009A5E RID: 39518
		// (get) Token: 0x0601DFC8 RID: 122824 RVA: 0x00A59C6D File Offset: 0x00A57E6D
		private Version StoredProcedureSchemaVersion
		{
			get
			{
				return this.m_storedProcSchemaVersion;
			}
		}

		// Token: 0x17009A5F RID: 39519
		// (get) Token: 0x0601DFC9 RID: 122825 RVA: 0x00A59C75 File Offset: 0x00A57E75
		private string DatabaseName
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17009A60 RID: 39520
		// (get) Token: 0x0601DFCA RID: 122826 RVA: 0x00A59C7D File Offset: 0x00A57E7D
		private Guid DatabaseId
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17009A61 RID: 39521
		// (get) Token: 0x0601DFCB RID: 122827 RVA: 0x00A59C85 File Offset: 0x00A57E85
		private SPWebApplication WebApplication
		{
			get
			{
				return this.m_webApplication;
			}
		}

		// Token: 0x17009A62 RID: 39522
		// (get) Token: 0x0601DFCC RID: 122828 RVA: 0x00A59C8D File Offset: 0x00A57E8D
		private SPLog Log
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x0601DFCD RID: 122829 RVA: 0x00A59C98 File Offset: 0x00A57E98
		private bool TryGetDatabase(out SPContentDatabase retDatabase)
		{
			if (this.m_database == null)
			{
				if (this.m_dbServiceInstance == null)
				{
					this.Log.DebugTag(4485186U, string.Format(CultureInfo.InvariantCulture, "The database {0} cannot be accessed because the service instance is not known.", new object[] { this.DatabaseName }));
					retDatabase = null;
					return false;
				}
				int num = 2147483646;
				int maxValue = int.MaxValue;
				SPContentDatabase spcontentDatabase = new SPContentDatabase(this.m_dbServiceInstance, this.DatabaseName, this.UserName, this.Password, num, maxValue, SPObjectStatus.Offline);
				spcontentDatabase.PromoteProperties();
				this.m_database = spcontentDatabase;
			}
			retDatabase = this.m_database;
			return true;
		}

		// Token: 0x17009A63 RID: 39523
		// (get) Token: 0x0601DFCE RID: 122830 RVA: 0x00A59D3A File Offset: 0x00A57F3A
		internal List<SPContentDatabaseTestResult> TestResults
		{
			get
			{
				return this.m_lstTestResult;
			}
		}

		// Token: 0x17009A64 RID: 39524
		// (get) Token: 0x0601DFCF RID: 122831 RVA: 0x00A59D44 File Offset: 0x00A57F44
		internal Dictionary<string, string> MapFileDictionary
		{
			get
			{
				if (this.m_mapFileDict == null)
				{
					this.m_mapFileDict = new Dictionary<string, string>();
					foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.FeatureDefinitions)
					{
						try
						{
							foreach (SPFeatureUpgradeAction spfeatureUpgradeAction in spfeatureDefinition.UpgradeActions)
							{
								SPMapFileUpgradeAction spmapFileUpgradeAction = spfeatureUpgradeAction as SPMapFileUpgradeAction;
								if (spmapFileUpgradeAction != null)
								{
									string text = SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)spfeatureDefinition.CompatibilityLevel).ToString(CultureInfo.InvariantCulture);
									string text2 = text + "\\Template\\" + spmapFileUpgradeAction.FromPath;
									string text3 = text + "\\Template\\" + spmapFileUpgradeAction.ToPath;
									if (!this.m_mapFileDict.ContainsKey(text2))
									{
										this.m_mapFileDict[text2] = text3;
									}
									if (text2.Contains("$Resources:") || text3.Contains("$Resources:"))
									{
										SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(spfeatureDefinition.CompatibilityLevel);
										foreach (object obj in globalInstalledLanguages)
										{
											SPLanguage splanguage = (SPLanguage)obj;
											text2 = SPUtility.GetLocalizedString(text2, "core", (uint)splanguage.LCID);
											text3 = SPUtility.GetLocalizedString(text3, "core", (uint)splanguage.LCID);
											if (!this.m_mapFileDict.ContainsKey(text2))
											{
												this.m_mapFileDict[text2] = text3;
											}
										}
									}
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(786898U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error evaluating upgrade actions for feature {0} while searching for MapFile actions. {1}", new object[]
							{
								spfeatureDefinition.FeatureId,
								ex.ToString()
							}));
						}
					}
				}
				return this.m_mapFileDict;
			}
		}

		// Token: 0x17009A65 RID: 39525
		// (get) Token: 0x0601DFD0 RID: 122832 RVA: 0x00A59FA4 File Offset: 0x00A581A4
		internal bool UpgradeBlockerError
		{
			get
			{
				foreach (SPContentDatabaseTestResult spcontentDatabaseTestResult in this.TestResults)
				{
					if (spcontentDatabaseTestResult.UpgradeBlocking)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0601DFD1 RID: 122833 RVA: 0x00A5A000 File Offset: 0x00A58200
		public SPContentDatabaseIntegrity(SPContentDatabase db)
			: this(db.WebApplication, db, true, SPManager.Instance.Log)
		{
		}

		// Token: 0x0601DFD2 RID: 122834 RVA: 0x00A5A01C File Offset: 0x00A5821C
		internal SPContentDatabaseIntegrity(SPWebApplication app, SPContentDatabase db, bool standalone, SPLog log)
		{
			this.excludeFiles = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
			{
				{ "Features\\calltracklist\\calltrack\\DispForm.aspx", 0 },
				{ "Features\\calltracklist\\calltrack\\EditForm.aspx", 0 },
				{ "Features\\calltracklist\\calltrack\\NewForm.aspx", 0 },
				{ "Features\\circulationlist\\circulation\\DispForm.aspx", 0 },
				{ "Features\\circulationlist\\circulation\\EditForm.aspx", 0 },
				{ "Features\\circulationlist\\circulation\\NewForm.aspx", 0 },
				{ "Features\\facilitylist\\facility\\DispForm.aspx", 0 },
				{ "Features\\facilitylist\\facility\\EditForm.aspx", 0 },
				{ "Features\\facilitylist\\facility\\NewForm.aspx", 0 },
				{ "Features\\fcgroupslist\\fcgroups\\DispForm.aspx", 0 },
				{ "Features\\fcgroupslist\\fcgroups\\EditForm.aspx", 0 },
				{ "Features\\fcgroupslist\\fcgroups\\NewForm.aspx", 0 },
				{ "Features\\holidayslist\\holidays\\DispForm.aspx", 0 },
				{ "Features\\holidayslist\\holidays\\EditForm.aspx", 0 },
				{ "Features\\holidayslist\\holidays\\NewForm.aspx", 0 },
				{ "Features\\schedulelist\\schedule\\DispForm.aspx", 0 },
				{ "Features\\schedulelist\\schedule\\EditForm.aspx", 0 },
				{ "Features\\schedulelist\\schedule\\NewForm.aspx", 0 },
				{ "Features\\timecardlist\\timecard\\MyTCard.aspx", 0 },
				{ "Features\\whatsnewlist\\whatsnew\\DispForm.aspx", 0 },
				{ "Features\\whereaboutslist\\whereabouts\\DispForm.aspx", 0 },
				{ "Features\\whereaboutslist\\whereabouts\\EditForm.aspx", 0 },
				{ "Features\\whereaboutslist\\whereabouts\\NewForm.aspx", 0 }
			};
			this.excludeFilesIfIn14Path = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
			{
				{ "global\\lists\\themes\\Azure.thmx", 0 },
				{ "global\\lists\\themes\\Berry.thmx", 0 },
				{ "global\\lists\\themes\\Bittersweet.thmx", 0 },
				{ "global\\lists\\themes\\Cay.thmx", 0 },
				{ "global\\lists\\themes\\Classic.thmx", 0 },
				{ "global\\lists\\themes\\Construct.thmx", 0 },
				{ "global\\lists\\themes\\Convention.thmx", 0 },
				{ "global\\lists\\themes\\Felt.thmx", 0 },
				{ "global\\lists\\themes\\Graham.thmx", 0 },
				{ "global\\lists\\themes\\Grapello.thmx", 0 },
				{ "global\\lists\\themes\\Laminate.thmx", 0 },
				{ "global\\lists\\themes\\Mission.thmx", 0 },
				{ "global\\lists\\themes\\Modernrose.thmx", 0 },
				{ "global\\lists\\themes\\Municipal.thmx", 0 },
				{ "global\\lists\\themes\\Pinnate.thmx", 0 },
				{ "global\\lists\\themes\\Ricasso.thmx", 0 },
				{ "global\\lists\\themes\\Summer.thmx", 0 },
				{ "global\\lists\\themes\\Vantage.thmx", 0 },
				{ "global\\lists\\themes\\Viewpoint.thmx", 0 },
				{ "global\\lists\\themes\\Yoshi.thmx", 0 }
			};
			base..ctor();
			if (app == null || db == null || (!standalone && log == null))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid arguments", new object[0]));
			}
			this.m_webApplication = app;
			this.m_session = db.SqlSession;
			this.m_name = db.Name;
			this.m_id = db.Id;
			this.m_standalone = standalone;
			this.m_log = log;
			this.m_lstTestResult = new List<SPContentDatabaseTestResult>();
			this.m_userName = db.Username;
			this.m_password = db.Password;
			this.m_dbServiceInstance = db.ServiceInstance;
			this.GetVersion();
		}

		// Token: 0x0601DFD3 RID: 122835 RVA: 0x00A5A2FC File Offset: 0x00A584FC
		internal SPContentDatabaseIntegrity(SPWebApplication app, SPDatabaseServiceInstance serviceInstance, string strDatabase, string strDatabaseUser, string strDatabasePassword, bool standalone, SPLog log)
			: this(app, serviceInstance, serviceInstance.NormalizedDataSource, strDatabase, strDatabaseUser, strDatabasePassword, standalone, log)
		{
		}

		// Token: 0x0601DFD4 RID: 122836 RVA: 0x00A5A320 File Offset: 0x00A58520
		internal SPContentDatabaseIntegrity(SPWebApplication app, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, bool standalone, SPLog log)
			: this(app, null, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, standalone, log)
		{
		}

		// Token: 0x0601DFD5 RID: 122837 RVA: 0x00A5A340 File Offset: 0x00A58540
		private SPContentDatabaseIntegrity(SPWebApplication app, SPDatabaseServiceInstance serviceInstance, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, bool standalone, SPLog log)
		{
			this.excludeFiles = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
			{
				{ "Features\\calltracklist\\calltrack\\DispForm.aspx", 0 },
				{ "Features\\calltracklist\\calltrack\\EditForm.aspx", 0 },
				{ "Features\\calltracklist\\calltrack\\NewForm.aspx", 0 },
				{ "Features\\circulationlist\\circulation\\DispForm.aspx", 0 },
				{ "Features\\circulationlist\\circulation\\EditForm.aspx", 0 },
				{ "Features\\circulationlist\\circulation\\NewForm.aspx", 0 },
				{ "Features\\facilitylist\\facility\\DispForm.aspx", 0 },
				{ "Features\\facilitylist\\facility\\EditForm.aspx", 0 },
				{ "Features\\facilitylist\\facility\\NewForm.aspx", 0 },
				{ "Features\\fcgroupslist\\fcgroups\\DispForm.aspx", 0 },
				{ "Features\\fcgroupslist\\fcgroups\\EditForm.aspx", 0 },
				{ "Features\\fcgroupslist\\fcgroups\\NewForm.aspx", 0 },
				{ "Features\\holidayslist\\holidays\\DispForm.aspx", 0 },
				{ "Features\\holidayslist\\holidays\\EditForm.aspx", 0 },
				{ "Features\\holidayslist\\holidays\\NewForm.aspx", 0 },
				{ "Features\\schedulelist\\schedule\\DispForm.aspx", 0 },
				{ "Features\\schedulelist\\schedule\\EditForm.aspx", 0 },
				{ "Features\\schedulelist\\schedule\\NewForm.aspx", 0 },
				{ "Features\\timecardlist\\timecard\\MyTCard.aspx", 0 },
				{ "Features\\whatsnewlist\\whatsnew\\DispForm.aspx", 0 },
				{ "Features\\whereaboutslist\\whereabouts\\DispForm.aspx", 0 },
				{ "Features\\whereaboutslist\\whereabouts\\EditForm.aspx", 0 },
				{ "Features\\whereaboutslist\\whereabouts\\NewForm.aspx", 0 }
			};
			this.excludeFilesIfIn14Path = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
			{
				{ "global\\lists\\themes\\Azure.thmx", 0 },
				{ "global\\lists\\themes\\Berry.thmx", 0 },
				{ "global\\lists\\themes\\Bittersweet.thmx", 0 },
				{ "global\\lists\\themes\\Cay.thmx", 0 },
				{ "global\\lists\\themes\\Classic.thmx", 0 },
				{ "global\\lists\\themes\\Construct.thmx", 0 },
				{ "global\\lists\\themes\\Convention.thmx", 0 },
				{ "global\\lists\\themes\\Felt.thmx", 0 },
				{ "global\\lists\\themes\\Graham.thmx", 0 },
				{ "global\\lists\\themes\\Grapello.thmx", 0 },
				{ "global\\lists\\themes\\Laminate.thmx", 0 },
				{ "global\\lists\\themes\\Mission.thmx", 0 },
				{ "global\\lists\\themes\\Modernrose.thmx", 0 },
				{ "global\\lists\\themes\\Municipal.thmx", 0 },
				{ "global\\lists\\themes\\Pinnate.thmx", 0 },
				{ "global\\lists\\themes\\Ricasso.thmx", 0 },
				{ "global\\lists\\themes\\Summer.thmx", 0 },
				{ "global\\lists\\themes\\Vantage.thmx", 0 },
				{ "global\\lists\\themes\\Viewpoint.thmx", 0 },
				{ "global\\lists\\themes\\Yoshi.thmx", 0 }
			};
			base..ctor();
			if (app == null || strDatabaseServer == null || strDatabase == null || (!standalone && log == null))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid arguments", new object[0]));
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = strDatabaseServer;
			sqlConnectionStringBuilder.InitialCatalog = strDatabase;
			if (strDatabaseUser != null && strDatabaseUser.Length > 0)
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = strDatabaseUser;
				sqlConnectionStringBuilder.Password = strDatabasePassword;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			this.m_webApplication = app;
			this.m_session = SqlSession.GetSession(sqlConnectionStringBuilder.ToString());
			this.m_name = strDatabase;
			this.m_id = Guid.Empty;
			this.m_standalone = standalone;
			this.m_log = log;
			this.m_lstTestResult = new List<SPContentDatabaseTestResult>();
			this.m_userName = strDatabaseUser;
			this.m_password = strDatabasePassword;
			this.m_dbServiceInstance = serviceInstance;
			this.GetVersion();
		}

		// Token: 0x0601DFD6 RID: 122838 RVA: 0x00A5A654 File Offset: 0x00A58854
		private void GetVersion()
		{
			this.m_schemaVersion = SPDatabaseSequence.GetVersion(null, typeof(SPContentDatabaseSequence).GUID, SPConstant.MinSupportedSchemaVersion, this.SqlSession, null);
			this.m_storedProcSchemaVersion = SPDatabaseSequence.GetVersion(null, typeof(SPContentDatabaseSprocsSequence).GUID, SPConstant.MinSupportedSchemaVersion, this.SqlSession, null);
		}

		// Token: 0x0601DFD7 RID: 122839 RVA: 0x00A5A6B0 File Offset: 0x00A588B0
		private int GetRowCount(string strTable)
		{
			int num = -1;
			string text = "SELECT @RowCount=COUNT(1) FROM [dbo].[{0}] WITH (NOLOCK)";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Format(CultureInfo.InvariantCulture, text, new object[] { strTable })))
			{
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RowCount", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
				if (sqlParameter.Value != null && sqlParameter.Value != DBNull.Value)
				{
					num = (int)sqlParameter.Value;
				}
			}
			return num;
		}

		// Token: 0x0601DFD8 RID: 122840 RVA: 0x00A5A74C File Offset: 0x00A5894C
		internal void GetStatistics()
		{
			List<string> list = new List<string>();
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("sp_tables"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_type", SqlDbType.NVarChar, 128);
				sqlParameter.Value = "'TABLE'";
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@table_owner", SqlDbType.NVarChar, 384);
				sqlParameter2.Value = "dbo";
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(2))
						{
							string @string = sqlDataReader.GetString(2);
							list.Add(@string);
						}
					}
				}
			}
			foreach (string text in list)
			{
				int rowCount = this.GetRowCount(text);
				if (rowCount >= 0)
				{
					if (this.Log != null)
					{
						this.Log.WarningTag(2454088U, SPResource.GetString("DatabaseTableRowCount", new object[] { text, rowCount }));
					}
					this.TestResults.Add(new SPContentDatabaseTestResult("DatabaseStatistics", false, false, SPResource.GetString("DatabaseTableRowCount", new object[] { text, rowCount }), null));
				}
				else
				{
					if (this.Log != null)
					{
						this.Log.WarningTag(2454089U, SPResource.GetString("DatabaseTableRowCountError", new object[] { text }));
					}
					this.TestResults.Add(new SPContentDatabaseTestResult("DatabaseStatistics", true, false, SPResource.GetString("DatabaseTableRowCountError", new object[] { text }), null));
				}
			}
		}

		// Token: 0x0601DFD9 RID: 122841 RVA: 0x00A5A978 File Offset: 0x00A58B78
		public void Check(bool calledFromHealthRule)
		{
			this.Check(calledFromHealthRule, false);
		}

		// Token: 0x0601DFDA RID: 122842 RVA: 0x00A5A984 File Offset: 0x00A58B84
		public void Check(bool calledFromHealthRule, bool showLocation)
		{
			SPContentDatabaseIntegrityCheckOptions spcontentDatabaseIntegrityCheckOptions = SPContentDatabaseIntegrityCheckOptions.None;
			if (calledFromHealthRule)
			{
				spcontentDatabaseIntegrityCheckOptions |= SPContentDatabaseIntegrityCheckOptions.CalledFromHealthRule;
			}
			if (showLocation)
			{
				spcontentDatabaseIntegrityCheckOptions |= SPContentDatabaseIntegrityCheckOptions.ShowLocation;
			}
			this.Check(spcontentDatabaseIntegrityCheckOptions);
		}

		// Token: 0x0601DFDB RID: 122843 RVA: 0x00A5A9A8 File Offset: 0x00A58BA8
		public void Check(SPContentDatabaseIntegrityCheckOptions options)
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(2454090U, string.Format(CultureInfo.InvariantCulture, "Checking data integrity in content database {0}.", new object[] { this.DatabaseName }));
			}
			if (this.ValidateDatabase())
			{
				bool flag = SPContentDatabaseIntegrityCheckOptions.ShowLocation == (options & SPContentDatabaseIntegrityCheckOptions.ShowLocation);
				this.CheckMaxdopSetting();
				this.CheckMissingWebTemplates(flag);
				this.CheckMissingFeatures(flag);
				this.CheckSiteOrphans();
				this.CheckSetupFiles();
				if (SPContentDatabaseIntegrityCheckOptions.CalledFromBackend != (options & SPContentDatabaseIntegrityCheckOptions.CalledFromBackend))
				{
					this.CheckWebParts();
				}
				else
				{
					this.Log.InfoTag(39688404U, "Web Parts check is bypassed in content database integrity check");
				}
				this.CheckMasterPageVersions();
				this.CheckEventReceiverAssemblies();
				this.CheckAppOrphans();
				this.CheckDatabaseExtensions();
				if (SPUtility.Block14ModeSite())
				{
					this.Check14ModeSite();
				}
				if (SPContentDatabaseIntegrityCheckOptions.CalledFromHealthRule != (options & SPContentDatabaseIntegrityCheckOptions.CalledFromHealthRule))
				{
					this.AssertValidMaxRowOrdinalInAudTable();
					this.CheckAuthenticationCompatibility(options);
				}
			}
		}

		// Token: 0x0601DFDC RID: 122844 RVA: 0x00A5AA7C File Offset: 0x00A58C7C
		internal void CheckSiteOrphans()
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(4039172U, string.Format(CultureInfo.InvariantCulture, "Checking for site orphans in content database {0}.", new object[] { this.DatabaseName }));
			}
			if (this.ValidateDatabase())
			{
				SPWebService contentService = SPWebService.ContentService;
				SPSiteMapDatabase spsiteMapDatabase = null;
				if (contentService != null)
				{
					spsiteMapDatabase = contentService.SiteMapDatabase;
				}
				if (this.StoredProcedureSchemaVersion < new Version("16.0.50.0") || (spsiteMapDatabase != null && !spsiteMapDatabase.SupportsNewTVFsForSiteOrphanCheck))
				{
					this.CheckOrphanedSitesOLD();
					return;
				}
				this.CheckOrphanedSites();
			}
		}

		// Token: 0x0601DFDD RID: 122845 RVA: 0x00A5AB18 File Offset: 0x00A58D18
		internal void RepairSiteOrphans(bool force, bool noRetention = false)
		{
			SPContentDatabase spcontentDatabase = SPFarm.Local.GetObject(this.DatabaseId) as SPContentDatabase;
			this.m_bRepairMode = true;
			if (spcontentDatabase == null)
			{
				this.Log.DebugTag(4060195U, string.Format(CultureInfo.InvariantCulture, "Unable to acquire SPContentDatabase for {0}.", new object[] { this.DatabaseName }));
				return;
			}
			if (this.TestResults.Count == 0)
			{
				this.Log.DebugTag(4039173U, string.Format(CultureInfo.InvariantCulture, "No repair actions necessary for content database {0}. Force = {1}", new object[]
				{
					this.DatabaseName,
					force.ToString(CultureInfo.InvariantCulture)
				}));
				return;
			}
			if (this.Log != null)
			{
				this.Log.DebugTag(4039174U, string.Format(CultureInfo.InvariantCulture, "Attempting to repair orphan sites in content database {0}. Force = {1}", new object[]
				{
					this.DatabaseName,
					force.ToString(CultureInfo.InvariantCulture)
				}));
			}
			foreach (SPContentDatabaseTestResult spcontentDatabaseTestResult in this.TestResults)
			{
				SPContentDatabaseOrphanRemedyData remedyData = spcontentDatabaseTestResult.RemedyData;
				if (remedyData != null)
				{
					switch (remedyData.RemedyAction)
					{
					case SPContentDatabaseTestResultRemedy.AddToSiteMap:
						if (remedyData.OkToRemedy || force)
						{
							if (this.Log != null)
							{
								this.Log.DebugTag(4039175U, string.Format(CultureInfo.InvariantCulture, "Add missing site (Id = [{0}], Url = [{1}]), to the site map.", new object[]
								{
									remedyData.SiteId.ToString(),
									remedyData.Path
								}));
							}
							try
							{
								spcontentDatabase.RestoreSiteMap(spcontentDatabase.WebApplication, true, remedyData.SiteId);
								spcontentDatabaseTestResult.Fixed = true;
								break;
							}
							catch (Exception ex)
							{
								if (this.Log != null)
								{
									this.Log.ErrorTag(4039176U, string.Format(CultureInfo.InvariantCulture, "Exception while trying to restore site map entry. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[]
									{
										remedyData.SiteId.ToString(),
										remedyData.Path,
										ex.ToString()
									}));
								}
								break;
							}
						}
						if (this.Log != null)
						{
							this.Log.DebugTag(4039177U, string.Format(CultureInfo.InvariantCulture, "Skipping adding missing site (Id = [{0}], Url = [{1}]), to the site map.", new object[]
							{
								remedyData.SiteId.ToString(),
								remedyData.Path
							}));
						}
						break;
					case SPContentDatabaseTestResultRemedy.DeleteSite:
						if (remedyData.OkToRemedy || force)
						{
							if (!remedyData.ConfirmOrphanDeleteStatus(spcontentDatabase.Id, this.Log))
							{
								this.Log.DebugTag(6066387U, string.Format(CultureInfo.InvariantCulture, "Orphan delete aborted for site (Id = [{0}], Url = [{1}]).", new object[]
								{
									remedyData.SiteId.ToString(),
									remedyData.Path
								}));
								break;
							}
							if (this.Log != null)
							{
								this.Log.DebugTag(4039178U, string.Format(CultureInfo.InvariantCulture, "Soft deleting orphan site (Id = [{0}], Url = [{1}]).", new object[]
								{
									remedyData.SiteId.ToString(),
									remedyData.Path
								}));
							}
							try
							{
								int num = (noRetention ? 0 : 14);
								SPDeletedSite.AddToSiteDeletionQueue(spcontentDatabase, remedyData.SiteId, num, true, true);
								spcontentDatabaseTestResult.Fixed = true;
								break;
							}
							catch (Exception ex2)
							{
								if (this.Log != null)
								{
									this.Log.ErrorTag(4039179U, string.Format(CultureInfo.InvariantCulture, "Exception while trying to soft delete site. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[]
									{
										remedyData.SiteId.ToString(),
										remedyData.Path,
										ex2.ToString()
									}));
								}
								break;
							}
						}
						if (this.Log != null)
						{
							this.Log.DebugTag(4039180U, string.Format(CultureInfo.InvariantCulture, "Skipping soft deleting orphan site (Id = [{0}], Url = [{1}]).", new object[]
							{
								remedyData.SiteId.ToString(),
								remedyData.Path
							}));
						}
						break;
					}
				}
			}
		}

		// Token: 0x0601DFDE RID: 122846 RVA: 0x00A5AFB0 File Offset: 0x00A591B0
		internal string GetResult()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPContentDatabaseTestResult spcontentDatabaseTestResult in this.TestResults)
			{
				if (this.m_bRepairMode)
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "[{0}] {1} {2} - {3}", new object[]
					{
						spcontentDatabaseTestResult.Category,
						spcontentDatabaseTestResult.Message,
						spcontentDatabaseTestResult.Remedy,
						spcontentDatabaseTestResult.Fixed ? SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphan_Fixed", new object[0]) : SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphan_NotFixed", new object[0])
					}));
				}
				else
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "[{0}] {1} {2}", new object[] { spcontentDatabaseTestResult.Category, spcontentDatabaseTestResult.Message, spcontentDatabaseTestResult.Remedy }));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601DFDF RID: 122847 RVA: 0x00A5B0BC File Offset: 0x00A592BC
		private bool ValidateDatabase()
		{
			string text = "SELECT Version FROM Versions WHERE VersionId = '6333368D-85F0-4EF5-8241-5252B12B2E50'";
			string text2 = "SELECT TOP 1 DirName, LeafName From Docs WITH (NOLOCK)";
			bool flag = true;
			int num = 0;
			while (flag && num < 3)
			{
				flag = false;
				try
				{
					using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
					{
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.HasRows)
							{
								return true;
							}
						}
					}
					using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(text2))
					{
						using (SqlDataReader sqlDataReader2 = this.SqlSession.ExecuteReader(sqlCommand2))
						{
							if (sqlDataReader2.HasRows)
							{
								return true;
							}
						}
					}
				}
				catch (SqlException ex)
				{
					flag = true;
					if (this.Log != null)
					{
						this.Log.InfoTag(2454091U, "SQL exception while validating content database schema: {0}", new object[] { ex.ToString() });
					}
				}
				num++;
			}
			if (this.SchemaVersion <= new Version("3.0.0.0"))
			{
				if (this.Log != null)
				{
					this.Log.WarningTag(2454092U, SPResource.GetString("DatabaseCorruptionTooOld", new object[] { this.DatabaseName }));
				}
				this.TestResults.Add(new SPContentDatabaseTestResult("DatabaseValidation", true, false, SPResource.GetString("DatabaseCorruptionTooOld", new object[] { this.DatabaseName }), SPResource.GetString("DatabaseCorruptionTooOldRemedy", new object[] { this.DatabaseName })));
			}
			else
			{
				if (this.Log != null)
				{
					this.Log.WarningTag(2454093U, SPResource.GetString("DatabaseCorruptionNotContentDatabase", new object[] { this.DatabaseName }));
				}
				this.TestResults.Add(new SPContentDatabaseTestResult("DatabaseValidation", true, false, SPResource.GetString("DatabaseCorruptionNotContentDatabase", new object[] { this.DatabaseName }), null));
			}
			return false;
		}

		// Token: 0x0601DFE0 RID: 122848 RVA: 0x00A5B308 File Offset: 0x00A59508
		private void CheckAppOrphans()
		{
			if (this.SchemaVersion <= new Version("15.0.114.0"))
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(2454094U, string.Format(CultureInfo.InvariantCulture, "Content database {0} is from an early version. App orphan validation does not exist in this database. Skip this check.", new object[] { this.DatabaseName }));
				}
				return;
			}
			if (this.Log != null)
			{
				this.Log.DebugTag(2454095U, string.Format(CultureInfo.InvariantCulture, "Validating Apps in content database {0}.", new object[] { this.DatabaseName }));
			}
			IList<Tuple<Guid, Guid>> list = null;
			try
			{
				list = SPApp.SuperuserDetectOrphans(this.SqlSession, this.DatabaseId);
			}
			catch (SqlException ex)
			{
				if (ex.Number == 2812)
				{
					if (this.Log != null)
					{
						this.Log.InfoTag(2454096U, string.Format(CultureInfo.InvariantCulture, "Content database {0} is missing a necessary stored procedure. App orphan validation does not exist in this database. Skip this check. {1}", new object[]
						{
							this.DatabaseName,
							ex.ToString()
						}));
					}
					return;
				}
			}
			if (list != null)
			{
				foreach (Tuple<Guid, Guid> tuple in list)
				{
					if (this.Log != null)
					{
						this.Log.WarningTag(2454097U, SPResource.GetString("DatabaseCorruptionAppOrphan", new object[] { tuple.Item2, this.DatabaseName, tuple.Item1 }));
						this.Log.WarningTag(2454098U, SPResource.GetString("DatabaseCorruptionAppOrphanRemedy", new object[] { tuple.Item2, this.DatabaseName, tuple.Item1 }));
					}
					this.TestResults.Add(new SPContentDatabaseTestResult("OrphanApp", true, false, SPResource.GetString("DatabaseCorruptionAppOrphan", new object[] { tuple.Item2, this.DatabaseName, tuple.Item1 }), SPResource.GetString("DatabaseCorruptionAppOrphanRemedy", new object[] { tuple.Item2, this.DatabaseName, tuple.Item1 })));
				}
			}
		}

		// Token: 0x0601DFE1 RID: 122849 RVA: 0x00A5B5AC File Offset: 0x00A597AC
		private void CheckDatabaseExtensions()
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(3731534U, string.Format(CultureInfo.InvariantCulture, "Validating Extensions in content database {0}.", new object[] { this.DatabaseName }));
			}
			SPContentDatabase spcontentDatabase;
			if (!this.TryGetDatabase(out spcontentDatabase))
			{
				this.Log.DebugTag(4485187U, string.Format(CultureInfo.InvariantCulture, "Extensions in content database {0} will not be evaluated because the service instance could not be determined.", new object[] { this.DatabaseName }));
				return;
			}
			SPContentDatabaseExtensionCollection databaseExtensions = spcontentDatabase.DatabaseExtensions;
			List<SPContentDatabaseTestResult> list = databaseExtensions.ValidateDatabaseExtensions(spcontentDatabase, this.Log);
			this.TestResults.AddRange(list);
		}

		// Token: 0x0601DFE2 RID: 122850 RVA: 0x00A5B658 File Offset: 0x00A59858
		private void CheckEventReceiverAssemblies()
		{
			if (this.SchemaVersion <= new Version("3.0.0.0"))
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(2454099U, string.Format(CultureInfo.InvariantCulture, "Content database {0} is from WSS v2. There is no event receiver registration table. Skip this check.", new object[] { this.DatabaseName }));
				}
				return;
			}
			if (this.Log != null)
			{
				this.Log.DebugTag(2454100U, string.Format(CultureInfo.InvariantCulture, "Validating event receiver assemblies referenced in content database {0} that are installed.", new object[] { this.DatabaseName }));
			}
			string text = "\r\n                SELECT DISTINCT Assembly From EventReceivers WITH (NOLOCK) WHERE Assembly IS NOT NULL AND DataLength(Assembly) > 0\r\n                ";
			string text2 = "\r\n                SELECT DISTINCT Assembly From EventReceivers WITH (NOLOCK) WHERE Assembly IS NOT NULL AND SolutionId IS NULL AND DataLength(Assembly) > 0\r\n                ";
			string text3 = ((this.SchemaVersion >= new Version("4.0.22.0")) ? text2 : text);
			Regex regex = new Regex(",\\s*Version=(12|14|15)\\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			string text4 = ", Version=16.";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text3))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						bool flag = false;
						string @string = sqlDataReader.GetString(0);
						try
						{
							string text5 = "Microsoft.GroupBoard, Version=12.";
							if (@string.IndexOf(text5, StringComparison.CurrentCultureIgnoreCase) == 0)
							{
								flag = true;
							}
							else if (Assembly.ReflectionOnlyLoad(@string) != null)
							{
								flag = true;
							}
						}
						catch (Exception)
						{
							flag = false;
						}
						if (!flag && @string.IndexOf("71e9bce111e9429c", StringComparison.CurrentCultureIgnoreCase) >= 0)
						{
							try
							{
								string text6 = regex.Replace(@string, text4);
								if (text6 != @string && Assembly.ReflectionOnlyLoad(text6) != null)
								{
									flag = true;
								}
							}
							catch (Exception)
							{
								flag = false;
							}
						}
						if (!flag)
						{
							if (this.Log != null)
							{
								this.Log.WarningTag(2454101U, SPResource.GetString("DatabaseCorruptionMissingAssembly", new object[] { @string, this.DatabaseName }));
								this.Log.WarningTag(2454102U, SPResource.GetString("DatabaseCorruptionMissingAssemblyRemedy", new object[] { this.DatabaseName }));
							}
							this.TestResults.Add(new SPContentDatabaseTestResult("MissingAssembly", true, false, SPResource.GetString("DatabaseCorruptionMissingAssembly", new object[] { @string, this.DatabaseName }), SPResource.GetString("DatabaseCorruptionMissingAssemblyRemedy", new object[] { this.DatabaseName })));
						}
					}
				}
			}
		}

		// Token: 0x0601DFE3 RID: 122851 RVA: 0x00A5B928 File Offset: 0x00A59B28
		private void CheckSetupFiles()
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(2454103U, string.Format(CultureInfo.InvariantCulture, "Validating front end files referenced in content database {0} that are installed.", new object[] { this.DatabaseName }));
			}
			string text = "\r\n                SELECT SetupPath, 4 AS CompatLevel, COUNT(1) FROM AllDocs WITH (NOLOCK) WHERE SetupPath IS NOT NULL GROUP BY SetupPath ORDER BY SetupPath\r\n                ";
			string text2 = "\r\n                SELECT SetupPath, CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int) AS CompatLevel, COUNT(1) FROM AllDocs WITH (NOLOCK) INNER JOIN Sites AS S WITH (NOLOCK) ON AllDocs.SiteId = S.Id WHERE SetupPath IS NOT NULL GROUP BY SetupPath, CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int) ORDER BY SetupPath, CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)\r\n                ";
			string text3 = ((this.SchemaVersion >= new Version("15.0.13.0")) ? text2 : text);
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template", 15);
			string genericSetupPath = SPUtility.GetGenericSetupPath4("Template");
			string genericSetupPath2 = SPUtility.GetGenericSetupPath3("Template");
			string genericSetupPath3 = SPUtility.GetGenericSetupPath2("Template");
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text3))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						int num = sqlDataReader.GetInt32(1);
						int @int = sqlDataReader.GetInt32(2);
						if (num < 15)
						{
							num = 14;
						}
						string text4 = SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)num).ToString(CultureInfo.InvariantCulture) + "\\Template\\" + @string;
						if (!this.excludeFiles.ContainsKey(@string))
						{
							FileInfo fileInfo = new FileInfo(Path.Combine((num < 15) ? genericSetupPath : versionedGenericSetupPath, @string));
							if (!fileInfo.Exists)
							{
								if (this.MapFileDictionary.ContainsKey(text4))
								{
									fileInfo = new FileInfo(Path.Combine(SPUtility.GetGenericSetupPathBase(), this.MapFileDictionary[text4]));
									if (fileInfo.Exists)
									{
										if (this.Log != null)
										{
											this.Log.InfoTag(2454104U, string.Format(CultureInfo.InvariantCulture, "File {0} is referenced {1} times in the database {2}, but exists only at {3}. Consider upgrading the feature/solution which contains this file to the latest version.", new object[]
											{
												@string,
												@int,
												this.DatabaseName,
												this.MapFileDictionary[text4]
											}));
											this.Log.InfoTag(2454105U, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName }));
											continue;
										}
										continue;
									}
								}
								if (genericSetupPath != null)
								{
									fileInfo = new FileInfo(Path.Combine(genericSetupPath, @string));
									if (fileInfo.Exists)
									{
										if (!this.excludeFilesIfIn14Path.ContainsKey(@string) && num >= 15)
										{
											string text5 = "14\\Template\\" + @string;
											if (this.MapFileDictionary.ContainsKey(text5))
											{
												fileInfo = new FileInfo(Path.Combine(SPUtility.GetGenericSetupPathBase(), this.MapFileDictionary[text5]));
												if (fileInfo.Exists)
												{
													continue;
												}
											}
											if (this.Log != null)
											{
												this.Log.WarningTag(2454106U, SPResource.GetString("DatabaseCorruptionMissingSetupFile4", new object[] { @string, @int, this.DatabaseName }));
												this.Log.WarningTag(2454107U, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName }));
											}
											this.TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", true, false, SPResource.GetString("DatabaseCorruptionMissingSetupFile4", new object[] { @string, @int, this.DatabaseName }), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName })));
											continue;
										}
										continue;
									}
								}
								if (genericSetupPath2 != null)
								{
									fileInfo = new FileInfo(Path.Combine(genericSetupPath2, @string));
									if (fileInfo.Exists)
									{
										if (this.Log != null)
										{
											this.Log.WarningTag(2454108U, SPResource.GetString("DatabaseCorruptionMissingSetupFile3", new object[] { @string, @int, this.DatabaseName }));
											this.Log.WarningTag(2454109U, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName }));
										}
										this.TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", true, false, SPResource.GetString("DatabaseCorruptionMissingSetupFile3", new object[] { @string, @int, this.DatabaseName }), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName })));
										continue;
									}
								}
								if (genericSetupPath3 != null)
								{
									fileInfo = new FileInfo(Path.Combine(genericSetupPath3, @string));
									if (fileInfo.Exists)
									{
										if (this.Log != null)
										{
											this.Log.WarningTag(2454110U, SPResource.GetString("DatabaseCorruptionMissingSetupFile2", new object[] { @string, @int, this.DatabaseName }));
											this.Log.WarningTag(2454111U, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName }));
										}
										this.TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", true, false, SPResource.GetString("DatabaseCorruptionMissingSetupFile2", new object[] { @string, @int, this.DatabaseName }), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName })));
										continue;
									}
								}
								if (this.Log != null)
								{
									this.Log.WarningTag(2454112U, SPResource.GetString("DatabaseCorruptionMissingSetupFile", new object[] { @string, @int, this.DatabaseName }));
									this.Log.WarningTag(2454113U, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName }));
								}
								this.TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", true, false, SPResource.GetString("DatabaseCorruptionMissingSetupFile", new object[] { @string, @int, this.DatabaseName }), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", new object[] { this.DatabaseName })));
							}
						}
					}
				}
			}
		}

		// Token: 0x0601DFE4 RID: 122852 RVA: 0x00A5BFD0 File Offset: 0x00A5A1D0
		private void Check14ModeSite()
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(8210377U, string.Format(CultureInfo.InvariantCulture, "Verifying that 14 mode sites do not exist in content database {0}.", new object[] { this.DatabaseName }));
			}
			string text = "\r\n                             SELECT COUNT(CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)) AS SiteCount FROM Sites AS S WITH (NOLOCK)\r\n                             Where CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int) = 4\r\n                             GROUP BY CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)\r\n                            ";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							int @int = sqlDataReader.GetInt32(0);
							this.Log.ErrorTag(8210378U, string.Format(CultureInfo.InvariantCulture, "{0} site(s) using SharePoint 2010 experience", new object[] { @int }));
							this.Log.ErrorTag(8210379U, string.Format(CultureInfo.InvariantCulture, "Please upgrade sites using SharePoint 2010 experience in database {0} to SharePoint 2013 before proceeding.", new object[] { this.DatabaseName }));
							this.TestResults.Add(new SPContentDatabaseTestResult("LegacySiteDetected", true, true, SPResource.GetString("Check14ModeSiteFailureMessage", new object[] { @int }), SPResource.GetString("Check14ModeSiteFailureMessageRemedy", new object[] { this.DatabaseName })));
						}
					}
				}
			}
		}

		// Token: 0x0601DFE5 RID: 122853 RVA: 0x00A5C144 File Offset: 0x00A5A344
		private void CheckMasterPageVersions()
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(2454114U, string.Format(CultureInfo.InvariantCulture, "Verifying that v3 sites do not exist in content database {0}.", new object[] { this.DatabaseName }));
			}
			string text = "\r\n                SELECT\r\n                    S.Id, '/' + W.FullUrl, S.HostHeader\r\n                FROM\r\n                    Webs AS W WITH (NOLOCK)\r\n                JOIN\r\n                    Sites AS S WITH (NOLOCK)\r\n                ON\r\n                    S.Id = W.SiteId\r\n                WHERE W.UIVersion = 3";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string text2 = sqlDataReader.GetString(1);
						if (!sqlDataReader.IsDBNull(2))
						{
							if (text2.Length > 1)
							{
								text2 = sqlDataReader.GetString(2) + text2;
							}
							else
							{
								text2 = sqlDataReader.GetString(2);
							}
						}
						string @string = SPResource.GetString("CheckUIVersionFailureMessage", new object[] { text2 });
						this.TestResults.Add(new SPContentDatabaseTestResult("LegacyUIDetected", true, false, @string, SPResource.GetString("CheckUIVersionFailureMessageRemedy", new object[] { text2, this.DatabaseName })));
					}
				}
			}
		}

		// Token: 0x0601DFE6 RID: 122854 RVA: 0x00A5C274 File Offset: 0x00A5A474
		private void CheckWebParts()
		{
			if (this.Log != null)
			{
				this.Log.DebugTag(2454115U, string.Format(CultureInfo.InvariantCulture, "Validating web parts referenced in content database {0} that are installed.", new object[] { this.DatabaseName }));
			}
			string text = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), NULL, NULL FROM WebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL GROUP BY tp_WebPartTypeId\r\n                ";
			string text2 = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), NULL, NULL FROM AllWebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL GROUP BY tp_WebPartTypeId\r\n                ";
			string text3 = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), NULL, NULL FROM AllWebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL AND tp_SolutionId IS NULL GROUP BY tp_WebPartTypeId\r\n                ";
			string text4 = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), tp_Assembly, tp_Class FROM AllWebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL AND tp_SolutionId IS NULL GROUP BY tp_WebPartTypeId, tp_Assembly, tp_Class\r\n                ";
			string text5 = ((this.SchemaVersion >= new Version("4.0.103.0")) ? text4 : ((this.SchemaVersion >= new Version("4.0.22.0")) ? text3 : ((this.SchemaVersion >= new Version("4.0.3.0")) ? text2 : text)));
			SafeControls safeControls = new SafeControls(this.WebApplication, SPUrlZone.Default);
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text5))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						int @int = sqlDataReader.GetInt32(1);
						string text6 = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
						string text7 = (sqlDataReader.IsDBNull(3) ? null : sqlDataReader.GetString(3));
						Type type = null;
						if (!WebPartTypeInfo.TryGetWellKnownTypeId(guid, out type) && safeControls.InitializationSucceeded)
						{
							type = safeControls.GetTypeFromGuid(false, guid, Guid.Empty, null, text6, text7, false);
						}
						if (type == null)
						{
							string text8;
							if (text6 != null || text7 != null)
							{
								text8 = SPResource.GetString("DatabaseCorruptionMissingWebPartExtra", new object[] { guid, @int, text6, text7, this.DatabaseName });
							}
							else
							{
								text8 = SPResource.GetString("DatabaseCorruptionMissingWebPart", new object[] { guid, @int, this.DatabaseName });
							}
							if (this.Log != null)
							{
								this.Log.WarningTag(2454144U, text8);
								this.Log.WarningTag(2454145U, SPResource.GetString("DatabaseCorruptionMissingWebPartRemedy", new object[] { this.DatabaseName }));
							}
							this.TestResults.Add(new SPContentDatabaseTestResult("MissingWebPart", true, false, text8, SPResource.GetString("DatabaseCorruptionMissingWebPartRemedy", new object[] { this.DatabaseName })));
						}
						else if (this.Log != null)
						{
							this.Log.DebugTag(2454146U, string.Format(CultureInfo.InvariantCulture, "Web Part Type Id [{0}], referenced [{1}] times in the data, is mapped to [{2}]", new object[] { guid, @int, type }));
						}
					}
				}
			}
		}

		// Token: 0x0601DFE7 RID: 122855 RVA: 0x00A5C584 File Offset: 0x00A5A784
		private void CheckMissingFeatures(bool showLocation)
		{
			if (this.SchemaVersion < new Version("3.0.50.0"))
			{
				return;
			}
			SPFarm local = SPFarm.Local;
			Dictionary<Guid, SPContentDatabaseIntegrity.FeatureReference> dictionary = new Dictionary<Guid, SPContentDatabaseIntegrity.FeatureReference>();
			Dictionary<Guid, SPContentDatabaseIntegrity.FeatureReference> dictionary2 = new Dictionary<Guid, SPContentDatabaseIntegrity.FeatureReference>();
			if (local == null)
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(2454147U, string.Format(CultureInfo.InvariantCulture, "Skip checking for missing features because the server does not appear to be attached to a farm.", new object[0]));
				}
				return;
			}
			if (this.Log != null)
			{
				this.Log.DebugTag(2454148U, string.Format(CultureInfo.InvariantCulture, "Looking for features referenced in content database {0} that are not currently installed.", new object[] { this.DatabaseName }));
			}
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			string text7 = string.Empty;
			if (showLocation)
			{
				text = ",\r\n                    S.Id as SiteId,\r\n                    CASE WHEN F.WebId = '00000000-0000-0000-0000-000000000000' THEN S.RootWebId ELSE F.WebId END as FeatureWebId,\r\n                    COALESCE(S.HostHeader + '/',N'/')+W.FullUrl As Url\r\n                    ";
				text3 = "\r\n                    JOIN\r\n                        Webs AS W WITH (NOLOCK)\r\n                    ON\r\n                        F.SiteId = W.SiteId AND\r\n                        ((F.WebId = W.Id) OR (F.WebId = '00000000-0000-0000-0000-000000000000' AND S.RootwebId = W.Id))\r\n                ";
				text2 = "\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        F.SiteId = S.Id" + text3;
				text4 = ",\r\n                    AL.tp_SiteId, AL.tp_WebId,\r\n                    COALESCE(S.HostHeader + '/',N'/')+dbo.fn_GetFullUrl(D.DirName, D.LeafName) as Url\r\n                ";
				text5 = "\r\n                    JOIN Docs AS D WITH (NOLOCK)\r\n                    ON\r\n                        AL.tp_SiteId = D.SiteId AND AL.tp_RootFolder = D.Id\r\n                ";
				text6 = ",\r\n                    W.SiteId, AL.tp_WebId,\r\n                    COALESCE(S.HostHeader + '/',N'/')+dbo.fn_GetFullUrl(D.DirName, D.LeafName) as Url\r\n                ";
				text7 = "\r\n                    JOIN Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        W.SiteId = S.Id\r\n                    JOIN Docs AS D WITH (NOLOCK)\r\n                    ON\r\n                        W.SiteId = D.SiteId AND AL.tp_RootFolder = D.Id\r\n                ";
			}
			string text8 = string.Concat(new string[] { "\r\n                SELECT DISTINCT\r\n                    F.FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName,\r\n                    CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)", text, "\r\n                FROM\r\n                    Features AS F WITH (NOLOCK)\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    F.SiteId = FT.SiteId AND\r\n                    F.FeatureId = FT.FeatureId\r\n                JOIN\r\n                    Sites AS S\r\n                ON\r\n                    F.SiteId = S.Id", text3, "\r\n                WHERE\r\n                    F.FeatureId IS NOT NULL AND F.SolutionId IS NULL\r\n\r\n                UNION\r\n\r\n                SELECT DISTINCT\r\n                    AL.tp_FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName,\r\n                    CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)", text4, "\r\n                FROM\r\n                    AllLists AS AL WITH (NOLOCK)\r\n                LEFT OUTER JOIN\r\n                    Features AS F\r\n                ON\r\n                    F.SiteId = AL.tp_SiteId AND F.FeatureId = AL.tp_FeatureId\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    AL.tp_SiteId = FT.SiteId AND\r\n                    AL.tp_FeatureId = FT.FeatureId\r\n                JOIN\r\n                    Sites as S\r\n                ON\r\n                    AL.tp_SiteId = S.Id", text5, "\r\n                WHERE\r\n                    tp_FeatureId IS NOT NULL AND F.SolutionId IS NULL AND F.FeatureId IS NULL\r\n\r\n\r\n                ORDER BY FID\r\n                " });
			string text9 = string.Concat(new string[] { "\r\n                SELECT DISTINCT\r\n                    F.FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName, 4", text, "\r\n                FROM\r\n                    Features AS F WITH (NOLOCK)\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    F.FeatureId = FT.FeatureId", text2, "\r\n                WHERE\r\n                    F.FeatureId IS NOT NULL AND F.SolutionId IS NULL\r\n\r\n                UNION\r\n\r\n                SELECT DISTINCT\r\n                    AL.tp_FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName, 4", text6, "\r\n                FROM\r\n                    AllLists AS AL WITH (NOLOCK)\r\n                JOIN\r\n                    Webs AS W WITH (NOLOCK)\r\n                ON\r\n                    W.Id = AL.tp_WebId\r\n                LEFT OUTER JOIN\r\n                    Features AS F WITH (NOLOCK)\r\n                ON\r\n                    F.SiteId = W.SiteId AND F.FeatureId = AL.tp_FeatureId\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    AL.tp_FeatureId = FT.FeatureId", text7, "\r\n                WHERE\r\n                    tp_FeatureId IS NOT NULL AND F.SolutionId IS NULL AND F.FeatureId IS NULL\r\n\r\n                ORDER BY FID\r\n                " });
			string text10 = "\r\n                SELECT DISTINCT FeatureId, NULL, NULL, NULL, 4, NULL, NULL, NULL FROM Features WITH (NOLOCK) WHERE FeatureId IS NOT NULL\r\n                UNION\r\n                SELECT DISTINCT tp_FeatureId, NULL, NULL, NULL, 4, NULL, NULL, NULL From AllLists WITH (NOLOCK) WHERE tp_FeatureId IS NOT NULL\r\n                ";
			string text11 = ((this.SchemaVersion >= new Version("15.0.13.0")) ? text8 : ((this.SchemaVersion >= new Version("4.0.128.0")) ? text9 : text10));
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text11))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						string text12 = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
						string text13 = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
						string text14 = (sqlDataReader.IsDBNull(3) ? null : sqlDataReader.GetString(3));
						int @int = sqlDataReader.GetInt32(4);
						Dictionary<Guid, SPContentDatabaseIntegrity.FeatureReference> dictionary3 = ((@int == 15) ? dictionary2 : dictionary);
						if (!dictionary3.ContainsKey(guid))
						{
							dictionary3[guid] = new SPContentDatabaseIntegrity.FeatureReference(guid, text12, text13, text14);
						}
						if (showLocation)
						{
							Guid guid2 = (sqlDataReader.IsDBNull(5) ? Guid.Empty : sqlDataReader.GetGuid(5));
							Guid guid3 = (sqlDataReader.IsDBNull(6) ? Guid.Empty : sqlDataReader.GetGuid(6));
							string text15 = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
							dictionary3[guid].AddLocation(new SPTestResultLocation(guid2, guid3, text15));
						}
					}
				}
			}
			this.CheckFeatureAtCompatibilityLevel(dictionary2, 15);
			this.CheckFeatureAtCompatibilityLevel(dictionary, 14);
		}

		// Token: 0x0601DFE8 RID: 122856 RVA: 0x00A5C900 File Offset: 0x00A5AB00
		private void CheckFeatureAtCompatibilityLevel(Dictionary<Guid, SPContentDatabaseIntegrity.FeatureReference> dictFeatureReference, int compatibilityLevel)
		{
			SPFarm local = SPFarm.Local;
			foreach (KeyValuePair<Guid, SPContentDatabaseIntegrity.FeatureReference> keyValuePair in dictFeatureReference)
			{
				Guid key = keyValuePair.Key;
				SPContentDatabaseIntegrity.FeatureReference value = keyValuePair.Value;
				if (local.FeatureDefinitions[key, compatibilityLevel] == null)
				{
					if (SPManager.Instance.FeatureUpgradeConfiguration.FeatureToBeDeprecated(key))
					{
						if (this.Log != null)
						{
							this.Log.DebugTag(2454149U, string.Format(CultureInfo.InvariantCulture, "Found a missing feature {0}. But it will be deprecated during upgrade.", new object[] { key }));
						}
					}
					else if ((!(key == Guid.Parse("c85e5759-f323-4efb-b548-443d2216efb5")) || compatibilityLevel != 14) && !(key == Guid.Parse("d70044a4-9f71-4a3f-9998-e7238c11ce1a")))
					{
						if (this.Log != null)
						{
							this.Log.ErrorTag(2454151U, SPResource.GetString("DatabaseCorruptionMissingFeatureRemedy", new object[] { value, this.DatabaseName }));
						}
						this.TestResults.Add(new SPContentDatabaseTestResult("MissingFeature", true, false, SPResource.GetString("DatabaseCorruptionMissingFeature", new object[] { this.DatabaseName, value }), SPResource.GetString("DatabaseCorruptionMissingFeatureRemedy", new object[] { value, this.DatabaseName }), value.Locations));
					}
				}
			}
		}

		// Token: 0x0601DFE9 RID: 122857 RVA: 0x00A5CAAC File Offset: 0x00A5ACAC
		private SPContentDatabaseIntegrity.SiteTemplateReference FindSiteTemplateReference(List<SPContentDatabaseIntegrity.SiteTemplateReference> listSiteTemplateRef, int cl, int lcid, int id)
		{
			foreach (SPContentDatabaseIntegrity.SiteTemplateReference siteTemplateReference in listSiteTemplateRef)
			{
				if (siteTemplateReference.m_cl == cl && siteTemplateReference.m_lcid == lcid && siteTemplateReference.m_id == id)
				{
					return siteTemplateReference;
				}
			}
			return null;
		}

		// Token: 0x0601DFEA RID: 122858 RVA: 0x00A5CB18 File Offset: 0x00A5AD18
		private List<SPContentDatabaseIntegrity.SiteTemplateReference> GenerateSiteTemplateDict()
		{
			List<SPContentDatabaseIntegrity.SiteTemplateReference> list = new List<SPContentDatabaseIntegrity.SiteTemplateReference>();
			int[] array = new int[] { 14, 15 };
			foreach (int num in array)
			{
				SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(num);
				foreach (object obj in globalInstalledLanguages)
				{
					SPLanguage splanguage = (SPLanguage)obj;
					SPWebTemplateCollection spwebTemplateCollection = null;
					try
					{
						if (this.Log != null)
						{
							this.Log.DebugTag(2454152U, string.Format(CultureInfo.InvariantCulture, "Retrieving site definition for language {0}...", new object[] { splanguage.LCID }));
						}
						using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
						{
							string webTemplates = requestNoAuth.GetWebTemplates((uint)splanguage.LCID, num);
							spwebTemplateCollection = new SPWebTemplateCollection(webTemplates, (uint)splanguage.LCID);
						}
					}
					catch (SPException ex)
					{
						if (this.Log != null)
						{
							this.Log.WarningTag(2454153U, string.Format(CultureInfo.InvariantCulture, "Could not GetWebTemplates for LCID {0}.", new object[] { splanguage.LCID }), ex);
						}
						continue;
					}
					foreach (object obj2 in spwebTemplateCollection)
					{
						SPWebTemplate spwebTemplate = (SPWebTemplate)obj2;
						if (spwebTemplate.ID != 0)
						{
							int num2 = splanguage.LCID;
							if (SPWebTemplate.LanguageReplacementMapping.ContainsKey(splanguage.LCID))
							{
								num2 = SPWebTemplate.LanguageReplacementMapping[splanguage.LCID];
							}
							SPContentDatabaseIntegrity.SiteTemplateReference siteTemplateReference = new SPContentDatabaseIntegrity.SiteTemplateReference(num, spwebTemplate.ID, num2);
							list.Add(siteTemplateReference);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0601DFEB RID: 122859 RVA: 0x00A5CD60 File Offset: 0x00A5AF60
		private void CheckMissingWebTemplates(bool showLocation)
		{
			SPFarm local = SPFarm.Local;
			Dictionary<SPContentDatabaseIntegrity.SiteTemplateReference, List<SPTestResultLocation>> dictionary = new Dictionary<SPContentDatabaseIntegrity.SiteTemplateReference, List<SPTestResultLocation>>();
			Dictionary<int, Dictionary<int, List<SPTestResultLocation>>> dictionary2 = new Dictionary<int, Dictionary<int, List<SPTestResultLocation>>>();
			dictionary2[14] = new Dictionary<int, List<SPTestResultLocation>>();
			dictionary2[15] = new Dictionary<int, List<SPTestResultLocation>>();
			if (local == null)
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(2454154U, string.Format(CultureInfo.InvariantCulture, "Skip checking for missing site definitions because the server does not appear to be attached to a farm.", new object[0]));
				}
				return;
			}
			if (this.Log != null)
			{
				this.Log.DebugTag(2454155U, string.Format(CultureInfo.InvariantCulture, "Looking for site definitions referenced in content database {0} that are not currently installed.", new object[] { this.DatabaseName }));
			}
			List<SPContentDatabaseIntegrity.SiteTemplateReference> list = this.GenerateSiteTemplateDict();
			string text2;
			if (this.SchemaVersion >= new Version("15.0.13.0"))
			{
				string text = "CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)";
				if (showLocation)
				{
					text2 = "\r\n                    SELECT Language, WebTemplate, " + text + " AS CompatLevel, SiteId, W.Id,  COALESCE(S.HostHeader + '/',N'/')+W.FullUrl\r\n                    FROM Webs AS W WITH (NOLOCK) JOIN Sites AS S WITH (NOLOCK)\r\n                    ON W.SiteId = S.Id\r\n                    ORDER BY Language, WebTemplate, " + text;
				}
				else
				{
					text2 = "SELECT Language, WebTemplate, " + text + " AS CompatLevel, COUNT(1) FROM Webs AS W WITH (NOLOCK) JOIN Sites AS S WITH (NOLOCK) ON W.SiteId = S.Id GROUP BY Language, WebTemplate, " + text;
				}
			}
			else if (showLocation)
			{
				text2 = "\r\n                    SELECT Language, WebTemplate, 4 AS CompatLevel, SiteId, W.Id, COALESCE(S.HostHeader + '/',N'/')+W.FullUrl\r\n                    FROM Webs AS W WITH (NOLOCK) JOIN Sites AS S WITH (NOLOCK)\r\n                    ON W.SiteId = S.Id\r\n                    ORDER BY Language, WebTemplate, CompatLevel";
			}
			else
			{
				text2 = "SELECT Language, WebTemplate, 4 AS CompatLevel, COUNT(1) FROM Webs WITH (NOLOCK) GROUP BY Language, WebTemplate";
			}
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text2))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = Guid.Empty;
						Guid guid2 = Guid.Empty;
						string text3 = null;
						int num = sqlDataReader.GetInt32(0);
						int @int = sqlDataReader.GetInt32(1);
						int num2 = sqlDataReader.GetInt32(2);
						if (num2 < 15)
						{
							num2 = 14;
						}
						if (@int != 0)
						{
							if (SPWebTemplate.LanguageReplacementMapping.ContainsKey(num))
							{
								num = SPWebTemplate.LanguageReplacementMapping[num];
							}
							if (this.FindSiteTemplateReference(list, num2, num, @int) == null)
							{
								if (showLocation)
								{
									guid = sqlDataReader.GetGuid(3);
									guid2 = sqlDataReader.GetGuid(4);
									text3 = sqlDataReader.GetString(5);
									SPContentDatabaseIntegrity.SiteTemplateReference siteTemplateReference = new SPContentDatabaseIntegrity.SiteTemplateReference(num2, @int, num);
									if (!dictionary.ContainsKey(siteTemplateReference))
									{
										dictionary[siteTemplateReference] = new List<SPTestResultLocation>();
									}
									dictionary[siteTemplateReference].Add(new SPTestResultLocation(guid, guid2, text3));
								}
								else
								{
									int int2 = sqlDataReader.GetInt32(3);
									if (this.Log != null)
									{
										this.Log.ErrorTag(2454156U, string.Format(CultureInfo.InvariantCulture, "Found {0} web(s) using missing web template {1} (lcid: {2}) with compatibility level {4} in ContentDatabase {3}.", new object[]
										{
											int2,
											@int,
											SPWebTemplate.LanguageReplacementMapping.ContainsKey(num) ? SPWebTemplate.LanguageReplacementMapping[num] : num,
											this.DatabaseName,
											num2
										}));
										this.Log.ErrorTag(2454157U, SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", new object[] { @int, this.DatabaseName, num2 }));
									}
									this.TestResults.Add(new SPContentDatabaseTestResult("MissingSiteDefinition", true, false, SPResource.GetString("DatabaseCorruptionMissingSiteDefinition15", new object[] { int2, this.DatabaseName, @int, num, num2 }), SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", new object[] { @int, this.DatabaseName, num2 })));
								}
								if (!dictionary2.ContainsKey(num2))
								{
									if (this.Log != null)
									{
										this.Log.ErrorTag(2454158U, string.Format(CultureInfo.InvariantCulture, "Unexpected compatibility level {0} found for site definition.", new object[] { num2 }));
									}
									dictionary2[num2] = new Dictionary<int, List<SPTestResultLocation>>();
								}
								if (!dictionary2[num2].ContainsKey(num))
								{
									dictionary2[num2][num] = new List<SPTestResultLocation>();
								}
								if (guid != Guid.Empty)
								{
									dictionary2[num2][num].Add(new SPTestResultLocation(guid, guid2, text3));
								}
							}
						}
					}
				}
			}
			if (showLocation)
			{
				foreach (KeyValuePair<SPContentDatabaseIntegrity.SiteTemplateReference, List<SPTestResultLocation>> keyValuePair in dictionary)
				{
					SPContentDatabaseIntegrity.SiteTemplateReference key = keyValuePair.Key;
					List<SPTestResultLocation> value = keyValuePair.Value;
					int count = value.Count;
					if (this.Log != null)
					{
						this.Log.ErrorTag(2454159U, string.Format(CultureInfo.InvariantCulture, "Found {0} web(s) using missing web template {1} (lcid: {2}) with compatibility level {4} in ContentDatabase {3}.", new object[] { count, key.m_id, key.m_lcid, this.DatabaseName, key.m_cl }));
						this.Log.ErrorTag(2454160U, SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", new object[] { key.m_id, this.DatabaseName, key.m_cl }));
					}
					this.TestResults.Add(new SPContentDatabaseTestResult("MissingSiteDefinition", true, false, SPResource.GetString("DatabaseCorruptionMissingSiteDefinition15", new object[] { count, this.DatabaseName, key.m_id, key.m_lcid, key.m_cl }), SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", new object[] { key.m_id, this.DatabaseName, key.m_cl }), value));
				}
			}
			int lcid = SPAdministrationServiceUtilities.ServerCulture.LCID;
			foreach (KeyValuePair<int, Dictionary<int, List<SPTestResultLocation>>> keyValuePair2 in dictionary2)
			{
				List<int> list2 = SPAdministrationServiceUtilities.LanguagePackInstalled(keyValuePair2.Key);
				foreach (KeyValuePair<int, List<SPTestResultLocation>> keyValuePair3 in keyValuePair2.Value)
				{
					int key2 = keyValuePair3.Key;
					List<SPTestResultLocation> list3 = keyValuePair3.Value;
					if (list3.Count == 0)
					{
						list3 = null;
					}
					if (key2 != lcid && !list2.Contains(key2))
					{
						this.TestResults.Add(new SPContentDatabaseTestResult("MissingLanguagePack", true, false, SPResource.GetString("DatabaseCorruptionMissingLanguagePack", new object[]
						{
							key2,
							new CultureInfo(key2).DisplayName
						}), null, list3));
					}
				}
			}
		}

		// Token: 0x0601DFEC RID: 122860 RVA: 0x00A5D4E0 File Offset: 0x00A5B6E0
		private void CheckOrphanedSites()
		{
			string text = "\r\nCREATE TABLE #ContentSites (\r\n    Id uniqueidentifier PRIMARY KEY,\r\n    Path nvarchar(128) COLLATE Latin1_General_CI_AS_KS_WS null,\r\n    IsHostHeaderSite bit,\r\n    DateRowAdded datetime NOT NULL)\r\n";
			string text2 = "\r\nINSERT INTO #ContentSites VALUES ({0}, {1}, {2}, {3})\r\n";
			string text3 = "\r\n    /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n    SELECT\r\n        CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE())\r\n    FROM\r\n    #ContentSites AS CS\r\n    OUTER APPLY\r\n        TVF_SiteMap_NoLock_Id_Visible(CS.Id) AS S\r\n    WHERE\r\n        S.Id IS NULL OR\r\n        S.Path != CS.Path\r\n    OPTION (FORCE ORDER)\r\n    \r\n    /* db contains a site id that appears in the site map that is associated with a different database. */\r\n    SELECT\r\n        CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE())\r\n    FROM\r\n    #ContentSites AS CS\r\n    CROSS APPLY\r\n        TVF_SiteMap_NoLock_Id_Visible(CS.Id) AS S\r\n    CROSS APPLY\r\n        TVF_DatabaseRegistration_NoLock_DatabaseId_FarmId(S.DatabaseId, @FarmId) AS DR\r\n    WHERE\r\n        S.DatabaseId <> @DatabaseId\r\n    OPTION (FORCE ORDER)\r\n    \r\n    /* db contains a site url that is already used by a different site in the same web application */\r\n    SELECT\r\n        CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE())\r\n    FROM\r\n    #ContentSites AS CS\r\n    CROSS APPLY\r\n        TVF_SiteMap_NoLock_Path(CS.Path) AS S\r\n    CROSS APPLY\r\n        TVF_DatabaseRegistration_NoLock_PK(S.DatabaseId, @FarmId, @ApplicationId) AS DR\r\n    WHERE\r\n        S.DeleteTransactionId = 0x AND\r\n        S.Id <> CS.Id\r\n    OPTION (FORCE ORDER)\r\n    ";
			SPFarm local = SPFarm.Local;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 500;
			if (local == null)
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(2454161U, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the server does not appear to be attached to a farm.", new object[0]));
				}
				return;
			}
			if (this.WebApplication == null)
			{
				if (this.Log != null)
				{
					this.Log.ErrorTag(2454162U, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the database does not belong to any web application. This should not happen.", new object[0]));
				}
				return;
			}
			SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			using (PersistentSqlSession persistentSqlSession = internalSiteMapProviderDatabase.CreatePersistentSqlSession())
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(2454163U, string.Format(CultureInfo.InvariantCulture, "Creating #ContentSite Table in database {0}.", new object[] { internalSiteMapProviderDatabase.Name }));
				}
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
				{
					persistentSqlSession.ExecuteNonQuery(sqlCommand);
				}
				if (this.Log != null)
				{
					this.Log.DebugTag(2454164U, string.Format(CultureInfo.InvariantCulture, "Populating #ContentSite Table in database {0}.", new object[] { internalSiteMapProviderDatabase.Name }));
				}
				using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(string.Empty))
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumSitesForOrphanCheck())
					{
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								num++;
								num3++;
								Guid guid = sqlDataReader.GetGuid(0);
								string text4 = sqlDataReader.GetString(1);
								bool flag = false;
								DateTime dateTime = (DateTime)SqlDateTime.MinValue;
								if (!sqlDataReader.IsDBNull(2))
								{
									flag = true;
									if (text4.Length > 1)
									{
										text4 = sqlDataReader.GetString(2) + text4;
									}
									else
									{
										text4 = sqlDataReader.GetString(2);
									}
								}
								if (!sqlDataReader.IsDBNull(3))
								{
									dateTime = sqlDataReader.GetDateTime(3);
								}
								string text5 = string.Format(CultureInfo.InvariantCulture, "@Id_{0}", new object[] { num3 });
								string text6 = string.Format(CultureInfo.InvariantCulture, "@Path_{0}", new object[] { num3 });
								string text7 = string.Format(CultureInfo.InvariantCulture, "@IsHostHeader_{0}", new object[] { num3 });
								string text8 = string.Format(CultureInfo.InvariantCulture, "@DateRowAdded_{0}", new object[] { num3 });
								SqlCommand sqlCommand3 = sqlCommand2;
								sqlCommand3.CommandText += string.Format(CultureInfo.InvariantCulture, text2, new object[] { text5, text6, text7, text8 });
								sqlCommand2.Parameters.AddWithValue(text5, guid);
								sqlCommand2.Parameters.AddWithValue(text6, text4);
								sqlCommand2.Parameters.AddWithValue(text7, flag);
								sqlCommand2.Parameters.AddWithValue(text8, dateTime);
								if (num3 == num4)
								{
									persistentSqlSession.ExecuteNonQuery(sqlCommand2);
									sqlCommand2.CommandText = string.Empty;
									sqlCommand2.Parameters.Clear();
									num3 = 0;
									num2++;
								}
							}
							if (num3 > 0)
							{
								persistentSqlSession.ExecuteNonQuery(sqlCommand2);
								sqlCommand2.CommandText = string.Empty;
								sqlCommand2.Parameters.Clear();
								num3 = 0;
								num2++;
							}
						}
					}
				}
				if (this.Log != null)
				{
					this.Log.DebugTag(2454165U, string.Format(CultureInfo.InvariantCulture, "[{0}] sites data populated in [{1}] batches", new object[] { num, num2 }));
				}
				using (SqlCommand sqlCommand4 = SPSqlCommandFactory.Make("SELECT COUNT(1) FROM #ContentSites"))
				{
					using (SqlDataReader sqlDataReader2 = persistentSqlSession.ExecuteReader(sqlCommand4))
					{
						sqlDataReader2.Read();
						int @int = sqlDataReader2.GetInt32(0);
						if (this.Log != null)
						{
							this.Log.DebugTag(2454166U, string.Format(CultureInfo.InvariantCulture, "Found [{0}] rows in #ContentSites Table.", new object[] { @int }));
						}
						if (@int != num && this.Log != null)
						{
							this.Log.ErrorTag(2454167U, string.Format(CultureInfo.InvariantCulture, "The expected number is [{0}].", new object[] { num }));
						}
					}
				}
				if (this.Log != null)
				{
					this.Log.DebugTag(2454168U, string.Format(CultureInfo.InvariantCulture, "Detecting orphan sites in content database {0}.", new object[] { this.DatabaseName }));
				}
				string text9;
				if (local.ConfigurationDatabase.SiteLookupProvider is SPSiteMapDatabaseSiteLookupProvider)
				{
					text9 = text3;
				}
				else
				{
					text9 = "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK,INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_ApplicationId_Path) ON\r\n                    S.Path = CS.Path AND S.ApplicationId = @ApplicationId AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                ";
				}
				using (SqlCommand sqlCommand5 = SPSqlCommandFactory.Make(text9))
				{
					sqlCommand5.Parameters.AddWithValue("@DatabaseId", this.DatabaseId);
					sqlCommand5.Parameters.AddWithValue("@ApplicationId", this.WebApplication.Id);
					sqlCommand5.Parameters.AddWithValue("@FarmId", SPFarm.Local.Id);
					using (SqlDataReader sqlDataReader3 = persistentSqlSession.ExecuteReader(sqlCommand5))
					{
						if (this.DatabaseId != Guid.Empty)
						{
							while (sqlDataReader3.Read())
							{
								Guid guid2 = sqlDataReader3.GetGuid(0);
								string text10 = sqlDataReader3.GetString(1);
								if (this.Log != null)
								{
									this.Log.ErrorTag(2454169U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", new object[]
									{
										this.DatabaseName,
										guid2.ToString(),
										text10
									}));
									this.Log.WarningTag(2454170U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
								}
								SPContentDatabaseTestResult spcontentDatabaseTestResult = new SPContentDatabaseTestResult("SiteOrphan", true, false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", new object[]
								{
									this.DatabaseName,
									guid2.ToString(),
									text10
								}), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
								spcontentDatabaseTestResult.RemedyData = new SPContentDatabaseOrphanRemedyData
								{
									DatabaseId = this.DatabaseId,
									SiteId = guid2,
									Path = text10,
									HoursSinceRowAdded = sqlDataReader3.GetInt32(2),
									RemedyAction = SPContentDatabaseTestResultRemedy.AddToSiteMap
								};
								this.TestResults.Add(spcontentDatabaseTestResult);
							}
						}
						sqlDataReader3.NextResult();
						while (sqlDataReader3.Read())
						{
							Guid guid2 = sqlDataReader3.GetGuid(0);
							string text10 = sqlDataReader3.GetString(1);
							Guid guid3 = sqlDataReader3.GetGuid(2);
							string text11 = sqlDataReader3.GetString(3);
							if (this.Log != null)
							{
								this.Log.ErrorTag(2454171U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", new object[]
								{
									this.DatabaseName,
									guid2.ToString(),
									text10,
									guid3.ToString(),
									text11
								}));
								this.Log.WarningTag(2454172U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							}
							SPContentDatabaseTestResult spcontentDatabaseTestResult2 = new SPContentDatabaseTestResult("SiteOrphan", true, false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", new object[]
							{
								this.DatabaseName,
								guid2.ToString(),
								text10,
								guid3.ToString(),
								text11
							}), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							spcontentDatabaseTestResult2.RemedyData = new SPContentDatabaseOrphanRemedyData
							{
								DatabaseId = guid3,
								SiteId = guid2,
								Path = text10,
								SiteIdOther = guid2,
								HoursSinceRowAdded = sqlDataReader3.GetInt32(4),
								RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite
							};
							this.TestResults.Add(spcontentDatabaseTestResult2);
						}
						sqlDataReader3.NextResult();
						while (sqlDataReader3.Read())
						{
							Guid guid2 = sqlDataReader3.GetGuid(0);
							string text10 = sqlDataReader3.GetString(1);
							Guid guid3 = sqlDataReader3.GetGuid(2);
							string text11 = sqlDataReader3.GetString(3);
							if (this.Log != null)
							{
								this.Log.ErrorTag(2454173U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", new object[]
								{
									this.DatabaseName,
									guid2.ToString(),
									text10,
									guid3.ToString(),
									text11
								}));
								this.Log.WarningTag(2454174U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							}
							SPContentDatabaseTestResult spcontentDatabaseTestResult3 = new SPContentDatabaseTestResult("SiteOrphan", true, false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", new object[]
							{
								this.DatabaseName,
								guid2.ToString(),
								text10,
								guid3.ToString(),
								text11
							}), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							spcontentDatabaseTestResult3.RemedyData = new SPContentDatabaseOrphanRemedyData
							{
								DatabaseId = guid3,
								SiteId = guid2,
								Path = text10,
								SiteIdOther = sqlDataReader3.GetGuid(4),
								HoursSinceRowAdded = sqlDataReader3.GetInt32(5),
								RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite
							};
							this.TestResults.Add(spcontentDatabaseTestResult3);
						}
					}
				}
			}
		}

		// Token: 0x0601DFED RID: 122861 RVA: 0x00A5DFD8 File Offset: 0x00A5C1D8
		private void CheckOrphanedSitesOLD()
		{
			string text = "\r\n                SELECT\r\n                    S.Id, '/' + W.FullUrl, S.HostHeader, S.LastContentChange\r\n                FROM\r\n                    Webs AS W WITH (NOLOCK)\r\n                JOIN\r\n                    Sites AS S WITH (NOLOCK)\r\n                ON\r\n                    S.Id = W.SiteId AND W.ParentWebId IS NULL\r\n                ";
			string text2 = "\r\n                SELECT\r\n                    S.Id, '/' + W.FullUrl, S.HostHeader, S.DateRowAdded\r\n                FROM\r\n                    Webs AS W WITH (NOLOCK)\r\n                JOIN\r\n                    AllSites AS S WITH (NOLOCK)\r\n                ON\r\n                    S.Id = W.SiteId AND W.ParentWebId IS NULL\r\n                WHERE\r\n                    S.Deleted = CONVERT(bit, 0)\r\n                ";
			string text3 = "\r\n                CREATE TABLE #ContentSites (\r\n                    Id uniqueidentifier PRIMARY KEY,\r\n                    Path nvarchar(128) COLLATE Latin1_General_CI_AS_KS_WS null,\r\n                    IsHostHeaderSite bit,\r\n                    DateRowAdded datetime NOT NULL)\r\n                ";
			string text4 = "\r\n                INSERT INTO #ContentSites VALUES ({0}, {1}, {2}, {3})\r\n                ";
			string text5 = "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN DatabaseRegistration AS DR WITH (NOLOCK, FORCESEEK, INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId) ON\r\n                    S.DatabaseId = DR.DatabaseId\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId AND\r\n                    DR.FarmId = @FarmId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_DatabaseId_Path) ON S.Path = CS.Path\r\n                INNER JOIN DatabaseRegistration AS DR WITH (NOLOCK, FORCESEEK, INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId) ON\r\n                    S.DatabaseId = DR.DatabaseId AND DR.FarmId = @FarmId AND DR.ApplicationId = @ApplicationId\r\n                WHERE\r\n                    S.DeleteTransactionId = 0x AND\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                ";
			SPFarm local = SPFarm.Local;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 500;
			if (local == null)
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(6345439U, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the server does not appear to be attached to a farm.", new object[0]));
				}
				return;
			}
			if (this.WebApplication == null)
			{
				if (this.Log != null)
				{
					this.Log.ErrorTag(6345440U, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the database does not belong to any web application. This should not happen.", new object[0]));
				}
				return;
			}
			SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			using (PersistentSqlSession persistentSqlSession = internalSiteMapProviderDatabase.CreatePersistentSqlSession())
			{
				if (this.Log != null)
				{
					this.Log.DebugTag(6345441U, string.Format(CultureInfo.InvariantCulture, "Creating #ContentSite Table in database {0}.", new object[] { internalSiteMapProviderDatabase.Name }));
				}
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text3))
				{
					persistentSqlSession.ExecuteNonQuery(sqlCommand);
				}
				if (this.Log != null)
				{
					this.Log.DebugTag(6345442U, string.Format(CultureInfo.InvariantCulture, "Populating #ContentSite Table in database {0}.", new object[] { internalSiteMapProviderDatabase.Name }));
				}
				string text6;
				if (this.SchemaVersion >= new Version("16.0.14.0"))
				{
					text6 = text2;
				}
				else
				{
					text6 = text;
				}
				using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(string.Empty))
				{
					using (SqlCommand sqlCommand3 = SPSqlCommandFactory.Make(text6))
					{
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand3))
						{
							while (sqlDataReader.Read())
							{
								num++;
								num3++;
								Guid guid = sqlDataReader.GetGuid(0);
								string text7 = sqlDataReader.GetString(1);
								bool flag = false;
								DateTime dateTime = (DateTime)SqlDateTime.MinValue;
								if (!sqlDataReader.IsDBNull(2))
								{
									flag = true;
									if (text7.Length > 1)
									{
										text7 = sqlDataReader.GetString(2) + text7;
									}
									else
									{
										text7 = sqlDataReader.GetString(2);
									}
								}
								if (!sqlDataReader.IsDBNull(3))
								{
									dateTime = sqlDataReader.GetDateTime(3);
								}
								string text8 = string.Format(CultureInfo.InvariantCulture, "@Id_{0}", new object[] { num3 });
								string text9 = string.Format(CultureInfo.InvariantCulture, "@Path_{0}", new object[] { num3 });
								string text10 = string.Format(CultureInfo.InvariantCulture, "@IsHostHeader_{0}", new object[] { num3 });
								string text11 = string.Format(CultureInfo.InvariantCulture, "@DateRowAdded_{0}", new object[] { num3 });
								SqlCommand sqlCommand4 = sqlCommand2;
								sqlCommand4.CommandText += string.Format(CultureInfo.InvariantCulture, text4, new object[] { text8, text9, text10, text11 });
								sqlCommand2.Parameters.AddWithValue(text8, guid);
								sqlCommand2.Parameters.AddWithValue(text9, text7);
								sqlCommand2.Parameters.AddWithValue(text10, flag);
								sqlCommand2.Parameters.AddWithValue(text11, dateTime);
								if (num3 == num4)
								{
									persistentSqlSession.ExecuteNonQuery(sqlCommand2);
									sqlCommand2.CommandText = string.Empty;
									sqlCommand2.Parameters.Clear();
									num3 = 0;
									num2++;
								}
							}
							if (num3 > 0)
							{
								persistentSqlSession.ExecuteNonQuery(sqlCommand2);
								sqlCommand2.CommandText = string.Empty;
								sqlCommand2.Parameters.Clear();
								num3 = 0;
								num2++;
							}
						}
					}
				}
				if (this.Log != null)
				{
					this.Log.DebugTag(6345443U, string.Format(CultureInfo.InvariantCulture, "[{0}] sites data populated in [{1}] batches", new object[] { num, num2 }));
				}
				using (SqlCommand sqlCommand5 = SPSqlCommandFactory.Make("SELECT COUNT(1) FROM #ContentSites"))
				{
					using (SqlDataReader sqlDataReader2 = persistentSqlSession.ExecuteReader(sqlCommand5))
					{
						sqlDataReader2.Read();
						int @int = sqlDataReader2.GetInt32(0);
						if (this.Log != null)
						{
							this.Log.DebugTag(6345472U, string.Format(CultureInfo.InvariantCulture, "Found [{0}] rows in #ContentSites Table.", new object[] { @int }));
						}
						if (@int != num && this.Log != null)
						{
							this.Log.ErrorTag(6345473U, string.Format(CultureInfo.InvariantCulture, "The expected number is [{0}].", new object[] { num }));
						}
					}
				}
				if (this.Log != null)
				{
					this.Log.DebugTag(6345474U, string.Format(CultureInfo.InvariantCulture, "Detecting orphan sites in content database {0}.", new object[] { this.DatabaseName }));
				}
				if (local.ConfigurationDatabase.SiteLookupProvider is SPSiteMapDatabaseSiteLookupProvider)
				{
					text6 = text5;
				}
				else
				{
					text6 = "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK,INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_ApplicationId_Path) ON\r\n                    S.Path = CS.Path AND S.ApplicationId = @ApplicationId AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                ";
				}
				using (SqlCommand sqlCommand6 = SPSqlCommandFactory.Make(text6))
				{
					sqlCommand6.Parameters.AddWithValue("@DatabaseId", this.DatabaseId);
					sqlCommand6.Parameters.AddWithValue("@ApplicationId", this.WebApplication.Id);
					sqlCommand6.Parameters.AddWithValue("@FarmId", SPFarm.Local.Id);
					using (SqlDataReader sqlDataReader3 = persistentSqlSession.ExecuteReader(sqlCommand6))
					{
						if (this.DatabaseId != Guid.Empty)
						{
							while (sqlDataReader3.Read())
							{
								Guid guid2 = sqlDataReader3.GetGuid(0);
								string text12 = sqlDataReader3.GetString(1);
								if (this.Log != null)
								{
									this.Log.ErrorTag(6345475U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", new object[]
									{
										this.DatabaseName,
										guid2.ToString(),
										text12
									}));
									this.Log.WarningTag(6345476U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
								}
								SPContentDatabaseTestResult spcontentDatabaseTestResult = new SPContentDatabaseTestResult("SiteOrphan", true, false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", new object[]
								{
									this.DatabaseName,
									guid2.ToString(),
									text12
								}), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
								spcontentDatabaseTestResult.RemedyData = new SPContentDatabaseOrphanRemedyData
								{
									DatabaseId = this.DatabaseId,
									SiteId = guid2,
									Path = text12,
									HoursSinceRowAdded = sqlDataReader3.GetInt32(2),
									RemedyAction = SPContentDatabaseTestResultRemedy.AddToSiteMap
								};
								this.TestResults.Add(spcontentDatabaseTestResult);
							}
						}
						sqlDataReader3.NextResult();
						while (sqlDataReader3.Read())
						{
							Guid guid2 = sqlDataReader3.GetGuid(0);
							string text12 = sqlDataReader3.GetString(1);
							Guid guid3 = sqlDataReader3.GetGuid(2);
							string text13 = sqlDataReader3.GetString(3);
							if (this.Log != null)
							{
								this.Log.ErrorTag(6345477U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", new object[]
								{
									this.DatabaseName,
									guid2.ToString(),
									text12,
									guid3.ToString(),
									text13
								}));
								this.Log.WarningTag(6345478U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							}
							SPContentDatabaseTestResult spcontentDatabaseTestResult2 = new SPContentDatabaseTestResult("SiteOrphan", true, false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", new object[]
							{
								this.DatabaseName,
								guid2.ToString(),
								text12,
								guid3.ToString(),
								text13
							}), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							spcontentDatabaseTestResult2.RemedyData = new SPContentDatabaseOrphanRemedyData
							{
								DatabaseId = guid3,
								SiteId = guid2,
								Path = text12,
								SiteIdOther = guid2,
								HoursSinceRowAdded = sqlDataReader3.GetInt32(4),
								RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite
							};
							this.TestResults.Add(spcontentDatabaseTestResult2);
						}
						sqlDataReader3.NextResult();
						while (sqlDataReader3.Read())
						{
							Guid guid2 = sqlDataReader3.GetGuid(0);
							string text12 = sqlDataReader3.GetString(1);
							Guid guid3 = sqlDataReader3.GetGuid(2);
							string text13 = sqlDataReader3.GetString(3);
							if (this.Log != null)
							{
								this.Log.ErrorTag(6345479U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", new object[]
								{
									this.DatabaseName,
									guid2.ToString(),
									text12,
									guid3.ToString(),
									text13
								}));
								this.Log.WarningTag(6345480U, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							}
							SPContentDatabaseTestResult spcontentDatabaseTestResult3 = new SPContentDatabaseTestResult("SiteOrphan", true, false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", new object[]
							{
								this.DatabaseName,
								guid2.ToString(),
								text12,
								guid3.ToString(),
								text13
							}), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy", new object[0]));
							spcontentDatabaseTestResult3.RemedyData = new SPContentDatabaseOrphanRemedyData
							{
								DatabaseId = guid3,
								SiteId = guid2,
								Path = text12,
								SiteIdOther = sqlDataReader3.GetGuid(4),
								HoursSinceRowAdded = sqlDataReader3.GetInt32(5),
								RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite
							};
							this.TestResults.Add(spcontentDatabaseTestResult3);
						}
					}
				}
			}
		}

		// Token: 0x0601DFEE RID: 122862 RVA: 0x00A5EAFC File Offset: 0x00A5CCFC
		private void AssertValidMaxRowOrdinalInAudTable()
		{
			string text = "SELECT ListTitle=L.tp_Title, ListUrl=D.DirName+'/'+D.LeafName, ListMaxRowOrdinal=MAX(UD.tp_RowOrdinal) FROM dbo.AllUserData AS UD WITH (NOLOCK)\r\n                  JOIN dbo.AllLists AS L WITH (NOLOCK) ON (L.tp_ID = UD.tp_ListId)\r\n                  JOIN dbo.AllDocs AS D WITH (NOLOCK) ON (L.tp_RootFolder = D.Id)\r\n                    WHERE (UD.tp_RowOrdinal > 255)\r\n                    GROUP BY L.tp_Title, D.DirName, D.LeafName";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					string text2 = string.Empty;
					string text3 = string.Empty;
					while (sqlDataReader.Read())
					{
						text2 = sqlDataReader.GetString(0);
						text3 = sqlDataReader.GetString(1);
						int @int = sqlDataReader.GetInt32(2);
						if (@int > 0)
						{
							string @string = SPResource.GetString("AssertValidMaxRowOrdinalInAudTable_RowOrdinalValueError", new object[] { text2, text3, @int });
							if (this.Log != null)
							{
								this.Log.ErrorTag(2454175U, @string);
								this.Log.WarningTag(2454176U, SPResource.GetString("AssertValidMaxRowOrdinalInAudTable_FinalError", new object[0]));
							}
							this.TestResults.Add(new SPContentDatabaseTestResult("InvalidRowOrdinal", true, true, @string, SPResource.GetString("AssertValidMaxRowOrdinalInAudTable_FinalError", new object[0])));
						}
					}
				}
			}
		}

		// Token: 0x0601DFEF RID: 122863 RVA: 0x00A5EC28 File Offset: 0x00A5CE28
		private void CheckMaxdopSetting()
		{
			if (!this.SqlSession.IsSqlAzure)
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("SELECT value FROM sys.configurations WHERE name = 'max degree of parallelism'"))
				{
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
					{
						if (!sqlDataReader.Read() || sqlDataReader.GetInt32(0) != 1)
						{
							string @string = SPResource.GetString("DatabaseMaxDop", new object[0]);
							this.Log.WarningTag(2454177U, @string);
							this.TestResults.Add(new SPContentDatabaseTestResult("CheckMaxdopSetting", false, false, @string, @string));
						}
					}
				}
			}
		}

		// Token: 0x0601DFF0 RID: 122864 RVA: 0x00A5ECDC File Offset: 0x00A5CEDC
		private string CheckAuthenticationCompatibilitySqlQuery(SPContentDatabaseIntegrityCheckOptions options, bool checkForClaimsUsers)
		{
			string text = "\r\n                SELECT {0} [tp_SiteID],[tp_Login] FROM [UserInfo] WITH (NOLOCK) WHERE tp_IsActive = 1 AND tp_SiteAdmin = 1 AND tp_Deleted = 0 and tp_Login {1} LIKE '{2}:%'\r\n                ";
			return string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				((options & SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck) == SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck) ? "" : "TOP 1",
				checkForClaimsUsers ? "" : "not",
				"i"
			});
		}

		// Token: 0x0601DFF1 RID: 122865 RVA: 0x00A5ED34 File Offset: 0x00A5CF34
		internal void CheckAuthenticationCompatibility(SPContentDatabaseIntegrityCheckOptions options)
		{
			if (null == this.WebApplication)
			{
				if (this.Log != null)
				{
					this.Log.ErrorTag(2454211U, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the database does not belong to any web application. This should not happen.", new object[0]));
				}
				return;
			}
			bool useClaimsAuthentication = this.WebApplication.UseClaimsAuthentication;
			bool flag = false;
			string text = null;
			string text2 = null;
			bool flag2 = (options & SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck) == SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck;
			if (useClaimsAuthentication)
			{
				text = "windows classic";
				text2 = "claims";
			}
			else
			{
				text = "claims";
				text2 = "windows classic";
			}
			string text3 = this.CheckAuthenticationCompatibilitySqlQuery(options, !useClaimsAuthentication);
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text3))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						string text4 = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
						flag = true;
						if (!flag2)
						{
							break;
						}
						if (this.Log != null)
						{
							string @string = SPResource.GetString("DatabaseCorruptionBadSiteUser", new object[] { guid, text4, text, text2 });
							this.Log.ErrorTag(2454212U, @string);
						}
					}
				}
			}
			if (flag)
			{
				string string2 = SPResource.GetString("DatabaseCorruptionBadUsers", new object[]
				{
					this.WebApplication.Name,
					text2,
					text
				});
				if (this.Log != null)
				{
					this.Log.WarningTag(2454213U, string2);
				}
				this.TestResults.Add(new SPContentDatabaseTestResult("Configuration", false, false, string2, SPResource.GetString("DatabaseCorruptionBadUsersRemedy", new object[0])));
			}
		}

		// Token: 0x0401914C RID: 102732
		internal const string sqlstrDetectSiteOrphanRB = "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK,INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_ApplicationId_Path) ON\r\n                    S.Path = CS.Path AND S.ApplicationId = @ApplicationId AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                ";

		// Token: 0x0401914D RID: 102733
		private SqlSession m_session;

		// Token: 0x0401914E RID: 102734
		private string m_name;

		// Token: 0x0401914F RID: 102735
		private Guid m_id;

		// Token: 0x04019150 RID: 102736
		private SPWebApplication m_webApplication;

		// Token: 0x04019151 RID: 102737
		private SPDatabaseServiceInstance m_dbServiceInstance;

		// Token: 0x04019152 RID: 102738
		private bool m_standalone;

		// Token: 0x04019153 RID: 102739
		private SPLog m_log;

		// Token: 0x04019154 RID: 102740
		private List<SPContentDatabaseTestResult> m_lstTestResult;

		// Token: 0x04019155 RID: 102741
		private Version m_schemaVersion;

		// Token: 0x04019156 RID: 102742
		private Version m_storedProcSchemaVersion;

		// Token: 0x04019157 RID: 102743
		private bool m_bRepairMode;

		// Token: 0x04019158 RID: 102744
		private Dictionary<string, string> m_mapFileDict;

		// Token: 0x04019159 RID: 102745
		private string m_userName;

		// Token: 0x0401915A RID: 102746
		private string m_password;

		// Token: 0x0401915B RID: 102747
		private SPContentDatabase m_database;

		// Token: 0x0401915C RID: 102748
		private Dictionary<string, int> excludeFiles;

		// Token: 0x0401915D RID: 102749
		private Dictionary<string, int> excludeFilesIfIn14Path;

		// Token: 0x0200306F RID: 12399
		private class FeatureReference
		{
			// Token: 0x17009A66 RID: 39526
			// (get) Token: 0x0601DFF2 RID: 122866 RVA: 0x00A5EF08 File Offset: 0x00A5D108
			// (set) Token: 0x0601DFF3 RID: 122867 RVA: 0x00A5EF10 File Offset: 0x00A5D110
			public List<SPTestResultLocation> Locations { get; private set; }

			// Token: 0x0601DFF4 RID: 122868 RVA: 0x00A5EF19 File Offset: 0x00A5D119
			public void AddLocation(SPTestResultLocation location)
			{
				if (this.Locations == null)
				{
					this.Locations = new List<SPTestResultLocation>();
				}
				this.Locations.Add(location);
			}

			// Token: 0x0601DFF5 RID: 122869 RVA: 0x00A5EF3A File Offset: 0x00A5D13A
			public FeatureReference(Guid id, string name, string description, string folder)
			{
				this.m_id = id;
				this.m_name = name;
				this.m_description = description;
				this.m_folder = folder;
			}

			// Token: 0x0601DFF6 RID: 122870 RVA: 0x00A5EF60 File Offset: 0x00A5D160
			public override string ToString()
			{
				if (this.m_name != null)
				{
					return SPResource.GetString("FeatureReferenceWithInfo", new object[] { this.m_id, this.m_name, this.m_description, this.m_folder });
				}
				return SPResource.GetString("FeatureReferenceWithoutInfo", new object[] { this.m_id });
			}

			// Token: 0x0401915E RID: 102750
			public string m_name;

			// Token: 0x0401915F RID: 102751
			public Guid m_id;

			// Token: 0x04019160 RID: 102752
			public string m_description;

			// Token: 0x04019161 RID: 102753
			public string m_folder;
		}

		// Token: 0x02003070 RID: 12400
		private class SiteTemplateReference
		{
			// Token: 0x0601DFF7 RID: 122871 RVA: 0x00A5EFD4 File Offset: 0x00A5D1D4
			public SiteTemplateReference(int cl, int id, int lcid)
			{
				this.m_cl = cl;
				this.m_id = id;
				this.m_lcid = lcid;
				this.m_hashValue = string.Concat(new object[] { this.m_cl, "|", this.m_lcid, "|", this.m_id }).GetHashCode();
			}

			// Token: 0x0601DFF8 RID: 122872 RVA: 0x00A5F04E File Offset: 0x00A5D24E
			public override int GetHashCode()
			{
				return this.m_hashValue;
			}

			// Token: 0x0601DFF9 RID: 122873 RVA: 0x00A5F058 File Offset: 0x00A5D258
			public override bool Equals(object o)
			{
				if (o == null)
				{
					return false;
				}
				SPContentDatabaseIntegrity.SiteTemplateReference siteTemplateReference = (SPContentDatabaseIntegrity.SiteTemplateReference)o;
				return this.m_cl == siteTemplateReference.m_cl && this.m_id == siteTemplateReference.m_id && this.m_lcid == siteTemplateReference.m_lcid;
			}

			// Token: 0x04019163 RID: 102755
			public int m_cl;

			// Token: 0x04019164 RID: 102756
			public int m_id;

			// Token: 0x04019165 RID: 102757
			public int m_lcid;

			// Token: 0x04019166 RID: 102758
			private int m_hashValue;
		}
	}
}
