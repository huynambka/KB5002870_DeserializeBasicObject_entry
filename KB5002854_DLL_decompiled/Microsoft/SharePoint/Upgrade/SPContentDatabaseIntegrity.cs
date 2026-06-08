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

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPContentDatabaseIntegrity
{
	private class FeatureReference
	{
		public string m_name;

		public Guid m_id;

		public string m_description;

		public string m_folder;

		public List<SPTestResultLocation> Locations { get; private set; }

		public void AddLocation(SPTestResultLocation location)
		{
			if (Locations == null)
			{
				Locations = new List<SPTestResultLocation>();
			}
			Locations.Add(location);
		}

		public FeatureReference(Guid id, string name, string description, string folder)
		{
			m_id = id;
			m_name = name;
			m_description = description;
			m_folder = folder;
		}

		public override string ToString()
		{
			if (m_name != null)
			{
				return SPResource.GetString("FeatureReferenceWithInfo", m_id, m_name, m_description, m_folder);
			}
			return SPResource.GetString("FeatureReferenceWithoutInfo", m_id);
		}
	}

	private class SiteTemplateReference
	{
		public int m_cl;

		public int m_id;

		public int m_lcid;

		private int m_hashValue;

		public SiteTemplateReference(int cl, int id, int lcid)
		{
			m_cl = cl;
			m_id = id;
			m_lcid = lcid;
			m_hashValue = (m_cl + "|" + m_lcid + "|" + m_id).GetHashCode();
		}

		public override int GetHashCode()
		{
			return m_hashValue;
		}

		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			SiteTemplateReference siteTemplateReference = (SiteTemplateReference)o;
			if (m_cl == siteTemplateReference.m_cl && m_id == siteTemplateReference.m_id)
			{
				return m_lcid == siteTemplateReference.m_lcid;
			}
			return false;
		}
	}

	internal const string sqlstrDetectSiteOrphanRB = "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK,INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_ApplicationId_Path) ON\r\n                    S.Path = CS.Path AND S.ApplicationId = @ApplicationId AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                ";

	private SqlSession m_session;

	private string m_name;

	private Guid m_id;

	private SPWebApplication m_webApplication;

	private SPDatabaseServiceInstance m_dbServiceInstance;

	private bool m_standalone;

	private SPLog m_log;

	private List<SPContentDatabaseTestResult> m_lstTestResult;

	private Version m_schemaVersion;

	private Version m_storedProcSchemaVersion;

	private bool m_bRepairMode;

	private Dictionary<string, string> m_mapFileDict;

	private string m_userName;

	private string m_password;

	private SPContentDatabase m_database;

	private Dictionary<string, int> excludeFiles = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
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

	private Dictionary<string, int> excludeFilesIfIn14Path = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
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

	private string UserName => m_userName;

	private string Password => m_password;

	private SqlSession SqlSession => m_session;

	private Version SchemaVersion => m_schemaVersion;

	private Version StoredProcedureSchemaVersion => m_storedProcSchemaVersion;

	private string DatabaseName => m_name;

	private Guid DatabaseId => m_id;

	private SPWebApplication WebApplication => m_webApplication;

	private SPLog Log => m_log;

	internal List<SPContentDatabaseTestResult> TestResults => m_lstTestResult;

	internal Dictionary<string, string> MapFileDictionary
	{
		get
		{
			if (m_mapFileDict == null)
			{
				m_mapFileDict = new Dictionary<string, string>();
				foreach (SPFeatureDefinition featureDefinition in SPFarm.Local.FeatureDefinitions)
				{
					try
					{
						foreach (SPFeatureUpgradeAction upgradeAction in featureDefinition.UpgradeActions)
						{
							if (!(upgradeAction is SPMapFileUpgradeAction sPMapFileUpgradeAction))
							{
								continue;
							}
							string text = Microsoft.SharePoint.Utilities.SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)featureDefinition.CompatibilityLevel).ToString(CultureInfo.InvariantCulture);
							string text2 = text + "\\Template\\" + sPMapFileUpgradeAction.FromPath;
							string text3 = text + "\\Template\\" + sPMapFileUpgradeAction.ToPath;
							if (!m_mapFileDict.ContainsKey(text2))
							{
								m_mapFileDict[text2] = text3;
							}
							if (!text2.Contains("$Resources:") && !text3.Contains("$Resources:"))
							{
								continue;
							}
							SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(featureDefinition.CompatibilityLevel);
							foreach (SPLanguage item in globalInstalledLanguages)
							{
								text2 = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(text2, "core", (uint)item.LCID);
								text3 = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(text3, "core", (uint)item.LCID);
								if (!m_mapFileDict.ContainsKey(text2))
								{
									m_mapFileDict[text2] = text3;
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(786898u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error evaluating upgrade actions for feature {0} while searching for MapFile actions. {1}", new object[2]
						{
							featureDefinition.FeatureId,
							ex.ToString()
						}));
					}
				}
			}
			return m_mapFileDict;
		}
	}

	internal bool UpgradeBlockerError
	{
		get
		{
			foreach (SPContentDatabaseTestResult testResult in TestResults)
			{
				if (testResult.UpgradeBlocking)
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool TryGetDatabase(out SPContentDatabase retDatabase)
	{
		if (m_database == null)
		{
			if (m_dbServiceInstance == null)
			{
				Log.DebugTag(4485186u, string.Format(CultureInfo.InvariantCulture, "The database {0} cannot be accessed because the service instance is not known.", new object[1] { DatabaseName }));
				retDatabase = null;
				return false;
			}
			int nWarningSiteCount = 2147483646;
			int nMaximumSiteCount = int.MaxValue;
			SPContentDatabase sPContentDatabase = new SPContentDatabase(m_dbServiceInstance, DatabaseName, UserName, Password, nWarningSiteCount, nMaximumSiteCount, SPObjectStatus.Offline);
			sPContentDatabase.PromoteProperties();
			m_database = sPContentDatabase;
		}
		retDatabase = m_database;
		return true;
	}

	public SPContentDatabaseIntegrity(SPContentDatabase db)
		: this(db.WebApplication, db, standalone: true, SPManager.Instance.Log)
	{
	}

	internal SPContentDatabaseIntegrity(SPWebApplication app, SPContentDatabase db, bool standalone, SPLog log)
	{
		if (app == null || db == null || (!standalone && log == null))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid arguments"));
		}
		m_webApplication = app;
		m_session = db.SqlSession;
		m_name = db.Name;
		m_id = db.Id;
		m_standalone = standalone;
		m_log = log;
		m_lstTestResult = new List<SPContentDatabaseTestResult>();
		m_userName = db.Username;
		m_password = db.Password;
		m_dbServiceInstance = db.ServiceInstance;
		GetVersion();
	}

	internal SPContentDatabaseIntegrity(SPWebApplication app, SPDatabaseServiceInstance serviceInstance, string strDatabase, string strDatabaseUser, string strDatabasePassword, bool standalone, SPLog log)
		: this(app, serviceInstance, serviceInstance.NormalizedDataSource, strDatabase, strDatabaseUser, strDatabasePassword, standalone, log)
	{
	}

	internal SPContentDatabaseIntegrity(SPWebApplication app, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, bool standalone, SPLog log)
		: this(app, null, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, standalone, log)
	{
	}

	private SPContentDatabaseIntegrity(SPWebApplication app, SPDatabaseServiceInstance serviceInstance, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, bool standalone, SPLog log)
	{
		if (app == null || strDatabaseServer == null || strDatabase == null || (!standalone && log == null))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid arguments"));
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder
		{
			DataSource = strDatabaseServer,
			InitialCatalog = strDatabase
		};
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
		m_webApplication = app;
		m_session = SqlSession.GetSession(sqlConnectionStringBuilder.ToString());
		m_name = strDatabase;
		m_id = Guid.Empty;
		m_standalone = standalone;
		m_log = log;
		m_lstTestResult = new List<SPContentDatabaseTestResult>();
		m_userName = strDatabaseUser;
		m_password = strDatabasePassword;
		m_dbServiceInstance = serviceInstance;
		GetVersion();
	}

	private void GetVersion()
	{
		m_schemaVersion = SPDatabaseSequence.GetVersion(null, typeof(SPContentDatabaseSequence).GUID, SPConstant.MinSupportedSchemaVersion, SqlSession, null);
		m_storedProcSchemaVersion = SPDatabaseSequence.GetVersion(null, typeof(SPContentDatabaseSprocsSequence).GUID, SPConstant.MinSupportedSchemaVersion, SqlSession, null);
	}

	private int GetRowCount(string strTable)
	{
		int result = -1;
		string format = "SELECT @RowCount=COUNT(1) FROM [dbo].[{0}] WITH (NOLOCK)";
		using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Format(CultureInfo.InvariantCulture, format, new object[1] { strTable })))
		{
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RowCount", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlSession.ExecuteNonQuery(sqlCommand);
			if (sqlParameter.Value != null && sqlParameter.Value != DBNull.Value)
			{
				result = (int)sqlParameter.Value;
			}
		}
		return result;
	}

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
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string text = null;
				if (!sqlDataReader.IsDBNull(2))
				{
					text = sqlDataReader.GetString(2);
					list.Add(text);
				}
			}
		}
		foreach (string item in list)
		{
			int rowCount = GetRowCount(item);
			if (rowCount >= 0)
			{
				if (Log != null)
				{
					Log.WarningTag(2454088u, SPResource.GetString("DatabaseTableRowCount", item, rowCount));
				}
				TestResults.Add(new SPContentDatabaseTestResult("DatabaseStatistics", error: false, upgradeBlocking: false, SPResource.GetString("DatabaseTableRowCount", item, rowCount), null));
			}
			else
			{
				if (Log != null)
				{
					Log.WarningTag(2454089u, SPResource.GetString("DatabaseTableRowCountError", item));
				}
				TestResults.Add(new SPContentDatabaseTestResult("DatabaseStatistics", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseTableRowCountError", item), null));
			}
		}
	}

	public void Check(bool calledFromHealthRule)
	{
		Check(calledFromHealthRule, showLocation: false);
	}

	public void Check(bool calledFromHealthRule, bool showLocation)
	{
		SPContentDatabaseIntegrityCheckOptions sPContentDatabaseIntegrityCheckOptions = SPContentDatabaseIntegrityCheckOptions.None;
		if (calledFromHealthRule)
		{
			sPContentDatabaseIntegrityCheckOptions |= SPContentDatabaseIntegrityCheckOptions.CalledFromHealthRule;
		}
		if (showLocation)
		{
			sPContentDatabaseIntegrityCheckOptions |= SPContentDatabaseIntegrityCheckOptions.ShowLocation;
		}
		Check(sPContentDatabaseIntegrityCheckOptions);
	}

	public void Check(SPContentDatabaseIntegrityCheckOptions options)
	{
		if (Log != null)
		{
			Log.DebugTag(2454090u, string.Format(CultureInfo.InvariantCulture, "Checking data integrity in content database {0}.", new object[1] { DatabaseName }));
		}
		if (ValidateDatabase())
		{
			bool showLocation = SPContentDatabaseIntegrityCheckOptions.ShowLocation == (options & SPContentDatabaseIntegrityCheckOptions.ShowLocation);
			CheckMaxdopSetting();
			CheckMissingWebTemplates(showLocation);
			CheckMissingFeatures(showLocation);
			CheckSiteOrphans();
			CheckSetupFiles();
			if (SPContentDatabaseIntegrityCheckOptions.CalledFromBackend != (options & SPContentDatabaseIntegrityCheckOptions.CalledFromBackend))
			{
				CheckWebParts();
			}
			else
			{
				Log.InfoTag(39688404u, "Web Parts check is bypassed in content database integrity check");
			}
			CheckMasterPageVersions();
			CheckEventReceiverAssemblies();
			CheckAppOrphans();
			CheckDatabaseExtensions();
			if (Microsoft.SharePoint.Utilities.SPUtility.Block14ModeSite())
			{
				Check14ModeSite();
			}
			if (SPContentDatabaseIntegrityCheckOptions.CalledFromHealthRule != (options & SPContentDatabaseIntegrityCheckOptions.CalledFromHealthRule))
			{
				AssertValidMaxRowOrdinalInAudTable();
				CheckAuthenticationCompatibility(options);
			}
		}
	}

	internal void CheckSiteOrphans()
	{
		if (Log != null)
		{
			Log.DebugTag(4039172u, string.Format(CultureInfo.InvariantCulture, "Checking for site orphans in content database {0}.", new object[1] { DatabaseName }));
		}
		if (ValidateDatabase())
		{
			SPWebService contentService = SPWebService.ContentService;
			SPSiteMapDatabase sPSiteMapDatabase = null;
			if (contentService != null)
			{
				sPSiteMapDatabase = contentService.SiteMapDatabase;
			}
			if (StoredProcedureSchemaVersion < new Version("16.0.50.0") || (sPSiteMapDatabase != null && !sPSiteMapDatabase.SupportsNewTVFsForSiteOrphanCheck))
			{
				CheckOrphanedSitesOLD();
			}
			else
			{
				CheckOrphanedSites();
			}
		}
	}

	internal void RepairSiteOrphans(bool force, bool noRetention = false)
	{
		SPContentDatabase sPContentDatabase = SPFarm.Local.GetObject(DatabaseId) as SPContentDatabase;
		m_bRepairMode = true;
		if (sPContentDatabase == null)
		{
			Log.DebugTag(4060195u, string.Format(CultureInfo.InvariantCulture, "Unable to acquire SPContentDatabase for {0}.", new object[1] { DatabaseName }));
			return;
		}
		if (TestResults.Count == 0)
		{
			Log.DebugTag(4039173u, string.Format(CultureInfo.InvariantCulture, "No repair actions necessary for content database {0}. Force = {1}", new object[2]
			{
				DatabaseName,
				force.ToString(CultureInfo.InvariantCulture)
			}));
			return;
		}
		if (Log != null)
		{
			Log.DebugTag(4039174u, string.Format(CultureInfo.InvariantCulture, "Attempting to repair orphan sites in content database {0}. Force = {1}", new object[2]
			{
				DatabaseName,
				force.ToString(CultureInfo.InvariantCulture)
			}));
		}
		foreach (SPContentDatabaseTestResult testResult in TestResults)
		{
			SPContentDatabaseOrphanRemedyData remedyData = testResult.RemedyData;
			if (remedyData == null)
			{
				continue;
			}
			switch (remedyData.RemedyAction)
			{
			case SPContentDatabaseTestResultRemedy.AddToSiteMap:
				if (remedyData.OkToRemedy || force)
				{
					if (Log != null)
					{
						Log.DebugTag(4039175u, string.Format(CultureInfo.InvariantCulture, "Add missing site (Id = [{0}], Url = [{1}]), to the site map.", new object[2]
						{
							remedyData.SiteId.ToString(),
							remedyData.Path
						}));
					}
					try
					{
						sPContentDatabase.RestoreSiteMap(sPContentDatabase.WebApplication, resyncMode: true, remedyData.SiteId);
						testResult.Fixed = true;
					}
					catch (Exception ex2)
					{
						if (Log != null)
						{
							Log.ErrorTag(4039176u, string.Format(CultureInfo.InvariantCulture, "Exception while trying to restore site map entry. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[3]
							{
								remedyData.SiteId.ToString(),
								remedyData.Path,
								ex2.ToString()
							}));
						}
					}
				}
				else if (Log != null)
				{
					Log.DebugTag(4039177u, string.Format(CultureInfo.InvariantCulture, "Skipping adding missing site (Id = [{0}], Url = [{1}]), to the site map.", new object[2]
					{
						remedyData.SiteId.ToString(),
						remedyData.Path
					}));
				}
				break;
			case SPContentDatabaseTestResultRemedy.DeleteSite:
				if (remedyData.OkToRemedy || force)
				{
					if (!remedyData.ConfirmOrphanDeleteStatus(sPContentDatabase.Id, Log))
					{
						Log.DebugTag(6066387u, string.Format(CultureInfo.InvariantCulture, "Orphan delete aborted for site (Id = [{0}], Url = [{1}]).", new object[2]
						{
							remedyData.SiteId.ToString(),
							remedyData.Path
						}));
						break;
					}
					if (Log != null)
					{
						Log.DebugTag(4039178u, string.Format(CultureInfo.InvariantCulture, "Soft deleting orphan site (Id = [{0}], Url = [{1}]).", new object[2]
						{
							remedyData.SiteId.ToString(),
							remedyData.Path
						}));
					}
					try
					{
						int retentionPeriod = ((!noRetention) ? 14 : 0);
						SPDeletedSite.AddToSiteDeletionQueue(sPContentDatabase, remedyData.SiteId, retentionPeriod, bLogChange: true, bDeleteIsForMigration: true);
						testResult.Fixed = true;
					}
					catch (Exception ex)
					{
						if (Log != null)
						{
							Log.ErrorTag(4039179u, string.Format(CultureInfo.InvariantCulture, "Exception while trying to soft delete site. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[3]
							{
								remedyData.SiteId.ToString(),
								remedyData.Path,
								ex.ToString()
							}));
						}
					}
				}
				else if (Log != null)
				{
					Log.DebugTag(4039180u, string.Format(CultureInfo.InvariantCulture, "Skipping soft deleting orphan site (Id = [{0}], Url = [{1}]).", new object[2]
					{
						remedyData.SiteId.ToString(),
						remedyData.Path
					}));
				}
				break;
			}
		}
	}

	internal string GetResult()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPContentDatabaseTestResult testResult in TestResults)
		{
			if (m_bRepairMode)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "[{0}] {1} {2} - {3}", testResult.Category, testResult.Message, testResult.Remedy, testResult.Fixed ? SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphan_Fixed") : SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphan_NotFixed")));
			}
			else
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "[{0}] {1} {2}", new object[3] { testResult.Category, testResult.Message, testResult.Remedy }));
			}
		}
		return stringBuilder.ToString();
	}

	private bool ValidateDatabase()
	{
		string sqlstrCmd = "SELECT Version FROM Versions WHERE VersionId = '6333368D-85F0-4EF5-8241-5252B12B2E50'";
		string sqlstrCmd2 = "SELECT TOP 1 DirName, LeafName From Docs WITH (NOLOCK)";
		bool flag = true;
		int num = 0;
		while (flag && num < 3)
		{
			flag = false;
			try
			{
				using (SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd))
				{
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
					if (sqlDataReader.HasRows)
					{
						return true;
					}
				}
				using SqlCommand command2 = SPSqlCommandFactory.Make(sqlstrCmd2);
				using SqlDataReader sqlDataReader2 = SqlSession.ExecuteReader(command2);
				if (sqlDataReader2.HasRows)
				{
					return true;
				}
			}
			catch (SqlException ex)
			{
				flag = true;
				if (Log != null)
				{
					Log.InfoTag(2454091u, "SQL exception while validating content database schema: {0}", ex.ToString());
				}
			}
			num++;
		}
		if (SchemaVersion <= new Version("3.0.0.0"))
		{
			if (Log != null)
			{
				Log.WarningTag(2454092u, SPResource.GetString("DatabaseCorruptionTooOld", DatabaseName));
			}
			TestResults.Add(new SPContentDatabaseTestResult("DatabaseValidation", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionTooOld", DatabaseName), SPResource.GetString("DatabaseCorruptionTooOldRemedy", DatabaseName)));
		}
		else
		{
			if (Log != null)
			{
				Log.WarningTag(2454093u, SPResource.GetString("DatabaseCorruptionNotContentDatabase", DatabaseName));
			}
			TestResults.Add(new SPContentDatabaseTestResult("DatabaseValidation", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionNotContentDatabase", DatabaseName), null));
		}
		return false;
	}

	private void CheckAppOrphans()
	{
		if (SchemaVersion <= new Version("15.0.114.0"))
		{
			if (Log != null)
			{
				Log.DebugTag(2454094u, string.Format(CultureInfo.InvariantCulture, "Content database {0} is from an early version. App orphan validation does not exist in this database. Skip this check.", new object[1] { DatabaseName }));
			}
			return;
		}
		if (Log != null)
		{
			Log.DebugTag(2454095u, string.Format(CultureInfo.InvariantCulture, "Validating Apps in content database {0}.", new object[1] { DatabaseName }));
		}
		IList<Tuple<Guid, Guid>> list = null;
		try
		{
			list = SPApp.SuperuserDetectOrphans(SqlSession, DatabaseId);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2812)
			{
				if (Log != null)
				{
					Log.InfoTag(2454096u, string.Format(CultureInfo.InvariantCulture, "Content database {0} is missing a necessary stored procedure. App orphan validation does not exist in this database. Skip this check. {1}", new object[2]
					{
						DatabaseName,
						ex.ToString()
					}));
				}
				return;
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (Tuple<Guid, Guid> item in list)
		{
			if (Log != null)
			{
				Log.WarningTag(2454097u, SPResource.GetString("DatabaseCorruptionAppOrphan", item.Item2, DatabaseName, item.Item1));
				Log.WarningTag(2454098u, SPResource.GetString("DatabaseCorruptionAppOrphanRemedy", item.Item2, DatabaseName, item.Item1));
			}
			TestResults.Add(new SPContentDatabaseTestResult("OrphanApp", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionAppOrphan", item.Item2, DatabaseName, item.Item1), SPResource.GetString("DatabaseCorruptionAppOrphanRemedy", item.Item2, DatabaseName, item.Item1)));
		}
	}

	private void CheckDatabaseExtensions()
	{
		if (Log != null)
		{
			Log.DebugTag(3731534u, string.Format(CultureInfo.InvariantCulture, "Validating Extensions in content database {0}.", new object[1] { DatabaseName }));
		}
		if (!TryGetDatabase(out var retDatabase))
		{
			Log.DebugTag(4485187u, string.Format(CultureInfo.InvariantCulture, "Extensions in content database {0} will not be evaluated because the service instance could not be determined.", new object[1] { DatabaseName }));
		}
		else
		{
			SPContentDatabaseExtensionCollection databaseExtensions = retDatabase.DatabaseExtensions;
			List<SPContentDatabaseTestResult> collection = databaseExtensions.ValidateDatabaseExtensions(retDatabase, Log);
			TestResults.AddRange(collection);
		}
	}

	private void CheckEventReceiverAssemblies()
	{
		if (SchemaVersion <= new Version("3.0.0.0"))
		{
			if (Log != null)
			{
				Log.DebugTag(2454099u, string.Format(CultureInfo.InvariantCulture, "Content database {0} is from WSS v2. There is no event receiver registration table. Skip this check.", new object[1] { DatabaseName }));
			}
			return;
		}
		if (Log != null)
		{
			Log.DebugTag(2454100u, string.Format(CultureInfo.InvariantCulture, "Validating event receiver assemblies referenced in content database {0} that are installed.", new object[1] { DatabaseName }));
		}
		string text = "\r\n                SELECT DISTINCT Assembly From EventReceivers WITH (NOLOCK) WHERE Assembly IS NOT NULL AND DataLength(Assembly) > 0\r\n                ";
		string text2 = "\r\n                SELECT DISTINCT Assembly From EventReceivers WITH (NOLOCK) WHERE Assembly IS NOT NULL AND SolutionId IS NULL AND DataLength(Assembly) > 0\r\n                ";
		string sqlstrCmd = ((SchemaVersion >= new Version("4.0.22.0")) ? text2 : text);
		Regex regex = new Regex(",\\s*Version=(12|14|15)\\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		string replacement = ", Version=16.";
		using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			bool flag = false;
			string text3 = sqlDataReader.GetString(0);
			try
			{
				string value = "Microsoft.GroupBoard, Version=12.";
				if (text3.IndexOf(value, StringComparison.CurrentCultureIgnoreCase) == 0)
				{
					flag = true;
				}
				else if (Assembly.ReflectionOnlyLoad(text3) != null)
				{
					flag = true;
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			if (!flag && text3.IndexOf("71e9bce111e9429c", StringComparison.CurrentCultureIgnoreCase) >= 0)
			{
				try
				{
					string text4 = regex.Replace(text3, replacement);
					if (text4 != text3 && Assembly.ReflectionOnlyLoad(text4) != null)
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
				if (Log != null)
				{
					Log.WarningTag(2454101u, SPResource.GetString("DatabaseCorruptionMissingAssembly", text3, DatabaseName));
					Log.WarningTag(2454102u, SPResource.GetString("DatabaseCorruptionMissingAssemblyRemedy", DatabaseName));
				}
				TestResults.Add(new SPContentDatabaseTestResult("MissingAssembly", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingAssembly", text3, DatabaseName), SPResource.GetString("DatabaseCorruptionMissingAssemblyRemedy", DatabaseName)));
			}
		}
	}

	private void CheckSetupFiles()
	{
		if (Log != null)
		{
			Log.DebugTag(2454103u, string.Format(CultureInfo.InvariantCulture, "Validating front end files referenced in content database {0} that are installed.", new object[1] { DatabaseName }));
		}
		string text = "\r\n                SELECT SetupPath, 4 AS CompatLevel, COUNT(1) FROM AllDocs WITH (NOLOCK) WHERE SetupPath IS NOT NULL GROUP BY SetupPath ORDER BY SetupPath\r\n                ";
		string text2 = "\r\n                SELECT SetupPath, CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int) AS CompatLevel, COUNT(1) FROM AllDocs WITH (NOLOCK) INNER JOIN Sites AS S WITH (NOLOCK) ON AllDocs.SiteId = S.Id WHERE SetupPath IS NOT NULL GROUP BY SetupPath, CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int) ORDER BY SetupPath, CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)\r\n                ";
		string sqlstrCmd = ((SchemaVersion >= new Version("15.0.13.0")) ? text2 : text);
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template", 15);
		string genericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath4("Template");
		string genericSetupPath2 = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath3("Template");
		string genericSetupPath3 = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath2("Template");
		using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text3 = sqlDataReader.GetString(0);
			int num = sqlDataReader.GetInt32(1);
			int @int = sqlDataReader.GetInt32(2);
			if (num < 15)
			{
				num = 14;
			}
			string key = Microsoft.SharePoint.Utilities.SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)num).ToString(CultureInfo.InvariantCulture) + "\\Template\\" + text3;
			if (excludeFiles.ContainsKey(text3))
			{
				continue;
			}
			FileInfo fileInfo = new FileInfo(Path.Combine((num < 15) ? genericSetupPath : versionedGenericSetupPath, text3));
			if (fileInfo.Exists)
			{
				continue;
			}
			if (MapFileDictionary.ContainsKey(key))
			{
				fileInfo = new FileInfo(Path.Combine(Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPathBase(), MapFileDictionary[key]));
				if (fileInfo.Exists)
				{
					if (Log != null)
					{
						Log.InfoTag(2454104u, string.Format(CultureInfo.InvariantCulture, "File {0} is referenced {1} times in the database {2}, but exists only at {3}. Consider upgrading the feature/solution which contains this file to the latest version.", text3, @int, DatabaseName, MapFileDictionary[key]));
						Log.InfoTag(2454105u, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName));
					}
					continue;
				}
			}
			if (genericSetupPath != null)
			{
				fileInfo = new FileInfo(Path.Combine(genericSetupPath, text3));
				if (fileInfo.Exists)
				{
					if (excludeFilesIfIn14Path.ContainsKey(text3) || num < 15)
					{
						continue;
					}
					string key2 = "14\\Template\\" + text3;
					if (MapFileDictionary.ContainsKey(key2))
					{
						fileInfo = new FileInfo(Path.Combine(Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPathBase(), MapFileDictionary[key2]));
						if (fileInfo.Exists)
						{
							continue;
						}
					}
					if (Log != null)
					{
						Log.WarningTag(2454106u, SPResource.GetString("DatabaseCorruptionMissingSetupFile4", text3, @int, DatabaseName));
						Log.WarningTag(2454107u, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName));
					}
					TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingSetupFile4", text3, @int, DatabaseName), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName)));
					continue;
				}
			}
			if (genericSetupPath2 != null)
			{
				fileInfo = new FileInfo(Path.Combine(genericSetupPath2, text3));
				if (fileInfo.Exists)
				{
					if (Log != null)
					{
						Log.WarningTag(2454108u, SPResource.GetString("DatabaseCorruptionMissingSetupFile3", text3, @int, DatabaseName));
						Log.WarningTag(2454109u, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName));
					}
					TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingSetupFile3", text3, @int, DatabaseName), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName)));
					continue;
				}
			}
			if (genericSetupPath3 != null)
			{
				fileInfo = new FileInfo(Path.Combine(genericSetupPath3, text3));
				if (fileInfo.Exists)
				{
					if (Log != null)
					{
						Log.WarningTag(2454110u, SPResource.GetString("DatabaseCorruptionMissingSetupFile2", text3, @int, DatabaseName));
						Log.WarningTag(2454111u, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName));
					}
					TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingSetupFile2", text3, @int, DatabaseName), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName)));
					continue;
				}
			}
			if (Log != null)
			{
				Log.WarningTag(2454112u, SPResource.GetString("DatabaseCorruptionMissingSetupFile", text3, @int, DatabaseName));
				Log.WarningTag(2454113u, SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName));
			}
			TestResults.Add(new SPContentDatabaseTestResult("MissingSetupFile", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingSetupFile", text3, @int, DatabaseName), SPResource.GetString("DatabaseCorruptionMissingSetupFileRemedy", DatabaseName)));
		}
	}

	private void Check14ModeSite()
	{
		if (Log != null)
		{
			Log.DebugTag(8210377u, string.Format(CultureInfo.InvariantCulture, "Verifying that 14 mode sites do not exist in content database {0}.", new object[1] { DatabaseName }));
		}
		string sqlstrCmd = "\r\n                             SELECT COUNT(CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)) AS SiteCount FROM Sites AS S WITH (NOLOCK)\r\n                             Where CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int) = 4\r\n                             GROUP BY CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)\r\n                            ";
		using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			if (!sqlDataReader.IsDBNull(0))
			{
				int @int = sqlDataReader.GetInt32(0);
				Log.ErrorTag(8210378u, string.Format(CultureInfo.InvariantCulture, "{0} site(s) using SharePoint 2010 experience", new object[1] { @int }));
				Log.ErrorTag(8210379u, string.Format(CultureInfo.InvariantCulture, "Please upgrade sites using SharePoint 2010 experience in database {0} to SharePoint 2013 before proceeding.", new object[1] { DatabaseName }));
				TestResults.Add(new SPContentDatabaseTestResult("LegacySiteDetected", error: true, upgradeBlocking: true, SPResource.GetString("Check14ModeSiteFailureMessage", @int), SPResource.GetString("Check14ModeSiteFailureMessageRemedy", DatabaseName)));
			}
		}
	}

	private void CheckMasterPageVersions()
	{
		if (Log != null)
		{
			Log.DebugTag(2454114u, string.Format(CultureInfo.InvariantCulture, "Verifying that v3 sites do not exist in content database {0}.", new object[1] { DatabaseName }));
		}
		string sqlstrCmd = "\r\n                SELECT\r\n                    S.Id, '/' + W.FullUrl, S.HostHeader\r\n                FROM\r\n                    Webs AS W WITH (NOLOCK)\r\n                JOIN\r\n                    Sites AS S WITH (NOLOCK)\r\n                ON\r\n                    S.Id = W.SiteId\r\n                WHERE W.UIVersion = 3";
		using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(1);
			if (!sqlDataReader.IsDBNull(2))
			{
				text = ((text.Length <= 1) ? sqlDataReader.GetString(2) : (sqlDataReader.GetString(2) + text));
			}
			string message = SPResource.GetString("CheckUIVersionFailureMessage", text);
			TestResults.Add(new SPContentDatabaseTestResult("LegacyUIDetected", error: true, upgradeBlocking: false, message, SPResource.GetString("CheckUIVersionFailureMessageRemedy", text, DatabaseName)));
		}
	}

	private void CheckWebParts()
	{
		if (Log != null)
		{
			Log.DebugTag(2454115u, string.Format(CultureInfo.InvariantCulture, "Validating web parts referenced in content database {0} that are installed.", new object[1] { DatabaseName }));
		}
		string text = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), NULL, NULL FROM WebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL GROUP BY tp_WebPartTypeId\r\n                ";
		string text2 = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), NULL, NULL FROM AllWebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL GROUP BY tp_WebPartTypeId\r\n                ";
		string text3 = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), NULL, NULL FROM AllWebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL AND tp_SolutionId IS NULL GROUP BY tp_WebPartTypeId\r\n                ";
		string text4 = "\r\n                SELECT tp_WebPartTypeId, COUNT(1), tp_Assembly, tp_Class FROM AllWebParts WITH (NOLOCK) WHERE tp_WebPartTypeId IS NOT NULL AND tp_SolutionId IS NULL GROUP BY tp_WebPartTypeId, tp_Assembly, tp_Class\r\n                ";
		string sqlstrCmd = ((SchemaVersion >= new Version("4.0.103.0")) ? text4 : ((SchemaVersion >= new Version("4.0.22.0")) ? text3 : ((SchemaVersion >= new Version("4.0.3.0")) ? text2 : text)));
		SafeControls safeControls = new SafeControls(WebApplication, SPUrlZone.Default);
		using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			Guid guid = sqlDataReader.GetGuid(0);
			int @int = sqlDataReader.GetInt32(1);
			string text5 = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
			string text6 = (sqlDataReader.IsDBNull(3) ? null : sqlDataReader.GetString(3));
			Type type = null;
			if (!WebPartTypeInfo.TryGetWellKnownTypeId(guid, out type) && safeControls.InitializationSucceeded)
			{
				type = safeControls.GetTypeFromGuid(isAppWeb: false, guid, Guid.Empty, null, text5, text6, throwIfNotSafe: false);
			}
			if (type == null)
			{
				string text7 = ((text5 == null && text6 == null) ? SPResource.GetString("DatabaseCorruptionMissingWebPart", guid, @int, DatabaseName) : SPResource.GetString("DatabaseCorruptionMissingWebPartExtra", guid, @int, text5, text6, DatabaseName));
				if (Log != null)
				{
					Log.WarningTag(2454144u, text7);
					Log.WarningTag(2454145u, SPResource.GetString("DatabaseCorruptionMissingWebPartRemedy", DatabaseName));
				}
				TestResults.Add(new SPContentDatabaseTestResult("MissingWebPart", error: true, upgradeBlocking: false, text7, SPResource.GetString("DatabaseCorruptionMissingWebPartRemedy", DatabaseName)));
			}
			else if (Log != null)
			{
				Log.DebugTag(2454146u, string.Format(CultureInfo.InvariantCulture, "Web Part Type Id [{0}], referenced [{1}] times in the data, is mapped to [{2}]", new object[3] { guid, @int, type }));
			}
		}
	}

	private void CheckMissingFeatures(bool showLocation)
	{
		if (SchemaVersion < new Version("3.0.50.0"))
		{
			return;
		}
		SPFarm local = SPFarm.Local;
		Dictionary<Guid, FeatureReference> dictionary = new Dictionary<Guid, FeatureReference>();
		Dictionary<Guid, FeatureReference> dictionary2 = new Dictionary<Guid, FeatureReference>();
		if (local == null)
		{
			if (Log != null)
			{
				Log.DebugTag(2454147u, string.Format(CultureInfo.InvariantCulture, "Skip checking for missing features because the server does not appear to be attached to a farm."));
			}
			return;
		}
		if (Log != null)
		{
			Log.DebugTag(2454148u, string.Format(CultureInfo.InvariantCulture, "Looking for features referenced in content database {0} that are not currently installed.", new object[1] { DatabaseName }));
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
		string text8 = "\r\n                SELECT DISTINCT\r\n                    F.FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName,\r\n                    CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)" + text + "\r\n                FROM\r\n                    Features AS F WITH (NOLOCK)\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    F.SiteId = FT.SiteId AND\r\n                    F.FeatureId = FT.FeatureId\r\n                JOIN\r\n                    Sites AS S\r\n                ON\r\n                    F.SiteId = S.Id" + text3 + "\r\n                WHERE\r\n                    F.FeatureId IS NOT NULL AND F.SolutionId IS NULL\r\n\r\n                UNION\r\n\r\n                SELECT DISTINCT\r\n                    AL.tp_FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName,\r\n                    CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)" + text4 + "\r\n                FROM\r\n                    AllLists AS AL WITH (NOLOCK)\r\n                LEFT OUTER JOIN\r\n                    Features AS F\r\n                ON\r\n                    F.SiteId = AL.tp_SiteId AND F.FeatureId = AL.tp_FeatureId\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    AL.tp_SiteId = FT.SiteId AND\r\n                    AL.tp_FeatureId = FT.FeatureId\r\n                JOIN\r\n                    Sites as S\r\n                ON\r\n                    AL.tp_SiteId = S.Id" + text5 + "\r\n                WHERE\r\n                    tp_FeatureId IS NOT NULL AND F.SolutionId IS NULL AND F.FeatureId IS NULL\r\n\r\n\r\n                ORDER BY FID\r\n                ";
		string text9 = "\r\n                SELECT DISTINCT\r\n                    F.FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName, 4" + text + "\r\n                FROM\r\n                    Features AS F WITH (NOLOCK)\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    F.FeatureId = FT.FeatureId" + text2 + "\r\n                WHERE\r\n                    F.FeatureId IS NOT NULL AND F.SolutionId IS NULL\r\n\r\n                UNION\r\n\r\n                SELECT DISTINCT\r\n                    AL.tp_FeatureId AS FID, FT.FeatureTitle, FT.FeatureDescription, FT.FolderName, 4" + text6 + "\r\n                FROM\r\n                    AllLists AS AL WITH (NOLOCK)\r\n                JOIN\r\n                    Webs AS W WITH (NOLOCK)\r\n                ON\r\n                    W.Id = AL.tp_WebId\r\n                LEFT OUTER JOIN\r\n                    Features AS F WITH (NOLOCK)\r\n                ON\r\n                    F.SiteId = W.SiteId AND F.FeatureId = AL.tp_FeatureId\r\n                LEFT OUTER JOIN\r\n                    FeatureTracking AS FT WITH (NOLOCK)\r\n                ON\r\n                    AL.tp_FeatureId = FT.FeatureId" + text7 + "\r\n                WHERE\r\n                    tp_FeatureId IS NOT NULL AND F.SolutionId IS NULL AND F.FeatureId IS NULL\r\n\r\n                ORDER BY FID\r\n                ";
		string text10 = "\r\n                SELECT DISTINCT FeatureId, NULL, NULL, NULL, 4, NULL, NULL, NULL FROM Features WITH (NOLOCK) WHERE FeatureId IS NOT NULL\r\n                UNION\r\n                SELECT DISTINCT tp_FeatureId, NULL, NULL, NULL, 4, NULL, NULL, NULL From AllLists WITH (NOLOCK) WHERE tp_FeatureId IS NOT NULL\r\n                ";
		string sqlstrCmd = ((SchemaVersion >= new Version("15.0.13.0")) ? text8 : ((SchemaVersion >= new Version("4.0.128.0")) ? text9 : text10));
		using (SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd))
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				string name = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
				string description = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
				string folder = (sqlDataReader.IsDBNull(3) ? null : sqlDataReader.GetString(3));
				int @int = sqlDataReader.GetInt32(4);
				Dictionary<Guid, FeatureReference> dictionary3 = ((@int == 15) ? dictionary2 : dictionary);
				if (!dictionary3.ContainsKey(guid))
				{
					dictionary3[guid] = new FeatureReference(guid, name, description, folder);
				}
				if (showLocation)
				{
					Guid siteId = (sqlDataReader.IsDBNull(5) ? Guid.Empty : sqlDataReader.GetGuid(5));
					Guid webId = (sqlDataReader.IsDBNull(6) ? Guid.Empty : sqlDataReader.GetGuid(6));
					string path = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
					dictionary3[guid].AddLocation(new SPTestResultLocation(siteId, webId, path));
				}
			}
		}
		CheckFeatureAtCompatibilityLevel(dictionary2, 15);
		CheckFeatureAtCompatibilityLevel(dictionary, 14);
	}

	private void CheckFeatureAtCompatibilityLevel(Dictionary<Guid, FeatureReference> dictFeatureReference, int compatibilityLevel)
	{
		SPFarm local = SPFarm.Local;
		foreach (KeyValuePair<Guid, FeatureReference> item in dictFeatureReference)
		{
			Guid key = item.Key;
			FeatureReference value = item.Value;
			if (!(local.FeatureDefinitions[key, compatibilityLevel] == null))
			{
				continue;
			}
			if (SPManager.Instance.FeatureUpgradeConfiguration.FeatureToBeDeprecated(key))
			{
				if (Log != null)
				{
					Log.DebugTag(2454149u, string.Format(CultureInfo.InvariantCulture, "Found a missing feature {0}. But it will be deprecated during upgrade.", new object[1] { key }));
				}
			}
			else if ((!(key == Guid.Parse("c85e5759-f323-4efb-b548-443d2216efb5")) || compatibilityLevel != 14) && !(key == Guid.Parse("d70044a4-9f71-4a3f-9998-e7238c11ce1a")))
			{
				if (Log != null)
				{
					Log.ErrorTag(2454151u, SPResource.GetString("DatabaseCorruptionMissingFeatureRemedy", value, DatabaseName));
				}
				TestResults.Add(new SPContentDatabaseTestResult("MissingFeature", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingFeature", DatabaseName, value), SPResource.GetString("DatabaseCorruptionMissingFeatureRemedy", value, DatabaseName), value.Locations));
			}
		}
	}

	private SiteTemplateReference FindSiteTemplateReference(List<SiteTemplateReference> listSiteTemplateRef, int cl, int lcid, int id)
	{
		foreach (SiteTemplateReference item in listSiteTemplateRef)
		{
			if (item.m_cl == cl && item.m_lcid == lcid && item.m_id == id)
			{
				return item;
			}
		}
		return null;
	}

	private List<SiteTemplateReference> GenerateSiteTemplateDict()
	{
		List<SiteTemplateReference> list = new List<SiteTemplateReference>();
		int[] array = new int[2] { 14, 15 };
		int[] array2 = array;
		foreach (int num in array2)
		{
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(num);
			foreach (SPLanguage item2 in globalInstalledLanguages)
			{
				SPWebTemplateCollection sPWebTemplateCollection = null;
				try
				{
					if (Log != null)
					{
						Log.DebugTag(2454152u, string.Format(CultureInfo.InvariantCulture, "Retrieving site definition for language {0}...", new object[1] { item2.LCID }));
					}
					using SPRequest sPRequest = SPFarm.RequestNoAuth;
					string webTemplates = sPRequest.GetWebTemplates((uint)item2.LCID, num);
					sPWebTemplateCollection = new SPWebTemplateCollection(webTemplates, (uint)item2.LCID);
				}
				catch (SPException exception)
				{
					if (Log != null)
					{
						Log.WarningTag(2454153u, string.Format(CultureInfo.InvariantCulture, "Could not GetWebTemplates for LCID {0}.", new object[1] { item2.LCID }), exception);
					}
					continue;
				}
				foreach (SPWebTemplate item3 in sPWebTemplateCollection)
				{
					if (item3.ID != 0)
					{
						int lcid = item2.LCID;
						if (SPWebTemplate.LanguageReplacementMapping.ContainsKey(item2.LCID))
						{
							lcid = SPWebTemplate.LanguageReplacementMapping[item2.LCID];
						}
						SiteTemplateReference item = new SiteTemplateReference(num, item3.ID, lcid);
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private void CheckMissingWebTemplates(bool showLocation)
	{
		SPFarm local = SPFarm.Local;
		Dictionary<SiteTemplateReference, List<SPTestResultLocation>> dictionary = new Dictionary<SiteTemplateReference, List<SPTestResultLocation>>();
		Dictionary<int, Dictionary<int, List<SPTestResultLocation>>> dictionary2 = new Dictionary<int, Dictionary<int, List<SPTestResultLocation>>>();
		dictionary2[14] = new Dictionary<int, List<SPTestResultLocation>>();
		dictionary2[15] = new Dictionary<int, List<SPTestResultLocation>>();
		if (local == null)
		{
			if (Log != null)
			{
				Log.DebugTag(2454154u, string.Format(CultureInfo.InvariantCulture, "Skip checking for missing site definitions because the server does not appear to be attached to a farm."));
			}
			return;
		}
		if (Log != null)
		{
			Log.DebugTag(2454155u, string.Format(CultureInfo.InvariantCulture, "Looking for site definitions referenced in content database {0} that are not currently installed.", new object[1] { DatabaseName }));
		}
		List<SiteTemplateReference> listSiteTemplateRef = GenerateSiteTemplateDict();
		string sqlstrCmd;
		if (!(SchemaVersion >= new Version("15.0.13.0")))
		{
			sqlstrCmd = ((!showLocation) ? "SELECT Language, WebTemplate, 4 AS CompatLevel, COUNT(1) FROM Webs WITH (NOLOCK) GROUP BY Language, WebTemplate" : "\r\n                    SELECT Language, WebTemplate, 4 AS CompatLevel, SiteId, W.Id, COALESCE(S.HostHeader + '/',N'/')+W.FullUrl\r\n                    FROM Webs AS W WITH (NOLOCK) JOIN Sites AS S WITH (NOLOCK)\r\n                    ON W.SiteId = S.Id\r\n                    ORDER BY Language, WebTemplate, CompatLevel");
		}
		else
		{
			string text = "CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX('.', S.PlatformVersion)) as int)";
			sqlstrCmd = ((!showLocation) ? ("SELECT Language, WebTemplate, " + text + " AS CompatLevel, COUNT(1) FROM Webs AS W WITH (NOLOCK) JOIN Sites AS S WITH (NOLOCK) ON W.SiteId = S.Id GROUP BY Language, WebTemplate, " + text) : ("\r\n                    SELECT Language, WebTemplate, " + text + " AS CompatLevel, SiteId, W.Id,  COALESCE(S.HostHeader + '/',N'/')+W.FullUrl\r\n                    FROM Webs AS W WITH (NOLOCK) JOIN Sites AS S WITH (NOLOCK)\r\n                    ON W.SiteId = S.Id\r\n                    ORDER BY Language, WebTemplate, " + text));
		}
		using (SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd))
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				Guid guid = Guid.Empty;
				Guid webId = Guid.Empty;
				string path = null;
				int num = sqlDataReader.GetInt32(0);
				int @int = sqlDataReader.GetInt32(1);
				int num2 = sqlDataReader.GetInt32(2);
				if (num2 < 15)
				{
					num2 = 14;
				}
				if (@int == 0)
				{
					continue;
				}
				if (SPWebTemplate.LanguageReplacementMapping.ContainsKey(num))
				{
					num = SPWebTemplate.LanguageReplacementMapping[num];
				}
				SiteTemplateReference siteTemplateReference = FindSiteTemplateReference(listSiteTemplateRef, num2, num, @int);
				if (siteTemplateReference != null)
				{
					continue;
				}
				if (showLocation)
				{
					guid = sqlDataReader.GetGuid(3);
					webId = sqlDataReader.GetGuid(4);
					path = sqlDataReader.GetString(5);
					SiteTemplateReference key = new SiteTemplateReference(num2, @int, num);
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new List<SPTestResultLocation>();
					}
					dictionary[key].Add(new SPTestResultLocation(guid, webId, path));
				}
				else
				{
					int int2 = sqlDataReader.GetInt32(3);
					if (Log != null)
					{
						Log.ErrorTag(2454156u, string.Format(CultureInfo.InvariantCulture, "Found {0} web(s) using missing web template {1} (lcid: {2}) with compatibility level {4} in ContentDatabase {3}.", int2, @int, SPWebTemplate.LanguageReplacementMapping.ContainsKey(num) ? SPWebTemplate.LanguageReplacementMapping[num] : num, DatabaseName, num2));
						Log.ErrorTag(2454157u, SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", @int, DatabaseName, num2));
					}
					TestResults.Add(new SPContentDatabaseTestResult("MissingSiteDefinition", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingSiteDefinition15", int2, DatabaseName, @int, num, num2), SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", @int, DatabaseName, num2)));
				}
				if (!dictionary2.ContainsKey(num2))
				{
					if (Log != null)
					{
						Log.ErrorTag(2454158u, string.Format(CultureInfo.InvariantCulture, "Unexpected compatibility level {0} found for site definition.", new object[1] { num2 }));
					}
					dictionary2[num2] = new Dictionary<int, List<SPTestResultLocation>>();
				}
				if (!dictionary2[num2].ContainsKey(num))
				{
					dictionary2[num2][num] = new List<SPTestResultLocation>();
				}
				if (guid != Guid.Empty)
				{
					dictionary2[num2][num].Add(new SPTestResultLocation(guid, webId, path));
				}
			}
		}
		if (showLocation)
		{
			foreach (KeyValuePair<SiteTemplateReference, List<SPTestResultLocation>> item in dictionary)
			{
				SiteTemplateReference key2 = item.Key;
				List<SPTestResultLocation> value = item.Value;
				int count = value.Count;
				if (Log != null)
				{
					Log.ErrorTag(2454159u, string.Format(CultureInfo.InvariantCulture, "Found {0} web(s) using missing web template {1} (lcid: {2}) with compatibility level {4} in ContentDatabase {3}.", count, key2.m_id, key2.m_lcid, DatabaseName, key2.m_cl));
					Log.ErrorTag(2454160u, SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", key2.m_id, DatabaseName, key2.m_cl));
				}
				TestResults.Add(new SPContentDatabaseTestResult("MissingSiteDefinition", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingSiteDefinition15", count, DatabaseName, key2.m_id, key2.m_lcid, key2.m_cl), SPResource.GetString("DatabaseCorruptionMissingSiteDefinitionRemedy15", key2.m_id, DatabaseName, key2.m_cl), value));
			}
		}
		int lCID = SPAdministrationServiceUtilities.ServerCulture.LCID;
		foreach (KeyValuePair<int, Dictionary<int, List<SPTestResultLocation>>> item2 in dictionary2)
		{
			List<int> list = SPAdministrationServiceUtilities.LanguagePackInstalled(item2.Key);
			foreach (KeyValuePair<int, List<SPTestResultLocation>> item3 in item2.Value)
			{
				int key3 = item3.Key;
				List<SPTestResultLocation> list2 = item3.Value;
				if (list2.Count == 0)
				{
					list2 = null;
				}
				if (key3 != lCID && !list.Contains(key3))
				{
					TestResults.Add(new SPContentDatabaseTestResult("MissingLanguagePack", error: true, upgradeBlocking: false, SPResource.GetString("DatabaseCorruptionMissingLanguagePack", key3, new CultureInfo(key3).DisplayName), null, list2));
				}
			}
		}
	}

	private void CheckOrphanedSites()
	{
		string sqlstrCmd = "\r\nCREATE TABLE #ContentSites (\r\n    Id uniqueidentifier PRIMARY KEY,\r\n    Path nvarchar(128) COLLATE Latin1_General_CI_AS_KS_WS null,\r\n    IsHostHeaderSite bit,\r\n    DateRowAdded datetime NOT NULL)\r\n";
		string format = "\r\nINSERT INTO #ContentSites VALUES ({0}, {1}, {2}, {3})\r\n";
		string text = "\r\n    /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n    SELECT\r\n        CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE())\r\n    FROM\r\n    #ContentSites AS CS\r\n    OUTER APPLY\r\n        TVF_SiteMap_NoLock_Id_Visible(CS.Id) AS S\r\n    WHERE\r\n        S.Id IS NULL OR\r\n        S.Path != CS.Path\r\n    OPTION (FORCE ORDER)\r\n    \r\n    /* db contains a site id that appears in the site map that is associated with a different database. */\r\n    SELECT\r\n        CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE())\r\n    FROM\r\n    #ContentSites AS CS\r\n    CROSS APPLY\r\n        TVF_SiteMap_NoLock_Id_Visible(CS.Id) AS S\r\n    CROSS APPLY\r\n        TVF_DatabaseRegistration_NoLock_DatabaseId_FarmId(S.DatabaseId, @FarmId) AS DR\r\n    WHERE\r\n        S.DatabaseId <> @DatabaseId\r\n    OPTION (FORCE ORDER)\r\n    \r\n    /* db contains a site url that is already used by a different site in the same web application */\r\n    SELECT\r\n        CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE())\r\n    FROM\r\n    #ContentSites AS CS\r\n    CROSS APPLY\r\n        TVF_SiteMap_NoLock_Path(CS.Path) AS S\r\n    CROSS APPLY\r\n        TVF_DatabaseRegistration_NoLock_PK(S.DatabaseId, @FarmId, @ApplicationId) AS DR\r\n    WHERE\r\n        S.DeleteTransactionId = 0x AND\r\n        S.Id <> CS.Id\r\n    OPTION (FORCE ORDER)\r\n    ";
		SPFarm local = SPFarm.Local;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 500;
		if (local == null)
		{
			if (Log != null)
			{
				Log.DebugTag(2454161u, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the server does not appear to be attached to a farm."));
			}
			return;
		}
		if (WebApplication == null)
		{
			if (Log != null)
			{
				Log.ErrorTag(2454162u, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the database does not belong to any web application. This should not happen."));
			}
			return;
		}
		SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
		using PersistentSqlSession persistentSqlSession = internalSiteMapProviderDatabase.CreatePersistentSqlSession();
		if (Log != null)
		{
			Log.DebugTag(2454163u, string.Format(CultureInfo.InvariantCulture, "Creating #ContentSite Table in database {0}.", new object[1] { internalSiteMapProviderDatabase.Name }));
		}
		using (SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd))
		{
			persistentSqlSession.ExecuteNonQuery(command);
		}
		if (Log != null)
		{
			Log.DebugTag(2454164u, string.Format(CultureInfo.InvariantCulture, "Populating #ContentSite Table in database {0}.", new object[1] { internalSiteMapProviderDatabase.Name }));
		}
		using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Empty))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumSitesForOrphanCheck();
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				num++;
				num3++;
				Guid guid = sqlDataReader.GetGuid(0);
				string text2 = sqlDataReader.GetString(1);
				bool flag = false;
				DateTime dateTime = (DateTime)SqlDateTime.MinValue;
				if (!sqlDataReader.IsDBNull(2))
				{
					flag = true;
					text2 = ((text2.Length <= 1) ? sqlDataReader.GetString(2) : (sqlDataReader.GetString(2) + text2));
				}
				if (!sqlDataReader.IsDBNull(3))
				{
					dateTime = sqlDataReader.GetDateTime(3);
				}
				string text3 = string.Format(CultureInfo.InvariantCulture, "@Id_{0}", new object[1] { num3 });
				string text4 = string.Format(CultureInfo.InvariantCulture, "@Path_{0}", new object[1] { num3 });
				string text5 = string.Format(CultureInfo.InvariantCulture, "@IsHostHeader_{0}", new object[1] { num3 });
				string text6 = string.Format(CultureInfo.InvariantCulture, "@DateRowAdded_{0}", new object[1] { num3 });
				sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, format, text3, text4, text5, text6);
				sqlCommand.Parameters.AddWithValue(text3, guid);
				sqlCommand.Parameters.AddWithValue(text4, text2);
				sqlCommand.Parameters.AddWithValue(text5, flag);
				sqlCommand.Parameters.AddWithValue(text6, dateTime);
				if (num3 == num4)
				{
					persistentSqlSession.ExecuteNonQuery(sqlCommand);
					sqlCommand.CommandText = string.Empty;
					sqlCommand.Parameters.Clear();
					num3 = 0;
					num2++;
				}
			}
			if (num3 > 0)
			{
				persistentSqlSession.ExecuteNonQuery(sqlCommand);
				sqlCommand.CommandText = string.Empty;
				sqlCommand.Parameters.Clear();
				num3 = 0;
				num2++;
			}
		}
		if (Log != null)
		{
			Log.DebugTag(2454165u, string.Format(CultureInfo.InvariantCulture, "[{0}] sites data populated in [{1}] batches", new object[2] { num, num2 }));
		}
		using (SqlCommand command2 = SPSqlCommandFactory.Make("SELECT COUNT(1) FROM #ContentSites"))
		{
			using SqlDataReader sqlDataReader2 = persistentSqlSession.ExecuteReader(command2);
			sqlDataReader2.Read();
			int @int = sqlDataReader2.GetInt32(0);
			if (Log != null)
			{
				Log.DebugTag(2454166u, string.Format(CultureInfo.InvariantCulture, "Found [{0}] rows in #ContentSites Table.", new object[1] { @int }));
			}
			if (@int != num && Log != null)
			{
				Log.ErrorTag(2454167u, string.Format(CultureInfo.InvariantCulture, "The expected number is [{0}].", new object[1] { num }));
			}
		}
		if (Log != null)
		{
			Log.DebugTag(2454168u, string.Format(CultureInfo.InvariantCulture, "Detecting orphan sites in content database {0}.", new object[1] { DatabaseName }));
		}
		string sqlstrCmd2 = ((!(local.ConfigurationDatabase.SiteLookupProvider is SPSiteMapDatabaseSiteLookupProvider)) ? "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK,INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_ApplicationId_Path) ON\r\n                    S.Path = CS.Path AND S.ApplicationId = @ApplicationId AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                " : text);
		using SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(sqlstrCmd2);
		sqlCommand2.Parameters.AddWithValue("@DatabaseId", DatabaseId);
		sqlCommand2.Parameters.AddWithValue("@ApplicationId", WebApplication.Id);
		sqlCommand2.Parameters.AddWithValue("@FarmId", SPFarm.Local.Id);
		using SqlDataReader sqlDataReader3 = persistentSqlSession.ExecuteReader(sqlCommand2);
		if (DatabaseId != Guid.Empty)
		{
			while (sqlDataReader3.Read())
			{
				Guid guid2 = sqlDataReader3.GetGuid(0);
				string text7 = sqlDataReader3.GetString(1);
				if (Log != null)
				{
					Log.ErrorTag(2454169u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", DatabaseName, guid2.ToString(), text7));
					Log.WarningTag(2454170u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
				}
				SPContentDatabaseTestResult sPContentDatabaseTestResult = new SPContentDatabaseTestResult("SiteOrphan", error: true, upgradeBlocking: false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", DatabaseName, guid2.ToString(), text7), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
				SPContentDatabaseOrphanRemedyData sPContentDatabaseOrphanRemedyData = new SPContentDatabaseOrphanRemedyData();
				sPContentDatabaseOrphanRemedyData.DatabaseId = DatabaseId;
				sPContentDatabaseOrphanRemedyData.SiteId = guid2;
				sPContentDatabaseOrphanRemedyData.Path = text7;
				sPContentDatabaseOrphanRemedyData.HoursSinceRowAdded = sqlDataReader3.GetInt32(2);
				sPContentDatabaseOrphanRemedyData.RemedyAction = SPContentDatabaseTestResultRemedy.AddToSiteMap;
				sPContentDatabaseTestResult.RemedyData = sPContentDatabaseOrphanRemedyData;
				TestResults.Add(sPContentDatabaseTestResult);
			}
		}
		sqlDataReader3.NextResult();
		while (sqlDataReader3.Read())
		{
			Guid guid2 = sqlDataReader3.GetGuid(0);
			string text7 = sqlDataReader3.GetString(1);
			Guid guid3 = sqlDataReader3.GetGuid(2);
			string text8 = sqlDataReader3.GetString(3);
			if (Log != null)
			{
				Log.ErrorTag(2454171u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", DatabaseName, guid2.ToString(), text7, guid3.ToString(), text8));
				Log.WarningTag(2454172u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			}
			SPContentDatabaseTestResult sPContentDatabaseTestResult2 = new SPContentDatabaseTestResult("SiteOrphan", error: true, upgradeBlocking: false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", DatabaseName, guid2.ToString(), text7, guid3.ToString(), text8), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			SPContentDatabaseOrphanRemedyData sPContentDatabaseOrphanRemedyData2 = new SPContentDatabaseOrphanRemedyData();
			sPContentDatabaseOrphanRemedyData2.DatabaseId = guid3;
			sPContentDatabaseOrphanRemedyData2.SiteId = guid2;
			sPContentDatabaseOrphanRemedyData2.Path = text7;
			sPContentDatabaseOrphanRemedyData2.SiteIdOther = guid2;
			sPContentDatabaseOrphanRemedyData2.HoursSinceRowAdded = sqlDataReader3.GetInt32(4);
			sPContentDatabaseOrphanRemedyData2.RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite;
			sPContentDatabaseTestResult2.RemedyData = sPContentDatabaseOrphanRemedyData2;
			TestResults.Add(sPContentDatabaseTestResult2);
		}
		sqlDataReader3.NextResult();
		while (sqlDataReader3.Read())
		{
			Guid guid2 = sqlDataReader3.GetGuid(0);
			string text7 = sqlDataReader3.GetString(1);
			Guid guid3 = sqlDataReader3.GetGuid(2);
			string text8 = sqlDataReader3.GetString(3);
			if (Log != null)
			{
				Log.ErrorTag(2454173u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", DatabaseName, guid2.ToString(), text7, guid3.ToString(), text8));
				Log.WarningTag(2454174u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			}
			SPContentDatabaseTestResult sPContentDatabaseTestResult3 = new SPContentDatabaseTestResult("SiteOrphan", error: true, upgradeBlocking: false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", DatabaseName, guid2.ToString(), text7, guid3.ToString(), text8), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			SPContentDatabaseOrphanRemedyData sPContentDatabaseOrphanRemedyData3 = new SPContentDatabaseOrphanRemedyData();
			sPContentDatabaseOrphanRemedyData3.DatabaseId = guid3;
			sPContentDatabaseOrphanRemedyData3.SiteId = guid2;
			sPContentDatabaseOrphanRemedyData3.Path = text7;
			sPContentDatabaseOrphanRemedyData3.SiteIdOther = sqlDataReader3.GetGuid(4);
			sPContentDatabaseOrphanRemedyData3.HoursSinceRowAdded = sqlDataReader3.GetInt32(5);
			sPContentDatabaseOrphanRemedyData3.RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite;
			sPContentDatabaseTestResult3.RemedyData = sPContentDatabaseOrphanRemedyData3;
			TestResults.Add(sPContentDatabaseTestResult3);
		}
	}

	private void CheckOrphanedSitesOLD()
	{
		string text = "\r\n                SELECT\r\n                    S.Id, '/' + W.FullUrl, S.HostHeader, S.LastContentChange\r\n                FROM\r\n                    Webs AS W WITH (NOLOCK)\r\n                JOIN\r\n                    Sites AS S WITH (NOLOCK)\r\n                ON\r\n                    S.Id = W.SiteId AND W.ParentWebId IS NULL\r\n                ";
		string text2 = "\r\n                SELECT\r\n                    S.Id, '/' + W.FullUrl, S.HostHeader, S.DateRowAdded\r\n                FROM\r\n                    Webs AS W WITH (NOLOCK)\r\n                JOIN\r\n                    AllSites AS S WITH (NOLOCK)\r\n                ON\r\n                    S.Id = W.SiteId AND W.ParentWebId IS NULL\r\n                WHERE\r\n                    S.Deleted = CONVERT(bit, 0)\r\n                ";
		string sqlstrCmd = "\r\n                CREATE TABLE #ContentSites (\r\n                    Id uniqueidentifier PRIMARY KEY,\r\n                    Path nvarchar(128) COLLATE Latin1_General_CI_AS_KS_WS null,\r\n                    IsHostHeaderSite bit,\r\n                    DateRowAdded datetime NOT NULL)\r\n                ";
		string format = "\r\n                INSERT INTO #ContentSites VALUES ({0}, {1}, {2}, {3})\r\n                ";
		string text3 = "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN DatabaseRegistration AS DR WITH (NOLOCK, FORCESEEK, INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId) ON\r\n                    S.DatabaseId = DR.DatabaseId\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId AND\r\n                    DR.FarmId = @FarmId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, CAST(S.DatabaseId AS nvarchar(40)) AS Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_DatabaseId_Path) ON S.Path = CS.Path\r\n                INNER JOIN DatabaseRegistration AS DR WITH (NOLOCK, FORCESEEK, INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId) ON\r\n                    S.DatabaseId = DR.DatabaseId AND DR.FarmId = @FarmId AND DR.ApplicationId = @ApplicationId\r\n                WHERE\r\n                    S.DeleteTransactionId = 0x AND\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                ";
		SPFarm local = SPFarm.Local;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 500;
		if (local == null)
		{
			if (Log != null)
			{
				Log.DebugTag(6345439u, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the server does not appear to be attached to a farm."));
			}
			return;
		}
		if (WebApplication == null)
		{
			if (Log != null)
			{
				Log.ErrorTag(6345440u, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the database does not belong to any web application. This should not happen."));
			}
			return;
		}
		SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
		using PersistentSqlSession persistentSqlSession = internalSiteMapProviderDatabase.CreatePersistentSqlSession();
		if (Log != null)
		{
			Log.DebugTag(6345441u, string.Format(CultureInfo.InvariantCulture, "Creating #ContentSite Table in database {0}.", new object[1] { internalSiteMapProviderDatabase.Name }));
		}
		using (SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd))
		{
			persistentSqlSession.ExecuteNonQuery(command);
		}
		if (Log != null)
		{
			Log.DebugTag(6345442u, string.Format(CultureInfo.InvariantCulture, "Populating #ContentSite Table in database {0}.", new object[1] { internalSiteMapProviderDatabase.Name }));
		}
		string sqlstrCmd2 = ((!(SchemaVersion >= new Version("16.0.14.0"))) ? text : text2);
		using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Empty))
		{
			using SqlCommand command2 = SPSqlCommandFactory.Make(sqlstrCmd2);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command2);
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
					text4 = ((text4.Length <= 1) ? sqlDataReader.GetString(2) : (sqlDataReader.GetString(2) + text4));
				}
				if (!sqlDataReader.IsDBNull(3))
				{
					dateTime = sqlDataReader.GetDateTime(3);
				}
				string text5 = string.Format(CultureInfo.InvariantCulture, "@Id_{0}", new object[1] { num3 });
				string text6 = string.Format(CultureInfo.InvariantCulture, "@Path_{0}", new object[1] { num3 });
				string text7 = string.Format(CultureInfo.InvariantCulture, "@IsHostHeader_{0}", new object[1] { num3 });
				string text8 = string.Format(CultureInfo.InvariantCulture, "@DateRowAdded_{0}", new object[1] { num3 });
				sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, format, text5, text6, text7, text8);
				sqlCommand.Parameters.AddWithValue(text5, guid);
				sqlCommand.Parameters.AddWithValue(text6, text4);
				sqlCommand.Parameters.AddWithValue(text7, flag);
				sqlCommand.Parameters.AddWithValue(text8, dateTime);
				if (num3 == num4)
				{
					persistentSqlSession.ExecuteNonQuery(sqlCommand);
					sqlCommand.CommandText = string.Empty;
					sqlCommand.Parameters.Clear();
					num3 = 0;
					num2++;
				}
			}
			if (num3 > 0)
			{
				persistentSqlSession.ExecuteNonQuery(sqlCommand);
				sqlCommand.CommandText = string.Empty;
				sqlCommand.Parameters.Clear();
				num3 = 0;
				num2++;
			}
		}
		if (Log != null)
		{
			Log.DebugTag(6345443u, string.Format(CultureInfo.InvariantCulture, "[{0}] sites data populated in [{1}] batches", new object[2] { num, num2 }));
		}
		using (SqlCommand command3 = SPSqlCommandFactory.Make("SELECT COUNT(1) FROM #ContentSites"))
		{
			using SqlDataReader sqlDataReader2 = persistentSqlSession.ExecuteReader(command3);
			sqlDataReader2.Read();
			int @int = sqlDataReader2.GetInt32(0);
			if (Log != null)
			{
				Log.DebugTag(6345472u, string.Format(CultureInfo.InvariantCulture, "Found [{0}] rows in #ContentSites Table.", new object[1] { @int }));
			}
			if (@int != num && Log != null)
			{
				Log.ErrorTag(6345473u, string.Format(CultureInfo.InvariantCulture, "The expected number is [{0}].", new object[1] { num }));
			}
		}
		if (Log != null)
		{
			Log.DebugTag(6345474u, string.Format(CultureInfo.InvariantCulture, "Detecting orphan sites in content database {0}.", new object[1] { DatabaseName }));
		}
		sqlstrCmd2 = ((!(local.ConfigurationDatabase.SiteLookupProvider is SPSiteMapDatabaseSiteLookupProvider)) ? "\r\n                /*  db contains a site id is not found in the site map, assuming the db is currently attached */\r\n                SELECT CS.Id, CS.Path, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                LEFT OUTER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK,INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                WHERE\r\n                    S.Id IS NULL\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site id that appears in the site map that is associated with a different database. */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=PK_SiteMap) ON S.Id = CS.Id AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.DatabaseId <> @DatabaseId\r\n                OPTION (FORCE ORDER)\r\n\r\n                /* db contains a site url that is already used by a different site in the same web application */\r\n                SELECT CS.Id, CS.Path, S.DatabaseId, O.Name, S.Id, DATEDIFF(hour, CS.DateRowAdded, GETUTCDATE()) FROM #ContentSites AS CS\r\n                INNER JOIN SiteMap AS S WITH (NOLOCK, FORCESEEK, INDEX=IX_SiteMap_ApplicationId_Path) ON\r\n                    S.Path = CS.Path AND S.ApplicationId = @ApplicationId AND S.DeleteTransactionId = 0x\r\n                INNER JOIN Objects AS O WITH (NOLOCK, FORCESEEK, INDEX=PK_Objects) ON S.DatabaseId = O.Id\r\n                WHERE\r\n                    S.Id <> CS.Id\r\n                OPTION (FORCE ORDER)\r\n                " : text3);
		using SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(sqlstrCmd2);
		sqlCommand2.Parameters.AddWithValue("@DatabaseId", DatabaseId);
		sqlCommand2.Parameters.AddWithValue("@ApplicationId", WebApplication.Id);
		sqlCommand2.Parameters.AddWithValue("@FarmId", SPFarm.Local.Id);
		using SqlDataReader sqlDataReader3 = persistentSqlSession.ExecuteReader(sqlCommand2);
		if (DatabaseId != Guid.Empty)
		{
			while (sqlDataReader3.Read())
			{
				Guid guid2 = sqlDataReader3.GetGuid(0);
				string text9 = sqlDataReader3.GetString(1);
				if (Log != null)
				{
					Log.ErrorTag(6345475u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", DatabaseName, guid2.ToString(), text9));
					Log.WarningTag(6345476u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
				}
				SPContentDatabaseTestResult sPContentDatabaseTestResult = new SPContentDatabaseTestResult("SiteOrphan", error: true, upgradeBlocking: false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType1", DatabaseName, guid2.ToString(), text9), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
				SPContentDatabaseOrphanRemedyData sPContentDatabaseOrphanRemedyData = new SPContentDatabaseOrphanRemedyData();
				sPContentDatabaseOrphanRemedyData.DatabaseId = DatabaseId;
				sPContentDatabaseOrphanRemedyData.SiteId = guid2;
				sPContentDatabaseOrphanRemedyData.Path = text9;
				sPContentDatabaseOrphanRemedyData.HoursSinceRowAdded = sqlDataReader3.GetInt32(2);
				sPContentDatabaseOrphanRemedyData.RemedyAction = SPContentDatabaseTestResultRemedy.AddToSiteMap;
				sPContentDatabaseTestResult.RemedyData = sPContentDatabaseOrphanRemedyData;
				TestResults.Add(sPContentDatabaseTestResult);
			}
		}
		sqlDataReader3.NextResult();
		while (sqlDataReader3.Read())
		{
			Guid guid2 = sqlDataReader3.GetGuid(0);
			string text9 = sqlDataReader3.GetString(1);
			Guid guid3 = sqlDataReader3.GetGuid(2);
			string text10 = sqlDataReader3.GetString(3);
			if (Log != null)
			{
				Log.ErrorTag(6345477u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", DatabaseName, guid2.ToString(), text9, guid3.ToString(), text10));
				Log.WarningTag(6345478u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			}
			SPContentDatabaseTestResult sPContentDatabaseTestResult2 = new SPContentDatabaseTestResult("SiteOrphan", error: true, upgradeBlocking: false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType2", DatabaseName, guid2.ToString(), text9, guid3.ToString(), text10), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			SPContentDatabaseOrphanRemedyData sPContentDatabaseOrphanRemedyData2 = new SPContentDatabaseOrphanRemedyData();
			sPContentDatabaseOrphanRemedyData2.DatabaseId = guid3;
			sPContentDatabaseOrphanRemedyData2.SiteId = guid2;
			sPContentDatabaseOrphanRemedyData2.Path = text9;
			sPContentDatabaseOrphanRemedyData2.SiteIdOther = guid2;
			sPContentDatabaseOrphanRemedyData2.HoursSinceRowAdded = sqlDataReader3.GetInt32(4);
			sPContentDatabaseOrphanRemedyData2.RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite;
			sPContentDatabaseTestResult2.RemedyData = sPContentDatabaseOrphanRemedyData2;
			TestResults.Add(sPContentDatabaseTestResult2);
		}
		sqlDataReader3.NextResult();
		while (sqlDataReader3.Read())
		{
			Guid guid2 = sqlDataReader3.GetGuid(0);
			string text9 = sqlDataReader3.GetString(1);
			Guid guid3 = sqlDataReader3.GetGuid(2);
			string text10 = sqlDataReader3.GetString(3);
			if (Log != null)
			{
				Log.ErrorTag(6345479u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", DatabaseName, guid2.ToString(), text9, guid3.ToString(), text10));
				Log.WarningTag(6345480u, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			}
			SPContentDatabaseTestResult sPContentDatabaseTestResult3 = new SPContentDatabaseTestResult("SiteOrphan", error: true, upgradeBlocking: false, SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanType3", DatabaseName, guid2.ToString(), text9, guid3.ToString(), text10), SPResource.GetString("UpgradeErrorContentDatabaseSiteOrphanRemedy"));
			SPContentDatabaseOrphanRemedyData sPContentDatabaseOrphanRemedyData3 = new SPContentDatabaseOrphanRemedyData();
			sPContentDatabaseOrphanRemedyData3.DatabaseId = guid3;
			sPContentDatabaseOrphanRemedyData3.SiteId = guid2;
			sPContentDatabaseOrphanRemedyData3.Path = text9;
			sPContentDatabaseOrphanRemedyData3.SiteIdOther = sqlDataReader3.GetGuid(4);
			sPContentDatabaseOrphanRemedyData3.HoursSinceRowAdded = sqlDataReader3.GetInt32(5);
			sPContentDatabaseOrphanRemedyData3.RemedyAction = SPContentDatabaseTestResultRemedy.DeleteSite;
			sPContentDatabaseTestResult3.RemedyData = sPContentDatabaseOrphanRemedyData3;
			TestResults.Add(sPContentDatabaseTestResult3);
		}
	}

	private void AssertValidMaxRowOrdinalInAudTable()
	{
		string sqlstrCmd = "SELECT ListTitle=L.tp_Title, ListUrl=D.DirName+'/'+D.LeafName, ListMaxRowOrdinal=MAX(UD.tp_RowOrdinal) FROM dbo.AllUserData AS UD WITH (NOLOCK)\r\n                  JOIN dbo.AllLists AS L WITH (NOLOCK) ON (L.tp_ID = UD.tp_ListId)\r\n                  JOIN dbo.AllDocs AS D WITH (NOLOCK) ON (L.tp_RootFolder = D.Id)\r\n                    WHERE (UD.tp_RowOrdinal > 255)\r\n                    GROUP BY L.tp_Title, D.DirName, D.LeafName";
		using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num = 0;
		while (sqlDataReader.Read())
		{
			empty = sqlDataReader.GetString(0);
			empty2 = sqlDataReader.GetString(1);
			num = sqlDataReader.GetInt32(2);
			if (num > 0)
			{
				string text = SPResource.GetString("AssertValidMaxRowOrdinalInAudTable_RowOrdinalValueError", empty, empty2, num);
				if (Log != null)
				{
					Log.ErrorTag(2454175u, text);
					Log.WarningTag(2454176u, SPResource.GetString("AssertValidMaxRowOrdinalInAudTable_FinalError"));
				}
				TestResults.Add(new SPContentDatabaseTestResult("InvalidRowOrdinal", error: true, upgradeBlocking: true, text, SPResource.GetString("AssertValidMaxRowOrdinalInAudTable_FinalError")));
			}
		}
	}

	private void CheckMaxdopSetting()
	{
		if (SqlSession.IsSqlAzure)
		{
			return;
		}
		using SqlCommand command = SPSqlCommandFactory.Make("SELECT value FROM sys.configurations WHERE name = 'max degree of parallelism'");
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
		if (!sqlDataReader.Read() || sqlDataReader.GetInt32(0) != 1)
		{
			string text = SPResource.GetString("DatabaseMaxDop");
			Log.WarningTag(2454177u, text);
			TestResults.Add(new SPContentDatabaseTestResult("CheckMaxdopSetting", error: false, upgradeBlocking: false, text, text));
		}
	}

	private string CheckAuthenticationCompatibilitySqlQuery(SPContentDatabaseIntegrityCheckOptions options, bool checkForClaimsUsers)
	{
		string format = "\r\n                SELECT {0} [tp_SiteID],[tp_Login] FROM [UserInfo] WITH (NOLOCK) WHERE tp_IsActive = 1 AND tp_SiteAdmin = 1 AND tp_Deleted = 0 and tp_Login {1} LIKE '{2}:%'\r\n                ";
		return string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			((options & SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck) == SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck) ? "" : "TOP 1",
			checkForClaimsUsers ? "" : "not",
			"i"
		});
	}

	internal void CheckAuthenticationCompatibility(SPContentDatabaseIntegrityCheckOptions options)
	{
		if (null == WebApplication)
		{
			if (Log != null)
			{
				Log.ErrorTag(2454211u, string.Format(CultureInfo.InvariantCulture, "Skip checking for site orphans because the database does not belong to any web application. This should not happen."));
			}
			return;
		}
		bool useClaimsAuthentication = WebApplication.UseClaimsAuthentication;
		string text = null;
		bool flag = false;
		string text2 = null;
		string text3 = null;
		bool flag2 = (options & SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck) == SPContentDatabaseIntegrityCheckOptions.ExtendedAdminCheck;
		if (useClaimsAuthentication)
		{
			text2 = "windows classic";
			text3 = "claims";
		}
		else
		{
			text2 = "claims";
			text3 = "windows classic";
		}
		text = CheckAuthenticationCompatibilitySqlQuery(options, !useClaimsAuthentication);
		using (SqlCommand command = SPSqlCommandFactory.Make(text))
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				string text4 = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
				flag = true;
				if (flag2)
				{
					if (Log != null)
					{
						string output = SPResource.GetString("DatabaseCorruptionBadSiteUser", guid, text4, text2, text3);
						Log.ErrorTag(2454212u, output);
					}
					continue;
				}
				break;
			}
		}
		if (flag)
		{
			string text5 = SPResource.GetString("DatabaseCorruptionBadUsers", WebApplication.Name, text3, text2);
			if (Log != null)
			{
				Log.WarningTag(2454213u, text5);
			}
			TestResults.Add(new SPContentDatabaseTestResult("Configuration", error: false, upgradeBlocking: false, text5, SPResource.GetString("DatabaseCorruptionBadUsersRemedy")));
		}
	}
}
