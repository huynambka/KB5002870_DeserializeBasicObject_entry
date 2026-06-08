using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWebTemplateSequence : SPMondoSequence
{
	private struct WebInfo
	{
		public Guid siteid;

		public Guid webid;

		public string dburl;
	}

	private SPWebTemplate m_webTemplate;

	private Version m_webTemplateVersion;

	private string m_strWebTemplateName;

	private SPXmlWebTemplateConfiguration m_xwtcWebTemplate;

	private string m_strRootFilesPath;

	private XmlDocument m_xdOnet;

	private SPContentDatabase m_dbContent;

	private Version m_verTargetWebTemplate;

	private static readonly string s_GenerateFileUpdateQuery = "\r\n                UPDATE\r\n                    AD\r\n                SET\r\n                    SetupPathVersion = {0}\r\n                FROM\r\n                    TVF_AllDocs_Site('{2}') AS AD\r\n                CROSS APPLY\r\n                    TVF_Webs_Id(AD.SiteId, AD.WebId) AS W\r\n                WHERE\r\n                    AD.WebId = '{3}' AND\r\n                    AD.WebId = W.Id AND\r\n                    W.WebTemplate = {1} AND\r\n                    AD.SetupPath IS NOT NULL\r\n\r\n                UPDATE\r\n                    AD\r\n                SET\r\n                    SetupPath = M.NewPath,\r\n                    Size = CASE\r\n                    WHEN AD.HasStream = 0\r\n                      THEN M.Size\r\n                    ELSE\r\n                      AD.Size\r\n                    END\r\n                FROM\r\n                    TVF_AllDocs_Site('{2}') AS AD\r\n                CROSS APPLY\r\n                    TVF_Webs_Id(AD.SiteId, AD.WebId) W\r\n                INNER JOIN\r\n                    @UpgradeSetupPathMapper AS M\r\n                ON\r\n                    AD.SetupPath IS NOT NULL AND\r\n                    AD.SetupPath = M.OldPath COLLATE Latin1_General_CI_AS_KS_WS AND\r\n                    W.WebTemplate = M.WebTemplate\r\n                WHERE\r\n                    AD.WebId = '{3}'\r\n\r\n                ";

	private string m_sLogPreamble;

	private XmlNamespaceManager m_nsmgr;

	private static SPLanguageCollection s_langcoll;

	internal SPWebTemplate WebTemplate
	{
		get
		{
			if (m_webTemplate == null)
			{
				List<SPWebTemplate> webTemplates = SPSiteWssSequence.GetWebTemplates(base.UpgradableObject is SPSite, Site.ContentDatabase, Web, base.Session);
				if (webTemplates.Count > 0)
				{
					m_webTemplate = webTemplates[0];
				}
			}
			return m_webTemplate;
		}
	}

	internal int WebTemplateID
	{
		get
		{
			if (WebTemplate != null)
			{
				return WebTemplate.ID;
			}
			return Web.WebTemplateId;
		}
	}

	internal abstract SPSite Site { get; }

	internal abstract SPWeb Web { get; }

	private string Name
	{
		get
		{
			if (m_strWebTemplateName == null)
			{
				m_strWebTemplateName = ((WebTemplate != null) ? WebTemplate.Name.Substring(0, WebTemplate.Name.IndexOf('#')) : Web.WebTemplate);
			}
			return m_strWebTemplateName;
		}
	}

	private uint LCID
	{
		get
		{
			if (WebTemplate == null)
			{
				return Web.Language;
			}
			return (uint)WebTemplate.UpgradeContext[typeof(uint)];
		}
	}

	internal SPContentDatabase ContentDatabase
	{
		get
		{
			if (m_dbContent == null)
			{
				if (WebTemplate != null)
				{
					m_dbContent = WebTemplate.UpgradeContext[typeof(SPContentDatabase)] as SPContentDatabase;
				}
				else
				{
					m_dbContent = Site.ContentDatabase;
				}
			}
			return m_dbContent;
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			SPServiceInstance localContent = SPWebServiceInstance.LocalContent;
			bool flag = localContent != null && localContent.Status == SPObjectStatus.Online;
			localContent = SPWebServiceInstance.LocalAdministration;
			bool flag2 = localContent != null && localContent.Status == SPObjectStatus.Online;
			if (ContentDatabase.NeedsUpgradeOutOfCompatibilityRange)
			{
				return false;
			}
			if ((flag || flag2) && WebTemplate == null)
			{
				return false;
			}
			return base.CanUpgrade;
		}
	}

	internal SPXmlWebTemplateConfiguration XmlConfiguration
	{
		get
		{
			if (m_xwtcWebTemplate == null)
			{
				int targetMajorVersion = TargetMajorVersion;
				SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(targetMajorVersion);
				List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
				foreach (SPXmlConfiguration item in list)
				{
					List<SPXmlWebTemplateConfiguration> webTemplateConfigurations = item.GetWebTemplateConfigurations(WebTemplateID, LCID);
					_ = TargetWebTemplateVersion.Revision;
					foreach (SPXmlWebTemplateConfiguration item2 in webTemplateConfigurations)
					{
						if (item2.IsApplicable(this))
						{
							m_xwtcWebTemplate = item2;
							goto end_IL_0098;
						}
					}
					continue;
					end_IL_0098:
					break;
				}
			}
			return m_xwtcWebTemplate;
		}
	}

	private string RootFilesPath
	{
		get
		{
			if (m_strRootFilesPath == null)
			{
				string text = null;
				text = ((!string.IsNullOrEmpty(WebTemplate.SetupPath)) ? ("Template\\" + WebTemplate.SetupPath) : string.Format(CultureInfo.InvariantCulture, "Template\\SiteTemplates\\{0}", new object[1] { Name }));
				m_strRootFilesPath = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPathWithFallback(text, TargetMajorVersion);
			}
			return m_strRootFilesPath;
		}
	}

	private XmlDocument OnetXml
	{
		get
		{
			if (m_xdOnet == null)
			{
				string onetXmlPath = OnetXmlPath;
				base.Log.DebugTag(2459682u, string.Format(CultureInfo.InvariantCulture, "Loading onet.xml at {0}", new object[1] { onetXmlPath }));
				if (File.Exists(onetXmlPath))
				{
					try
					{
						m_xdOnet = new XmlDocument();
						m_xdOnet.Load(onetXmlPath);
					}
					catch (XmlException exception)
					{
						base.Log.DebugTag(2459683u, string.Format(CultureInfo.InvariantCulture, "Fail to load onet.xml at {0}", new object[1] { onetXmlPath }), exception);
					}
				}
				else
				{
					base.Log.WarningTag(2459712u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Failed to find onet.xml for '{0}' template: tried '{1}'.", new object[2] { WebTemplate.Name, onetXmlPath }));
				}
			}
			return m_xdOnet;
		}
	}

	private string OnetXmlPath => Path.Combine(RootFilesPath, "xml\\onet.xml");

	private XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (m_nsmgr == null)
			{
				XmlNameTable nameTable = new NameTable();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
				xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
				m_nsmgr = xmlNamespaceManager;
			}
			return m_nsmgr;
		}
	}

	internal Version TargetWebTemplateVersion
	{
		get
		{
			if (m_verTargetWebTemplate == null)
			{
				if (OnetXml != null)
				{
					XmlNode xmlNode = OnetXml.SelectSingleNode("Project");
					if (xmlNode == null)
					{
						xmlNode = OnetXml.SelectSingleNode("wss:Project", NamespaceManager);
					}
					if (xmlNode != null)
					{
						int revision = 0;
						XmlNode namedItem = xmlNode.Attributes.GetNamedItem("Revision");
						if (namedItem != null)
						{
							revision = int.Parse(namedItem.Value, CultureInfo.InvariantCulture);
						}
						m_verTargetWebTemplate = new Version(TargetMajorVersion, 0, 0, revision);
						base.Log.DebugTag(2459713u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Calculated a target template version of '{1}' with target compatibility level of '{2}' for the '{0}' template.", new object[3] { WebTemplate.Name, m_verTargetWebTemplate, TargetMajorVersion }));
					}
					else
					{
						base.Log.WarningTag(2459714u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Failed to find the <Project> tag for template '{0}' in onet.xml at \"{1}\".  Tried both global namespace and \"{2}\" namespace.", new object[3] { WebTemplate.Name, OnetXmlPath, "http://schemas.microsoft.com/sharepoint/" }));
					}
				}
				if (m_verTargetWebTemplate == null)
				{
					m_verTargetWebTemplate = SPConstant.NullVersion;
					base.Log.WarningTag(2459715u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Failed to determine the target template version for the '{0}' template, assuming '{1}'.", new object[2] { WebTemplate.Name, m_verTargetWebTemplate }));
				}
			}
			return m_verTargetWebTemplate;
		}
	}

	internal Version WebTemplateVersion
	{
		get
		{
			if (m_webTemplateVersion == null)
			{
				Version webTemplateVersion = SPConstant.NullVersion;
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                        DECLARE @TV int\r\n                        DECLARE @PV int\r\n                        SELECT\r\n                            @PV = ProductVersion,\r\n                            @TV = TemplateVersion\r\n                        FROM\r\n                            TVF_Webs_Id(@SiteId, @WebId)\r\n\r\n                        SELECT @PV, @TV\r\n                        "))
				{
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
					sqlParameter.Value = Site.ID;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = Web.ID;
					using SqlDataReader sqlDataReader = ContentDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.Default);
					while (sqlDataReader.Read())
					{
						int major = ((!sqlDataReader.IsDBNull(0)) ? sqlDataReader.GetInt32(0) : 0);
						int revision = ((!sqlDataReader.IsDBNull(1)) ? sqlDataReader.GetInt32(1) : 0);
						webTemplateVersion = new Version(major, 0, 0, revision);
					}
				}
				m_webTemplateVersion = webTemplateVersion;
			}
			return m_webTemplateVersion;
		}
	}

	public override bool NeedsUpgrade
	{
		get
		{
			bool flag = false;
			if (WebTemplate != null && WebTemplateVersion < TargetWebTemplateVersion && XmlConfiguration != null)
			{
				flag = true;
			}
			if (WebTemplate != null && base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(2459716u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "VERSION LOG (GET): NeedsUpgrade is {4} for web {5}, '{0}' [{6}] template: WebTemplateVersion={1}, TargetWebTemplateVersion={2}, Language={3}.", Name, WebTemplateVersion, TargetWebTemplateVersion, LCID, flag, Web.Url, WebTemplateID));
			}
			return flag;
		}
	}

	private SqlSession SqlSession => ContentDatabase.SqlSession;

	private int TargetMajorVersion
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

	private string LogPreamble
	{
		get
		{
			if (m_sLogPreamble == null)
			{
				m_sLogPreamble = "Template " + WebTemplate.Name + ": ";
			}
			return m_sLogPreamble;
		}
	}

	private static SPLanguageCollection InstalledLanguages
	{
		get
		{
			if (s_langcoll == null)
			{
				SPGlobalAdmin sPGlobalAdmin = new SPGlobalAdmin();
				s_langcoll = sPGlobalAdmin.InstalledLanguages;
			}
			return s_langcoll;
		}
	}

	public void UpgradeWrapper()
	{
		DoUpgrade();
	}

	protected override void DoUpgrade()
	{
		if (!NeedsUpgrade)
		{
			base.Log.InfoTag(2459717u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Web template upgrade for web/site {0} returned NeedsUpgrade false. Not upgrading. Web template: {1}, web template version: {2}, target web template version: {3}", Web.Url, WebTemplate.Name, WebTemplateVersion, TargetWebTemplateVersion));
			return;
		}
		StringBuilder sbUpgradeQuery = new StringBuilder();
		List<Guid> lstsiteidToUpgrade = DetermineSitesToUpgrade();
		bool upgradeRootWebs = WebTemplate.UpgradeRootWebs;
		if (upgradeRootWebs)
		{
			base.Log.DebugTag(2459718u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Upgrading the root webs/site collections for web {4}, '{0}' template: WebTemplateVersion={1}, TargetWebTemplateVersion={2}, Language={3}.", WebTemplate.Name, WebTemplateVersion, TargetWebTemplateVersion, WebTemplate.Lcid, Web.Url));
			RemoveSiteExternalSecurityProviders(lstsiteidToUpgrade);
		}
		else
		{
			base.Log.DebugTag(2459719u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Upgrading the subweb {4}, '{0}' template: WebTemplateVersion={1}, TargetWebTemplateVersion={2}, Language={3}.", WebTemplate.Name, WebTemplateVersion, TargetWebTemplateVersion, WebTemplate.Lcid, Web.Url));
		}
		CreateFileMappingTable(ref sbUpgradeQuery);
		PopulateFileMappingTable(ref sbUpgradeQuery);
		CreateListMappingTable(ref sbUpgradeQuery);
		PopulateListMappingTable(ref sbUpgradeQuery);
		List<WebInfo> lstwebinfoExceptions = new List<WebInfo>();
		List<Guid> lstsiteidExceptions = new List<Guid>();
		List<WebInfo> list = DetermineWebsToUpgrade();
		ApplyGlobalTemplateToWebs(list, ref lstwebinfoExceptions);
		GenerateFileUpgradeQuery(ref sbUpgradeQuery, list);
		GenerateListUpgradeQuery(ref sbUpgradeQuery, list);
		try
		{
			RunTemplateUpgradeQuery(sbUpgradeQuery.ToString(), lstsiteidExceptions, lstwebinfoExceptions);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2459720u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Exception thrown when executing the SQL update query. Exception: {0}", new object[1] { ex.ToString() }));
			throw;
		}
		if (upgradeRootWebs)
		{
			try
			{
				ActivateSiteFeatures(lstsiteidToUpgrade, ref lstsiteidExceptions, upgradeRootWebs);
				if (Site != null)
				{
					Site.ClearFeatures();
				}
			}
			catch (Exception ex2)
			{
				base.Log.ErrorTag(2459721u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Exception thrown when activating site-collection-scoped features. Exception: {0}", new object[1] { ex2.ToString() }));
				throw;
			}
		}
		try
		{
			ActivateWebFeatures(list, ref lstsiteidExceptions, ref lstwebinfoExceptions);
			if (Web != null)
			{
				Web.ClearFeatures();
			}
		}
		catch (Exception ex3)
		{
			base.Log.ErrorTag(2459722u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Exception thrown when activating site-collection-scoped features. Exception: {0}", new object[1] { ex3.ToString() }));
			throw;
		}
		UpdateWebTemplateVersion(lstsiteidExceptions, lstwebinfoExceptions);
	}

	private List<Guid> DetermineSitesToUpgrade()
	{
		base.Log.DebugTag(2459723u, LogPreamble + "Determining the set of root webs/site collections to upgrade.");
		List<Guid> list = new List<Guid>();
		list.Add(Site.ID);
		return list;
	}

	private List<WebInfo> DetermineWebsToUpgrade()
	{
		base.Log.DebugTag(2459724u, LogPreamble + "Determining the set of webs to upgrade.");
		List<WebInfo> list = new List<WebInfo>();
		list.Add(new WebInfo
		{
			siteid = Site.ID,
			webid = Web.ID,
			dburl = Web.ServerRelativeUrl
		});
		return list;
	}

	private void RemoveSiteExternalSecurityProviders(List<Guid> lstsiteidToUpgrade)
	{
		if (!XmlConfiguration.RemoveSiteExternalSecurityProvider)
		{
			base.Log.DebugTag(2459725u, LogPreamble + "No RemoveSiteExternalSecurityProvider flag specified.");
			return;
		}
		if (lstsiteidToUpgrade.Count < 1)
		{
			base.Log.DebugTag(2459726u, LogPreamble + "Not removing site SecurityProvider since no matching site is found");
			return;
		}
		base.Log.DebugTag(2459727u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Removing SecurityProvider for sites with root web template ID '{0}'.", new object[1] { WebTemplateID }));
		string text = "UPDATE Webs SET SecurityProvider = NULL WHERE SiteId in (";
		for (int i = 0; i < lstsiteidToUpgrade.Count; i++)
		{
			Guid guid = lstsiteidToUpgrade[i];
			text = ((i <= 0) ? (text + "'") : (text + ", '"));
			text = text + guid.ToString() + "'";
		}
		text += ")\n";
		using SqlCommand command = SPSqlCommandFactory.Make(text);
		ContentDatabase.SqlSession.ExecuteNonQuery(command);
	}

	private void ApplyGlobalTemplateToWebs(List<WebInfo> lstwebinfoToUpgrade, ref List<WebInfo> lstwebinfoExceptions)
	{
		base.Log.DebugTag(2459728u, LogPreamble + "Applying the global template to all webs that require it.");
		foreach (WebInfo item in lstwebinfoToUpgrade)
		{
			if (lstwebinfoExceptions.Contains(item))
			{
				base.Log.DebugTag(2459729u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Not applying the global template to web Id '{0}' (site Id '{1}') because it is in the exception list.  (See above in the log.)", new object[2] { item.webid, item.siteid }));
				continue;
			}
			SPSite sPSite = null;
			SPWeb sPWeb = null;
			try
			{
				sPSite = new SPSite(item.siteid);
				sPWeb = sPSite.OpenWeb(item.webid);
				if (sPWeb == null)
				{
					base.Log.WarningTag(2459730u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Failed to open the site in attempting to applying the global template, web Id '{1}', site Id '{2}'. Adding web to the exceptions list.", new object[2] { item.webid, item.siteid }));
					lstwebinfoExceptions.Add(item);
				}
				else if (!AreLanguageResourcesPresent(sPWeb.Language))
				{
					base.Log.WarningTag(2459731u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Not applying the global template to web with URL \"{0}\" (Id '{1}', site Id '{2}') because no SharePoint Foundation language resources are present for language '{3}'. Adding web to the exceptions list.", sPWeb.Url, item.webid, item.siteid, sPWeb.LanguageCulture.EnglishName));
					lstwebinfoExceptions.Add(item);
				}
				else
				{
					base.Log.DebugTag(2459732u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Applying the global template to the web with URL \"{0}\".", new object[1] { sPWeb.Url }));
					EnsureGlobalTemplateAppliedToWeb(sPWeb, base.Log);
				}
			}
			catch (Exception ex)
			{
				string output = string.Format(CultureInfo.InvariantCulture, LogPreamble + "Exception thrown while applying the global template to the web with URL \"{0}\" (Id: '{1}') from site with URL \"{2}\" (Id: '{3}'). Adding web to the exceptions list. Exception: {4}", (sPWeb != null) ? sPWeb.Url : "(unknown)", item.webid, (sPSite != null) ? sPSite.Url : "(unknown)", item.siteid, ex.ToString());
				base.Log.DebugTag(2459733u, output);
				lstwebinfoExceptions.Add(item);
			}
			finally
			{
				sPWeb?.Close();
				sPSite?.Close();
			}
		}
	}

	internal static void EnsureGlobalTemplateAppliedToWeb(SPWeb web, SPLog log)
	{
		SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
		Guid userInfoListId = web.UserInfoListId;
		if (catalog != null && userInfoListId != Guid.Empty)
		{
			log.DebugTag(2476067u, string.Format(CultureInfo.InvariantCulture, "Ensure Global Template: Skipping global template application for site with URL \"{0}\". A master page gallery already exists at \"{1}\" and the UserInfo list already exists.", new object[2] { web.Url, catalog.RootFolderUrl }));
			return;
		}
		if (!AreLanguageResourcesPresent(web.Language))
		{
			log.WarningTag(2476096u, string.Format(CultureInfo.InvariantCulture, "Ensure Global Template: Not applying the global template to web with URL \"{0}\" (Id '{1}') because no SharePoint Foundation language resources are present for language '{2}'. Adding web to the exceptions list.", new object[3]
			{
				web.Url,
				web.ID.ToString(),
				web.LanguageCulture.EnglishName
			}));
			return;
		}
		log.DebugTag(2476097u, string.Format(CultureInfo.InvariantCulture, "Ensure Global Template: Applying the global template in site with URL \"{0}\".", new object[1] { web.Url }));
		try
		{
			web.Request.AddOnProvision(web.Url, 0, 0, bProvisionOnlyUnique: false);
		}
		catch (SPException ex)
		{
			log.ErrorTag(2476098u, string.Format(CultureInfo.InvariantCulture, "Failed to apply the global template to site with URL \"{0}\", error code {1:x}. Exception thrown: {2}", new object[3]
			{
				web.Url,
				ex.ErrorCode,
				ex.ToString()
			}));
			log.ErrorTag(2476099u, string.Format(CultureInfo.InvariantCulture, "The above failure is likely due to the web site with URL \"{0}\" being incompletely provisioned, or due to missing some of the required lists within the web site. This will likely cause the site to malfunction and/or make its contained data inaccessible.", new object[1] { web.Url }));
			throw;
		}
	}

	private void CreateFileMappingTable(ref StringBuilder sbUpgradeQuery)
	{
		base.Log.DebugTag(2459734u, string.Format(CultureInfo.InvariantCulture, "Template Upgrade: Creating the @UpgradeSetupPathMapper table."));
		sbUpgradeQuery.Append("DECLARE @UpgradeSetupPathMapper TABLE(\n  WebTemplate int,\n  OldPath nvarchar(255),\n  NewPath nvarchar(255),\n  Size int NOT NULL,\n  PRIMARY KEY CLUSTERED (OldPath,WebTemplate))\n");
	}

	private void CreateListMappingTable(ref StringBuilder sbUpgradeQuery)
	{
		base.Log.DebugTag(2459735u, string.Format(CultureInfo.InvariantCulture, "Template Upgrade: Creating the @UpgradeListMapper table."));
		sbUpgradeQuery.Append("DECLARE @UpgradeListMapper TABLE(\n  WebTemplate int,\n  FromTemplateId int,\n  ToFeatureId uniqueidentifier\n)\n");
	}

	private void PopulateFileMappingTable(ref StringBuilder sbUpgradeQuery)
	{
		List<SPMap<string, string>> fileMappings = XmlConfiguration.FileMappings;
		if (fileMappings == null || fileMappings.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template", 15);
		ArrayList arrayList = new ArrayList();
		foreach (SPMap<string, string> item in fileMappings)
		{
			string newValue = LCID.ToString(CultureInfo.InvariantCulture);
			string text = item.From.Replace("{LocaleId}", newValue);
			string text2 = item.To.Replace("{LocaleId}", newValue);
			string fileName = versionedGenericSetupPath + '\\' + text2;
			FileInfo fileInfo = new FileInfo(fileName);
			long num = 0L;
			try
			{
				num = fileInfo.Length;
			}
			catch (Exception ex)
			{
				if (!(ex is FileNotFoundException) && !(ex is DirectoryNotFoundException))
				{
					base.Log.ErrorTag(2459737u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Failed to determine the file size of the target file \"{0}\" for source \"{1}\".", new object[2] { text2, text }));
					throw;
				}
				base.Log.WarningTag(2459736u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "WARNING: Could not find the target file \"{0}\" for source \"{1}\", skipping.", new object[2] { text2, text }));
			}
			base.Log.DebugTag(2459738u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Creating a file mapping for the file tuple <{0}, {1}, {2}>.", new object[3] { text, text2, num }));
			foreach (string item2 in arrayList)
			{
				if (string.Compare(item2, text, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					base.Log.ErrorTag(2459739u, string.Format(CultureInfo.InvariantCulture, "Duplicated oldpath {0} found for tempalte id {1}", new object[2] { text, WebTemplateID }));
				}
			}
			arrayList.Add(text);
			stringBuilder.Append("INSERT INTO @UpgradeSetupPathMapper VALUES (");
			stringBuilder.Append(WebTemplateID.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(", '");
			stringBuilder.Append(text);
			stringBuilder.Append("', '");
			stringBuilder.Append(text2);
			stringBuilder.Append("', ");
			stringBuilder.Append(num);
			stringBuilder.Append(")\n");
		}
		string value = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(value))
		{
			base.Log.DebugTag(2459740u, "Template Upgrade: Appending the file mapping upgrade query.");
			sbUpgradeQuery.Append(value);
			return;
		}
		string output = string.Format(CultureInfo.InvariantCulture, LogPreamble + "WARNING: No valid file mappings found while upgrading web template {0}. (Reference the <Files> section of the upgrade configuration file '{1}'.)", new object[2]
		{
			WebTemplateID,
			XmlConfiguration.Parent.FileName
		});
		base.Log.WarningTag(2459741u, output);
	}

	private void PopulateListMappingTable(ref StringBuilder sbUpgradeQuery)
	{
		List<SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo>> listMappings = XmlConfiguration.ListMappings;
		if (listMappings == null || listMappings.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo> item in listMappings)
		{
			SPXmlWebTemplateConfiguration.ListMappingInfo to = item.To;
			base.Log.DebugTag(2459742u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Creating a list mapping for the tuple <{0}, {1}>.", new object[2] { to.FromTemplateId, to.ToFeatureId }));
			stringBuilder.Append("INSERT INTO @UpgradeListMapper VALUES (");
			stringBuilder.Append(WebTemplateID.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(", ");
			stringBuilder.Append(to.FromTemplateId);
			stringBuilder.Append(", '");
			stringBuilder.Append(to.ToFeatureId);
			stringBuilder.Append("')\n");
		}
		string value = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(value))
		{
			base.Log.DebugTag(2459743u, "Template Upgrade: Appending the list upgrade query.");
			sbUpgradeQuery.Append(value);
			return;
		}
		string output = string.Format(CultureInfo.InvariantCulture, LogPreamble + "WARNING: No valid list mappings found while upgrading web template {0}. (Reference the <Lists> section of the upgrade configuration file '{1}'.)", new object[2]
		{
			WebTemplateID,
			XmlConfiguration.Parent.FileName
		});
		base.Log.DebugTag(2459744u, output);
	}

	private void GenerateFileUpgradeQuery(ref StringBuilder sbUpgradeQuery, List<WebInfo> websToUpgrade)
	{
		base.Log.DebugTag(2459745u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Generating the file upgrade query."));
		foreach (WebInfo item in websToUpgrade)
		{
			sbUpgradeQuery.Append(string.Format(CultureInfo.InvariantCulture, s_GenerateFileUpdateQuery, TargetMajorVersion, WebTemplateID, Site.ID, item.webid));
		}
	}

	private void GenerateListUpgradeQuery(ref StringBuilder sbUpgradeQuery, List<WebInfo> websToUpgrade)
	{
		base.Log.DebugTag(2459746u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Generating the list upgrade query."));
		foreach (WebInfo item in websToUpgrade)
		{
			sbUpgradeQuery.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                UPDATE\r\n                    AL\r\n                SET\r\n                    tp_FeatureId = M.ToFeatureId\r\n                FROM\r\n                    TVF_Webs_Id('{0}','{1}') AS W\r\n                CROSS APPLY\r\n                    TVF_AllLists_WebId(W.SiteId, W.Id) AL\r\n                INNER JOIN\r\n                    @UpgradeListMapper AS M\r\n                ON\r\n                    W.WebTemplate = M.WebTemplate\r\n                WHERE\r\n                    AL.tp_ServerTemplate = M.FromTemplateId AND\r\n                    AL.tp_FeatureId IS NULL\r\n           ", new object[2] { Site.ID, item.webid }));
		}
	}

	private void ActivateSiteFeatures(List<Guid> lstsiteidToUpgrade, ref List<Guid> lstsiteidExceptions, bool fUpgradingRootWeb)
	{
		List<SPXmlWebTemplateConfiguration.FeatureInfo> siteFeatures = XmlConfiguration.SiteFeatures;
		if (siteFeatures == null || siteFeatures.Count == 0)
		{
			base.Log.DebugTag(2459747u, LogPreamble + "Empty <SiteFeatures> section in upgrade template, skipping site-collection-scoped feature activation.");
			return;
		}
		if (lstsiteidToUpgrade == null || lstsiteidToUpgrade.Count == 0)
		{
			base.Log.DebugTag(2459776u, LogPreamble + "No site collections to upgrade, skipping site-collection-scoped feature activation.");
			return;
		}
		base.Log.DebugTag(2459777u, LogPreamble + "Activating site-collection-scoped features...");
		foreach (Guid item in lstsiteidToUpgrade)
		{
			SPSite sPSite = null;
			if (lstsiteidExceptions.Contains(item))
			{
				base.Log.ErrorTag(2459778u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPSite Id={0} is in the exceptions list.  Skipping SPSite feature activation for this SPSite.", new object[1] { item }));
				continue;
			}
			string url;
			try
			{
				sPSite = new SPSite(item);
				if (sPSite == null)
				{
					base.Log.ErrorTag(2459779u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPSite Id={0} could not be accessed. Skipping this SPSite for template upgrade.", new object[1] { item }));
					lstsiteidExceptions.Add(item);
					continue;
				}
				url = sPSite.Url;
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2459780u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPSite Id={0} could not be accessed due to exception. Skipping this SPSite for template upgrade.  Exception: {1}", new object[2]
				{
					item,
					ex.ToString()
				}));
				lstsiteidExceptions.Add(item);
				continue;
			}
			try
			{
				foreach (SPXmlWebTemplateConfiguration.FeatureInfo item2 in siteFeatures)
				{
					Guid id = item2.Id;
					SPFeatureCollection features = sPSite.Features;
					if (features.GetFeature(id) != null && !item2.Force)
					{
						base.Log.DebugTag(2459781u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Feature {0} is already activated in site collection with URL \"{1}\", no activation required.", new object[2] { id, url }));
						continue;
					}
					base.Log.DebugTag(2459782u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Activating feature {0} in site collection with URL \"{1}\", force={2}.", new object[3]
					{
						id,
						url,
						item2.Force.ToString()
					}));
					if (fUpgradingRootWeb)
					{
						sPSite.Features.Add(id, item2.Force, SPFeatureDefinitionScope.Farm);
					}
				}
			}
			catch (Exception ex2)
			{
				base.Log.ErrorTag(2459783u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Exception thrown in activating SPSite scoped features for SPSite with URL \"{0}\" (Id={1}). Skipping this SPSite for template upgrade.  Exception: {2}", new object[3]
				{
					url,
					item,
					ex2.ToString()
				}));
				lstsiteidExceptions.Add(item);
			}
			finally
			{
				sPSite?.Dispose();
			}
		}
	}

	private void ActivateWebFeatures(List<WebInfo> lstwebinfoToUpgrade, ref List<Guid> lstsiteidExceptions, ref List<WebInfo> lstwebinfoExceptions)
	{
		List<SPXmlWebTemplateConfiguration.FeatureInfo> webFeatures = XmlConfiguration.WebFeatures;
		if (webFeatures == null || webFeatures.Count == 0)
		{
			base.Log.DebugTag(2459784u, LogPreamble + "Empty <WebFeatures> section in upgrade template, skipping SPWeb scoped feature activation.");
			return;
		}
		if (lstwebinfoToUpgrade == null || lstwebinfoToUpgrade.Count == 0)
		{
			base.Log.DebugTag(2459785u, LogPreamble + "No SPWebs to upgrade, skipping SPSite scoped feature activation.");
			return;
		}
		base.Log.DebugTag(2459786u, LogPreamble + "Activating SPWeb scoped features...");
		SPWeb sPWeb = null;
		SPSite sPSite = null;
		foreach (WebInfo item in lstwebinfoToUpgrade)
		{
			try
			{
				sPSite = new SPSite(item.siteid);
				if (sPSite == null)
				{
					base.Log.ErrorTag(2459787u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPSite Id={0} could not be accessed. Skipping SPWeb Id={1} for template upgrade.", new object[2] { item.siteid, item.webid }));
					lstwebinfoExceptions.Add(item);
					continue;
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2459788u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPSite Id={0} could not be accessed due to exception. Skipping SPWeb Id={1} for template upgrade. Exception: {2}", new object[3]
				{
					item.siteid,
					item.webid,
					ex.ToString()
				}));
				lstwebinfoExceptions.Add(item);
				continue;
			}
			string url;
			try
			{
				sPWeb = sPSite.OpenWeb(item.webid);
				if (sPWeb == null)
				{
					base.Log.ErrorTag(2459789u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPWeb Id={0} could not be accessed in SPSite Id={1}. Skipping this SPWeb for template upgrade.", new object[2] { item.webid, item.siteid }));
					lstwebinfoExceptions.Add(item);
					continue;
				}
				url = sPWeb.Url;
			}
			catch (Exception ex2)
			{
				base.Log.ErrorTag(2459790u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "SPWeb Id={0} could not be accessed in SPSite Id={1} due to exception. Skipping this SPWeb for template upgrade. Exception: {2}", new object[3]
				{
					item.webid,
					item.siteid,
					ex2.ToString()
				}));
				lstwebinfoExceptions.Add(item);
				continue;
			}
			try
			{
				foreach (SPXmlWebTemplateConfiguration.FeatureInfo item2 in webFeatures)
				{
					Guid id = item2.Id;
					SPFeatureCollection features = sPWeb.Features;
					if (features.GetFeature(id) != null && !item2.Force)
					{
						base.Log.DebugTag(2459791u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Feature {0} is already activated in site with URL \"{1}\", no activation required.", new object[2] { id, url }));
					}
					else
					{
						base.Log.DebugTag(2459792u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Activating feature {0} in site with URL \"{1}\", force={2}.", new object[3]
						{
							id,
							url,
							item2.Force.ToString()
						}));
						sPWeb.Features.Add(id, item2.Force, SPFeatureDefinitionScope.Farm);
					}
				}
			}
			catch (Exception ex3)
			{
				base.Log.ErrorTag(2459793u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Exception occurred in activating features in site with URL \"{0}\" (SPWeb Id={1}, SPSite Id={2}). Skipping this site for template upgrade. Exception: {3}", url, item.webid, item.siteid, ex3.ToString()));
				lstwebinfoExceptions.Add(item);
			}
			finally
			{
				sPWeb?.Dispose();
				sPSite?.Dispose();
			}
		}
	}

	private void RunTemplateUpgradeQuery(string sqlQuery, List<Guid> lstsiteidExceptions, List<WebInfo> lstwebinfoExceptions)
	{
		if (!string.IsNullOrEmpty(sqlQuery))
		{
			base.Log.DebugTag(2459794u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Begin running the template upgrade query."));
			using (SqlCommand command = SPSqlCommandFactory.Make(sqlQuery))
			{
				SqlSession.ExecuteNonQuery(command);
			}
			base.Log.DebugTag(2459795u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "End running the template upgrade query."));
		}
	}

	private void AppendCustomJsUrlUpdateSql(ref StringBuilder sbsql)
	{
		SPXmlWebTemplateConfiguration.UrlColumnInfo customJsUrlMapping = XmlConfiguration.CustomJsUrlMapping;
		AppendGenericUrlMappingUpdateSql(ref sbsql, customJsUrlMapping, "CustomJsUrl");
	}

	private void AppendAlternateCssUrlUpdateSql(ref StringBuilder sbsql)
	{
		SPXmlWebTemplateConfiguration.UrlColumnInfo alternateCssUrlMapping = XmlConfiguration.AlternateCssUrlMapping;
		AppendGenericUrlMappingUpdateSql(ref sbsql, alternateCssUrlMapping, "AlternateCSSUrl");
	}

	private void AppendAlternateHeaderUrlUpdateSql(ref StringBuilder sbsql)
	{
		SPXmlWebTemplateConfiguration.UrlColumnInfo alternateHeaderUrlMapping = XmlConfiguration.AlternateHeaderUrlMapping;
		AppendGenericUrlMappingUpdateSql(ref sbsql, alternateHeaderUrlMapping, "AlternateHeaderUrl");
	}

	private void AppendGenericUrlMappingUpdateSql(ref StringBuilder sbsqlUpdateUrlMapping, SPXmlWebTemplateConfiguration.UrlColumnInfo urlInfo, string strColumnName)
	{
		if (urlInfo != null)
		{
			sbsqlUpdateUrlMapping.Append(", ");
			sbsqlUpdateUrlMapping.Append(strColumnName);
			sbsqlUpdateUrlMapping.Append("= ");
			string text = ((!string.IsNullOrEmpty(urlInfo.ToUrl)) ? ("'" + urlInfo.ToUrl.Replace("{LocaleId}", LCID.ToString(CultureInfo.InvariantCulture)) + "'") : "NULL");
			string text2;
			if (string.IsNullOrEmpty(urlInfo.FromUrl))
			{
				text2 = "<Any>";
				sbsqlUpdateUrlMapping.Append(text);
			}
			else
			{
				text2 = "'" + urlInfo.FromUrl.Replace("{LocaleId}", LCID.ToString(CultureInfo.InvariantCulture)) + "'";
				sbsqlUpdateUrlMapping.Append("CASE WHEN ");
				sbsqlUpdateUrlMapping.Append(strColumnName);
				sbsqlUpdateUrlMapping.Append("= ");
				sbsqlUpdateUrlMapping.Append(text2);
				sbsqlUpdateUrlMapping.Append(" THEN ");
				sbsqlUpdateUrlMapping.Append(text);
				sbsqlUpdateUrlMapping.Append(" ELSE ");
				sbsqlUpdateUrlMapping.Append(strColumnName);
				sbsqlUpdateUrlMapping.Append(" END ");
			}
			base.Log.DebugTag(2459796u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "url column {0} Mapped from {1} to {2}", new object[3] { strColumnName, text2, text }));
		}
		else
		{
			base.Log.DebugTag(2459797u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "No url mapping provided for {0}", new object[1] { strColumnName }));
		}
	}

	private void AppendVersionRestrictionSql(ref StringBuilder sbSqlUpdateQuery)
	{
		string value = TargetWebTemplateVersion.Major.ToString(CultureInfo.InvariantCulture);
		string value2 = TargetWebTemplateVersion.Revision.ToString(CultureInfo.InvariantCulture);
		sbSqlUpdateQuery.Append("(W.ProductVersion < ");
		sbSqlUpdateQuery.Append(value);
		sbSqlUpdateQuery.Append(" OR (W.ProductVersion = ");
		sbSqlUpdateQuery.Append(value);
		sbSqlUpdateQuery.Append(" AND W.TemplateVersion < ");
		sbSqlUpdateQuery.Append(value2);
		sbSqlUpdateQuery.Append("))");
	}

	private void UpdateWebTemplateVersion(List<Guid> lstsiteidExceptions, List<WebInfo> lstwebinfoExceptions)
	{
		if (lstsiteidExceptions.Contains(Site.ID))
		{
			base.Log.ErrorTag(2459798u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Skipping web template version update for this SPSite due to previous error."));
			return;
		}
		foreach (WebInfo lstwebinfoException in lstwebinfoExceptions)
		{
			if (lstwebinfoException.webid.Equals(Web.ID))
			{
				base.Log.ErrorTag(2459799u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Skipping web template version update for this SPWeb due to previous error."));
				return;
			}
		}
		base.Log.DebugTag(2459800u, string.Format(CultureInfo.InvariantCulture, LogPreamble + "Update the web template version in the Webs table."));
		StringBuilder sbsql = new StringBuilder();
		sbsql.Append("UPDATE W SET ProductVersion=");
		sbsql.Append(TargetWebTemplateVersion.Major.ToString(CultureInfo.InvariantCulture));
		sbsql.Append(",  TemplateVersion=");
		sbsql.Append(TargetWebTemplateVersion.Revision.ToString(CultureInfo.InvariantCulture));
		AppendCustomJsUrlUpdateSql(ref sbsql);
		AppendAlternateCssUrlUpdateSql(ref sbsql);
		AppendAlternateHeaderUrlUpdateSql(ref sbsql);
		sbsql.Append(" FROM TVF_Webs_Id('");
		sbsql.Append(Site.ID.ToString());
		sbsql.Append("','");
		sbsql.Append(Web.ID.ToString());
		sbsql.Append("') AS W");
		sbsql.Append(" WHERE WebTemplate=");
		sbsql.Append(WebTemplateID.ToString(CultureInfo.InvariantCulture));
		sbsql.Append(" AND Language=");
		sbsql.Append(LCID.ToString(CultureInfo.InvariantCulture));
		sbsql.Append(" AND ");
		AppendVersionRestrictionSql(ref sbsql);
		using SqlCommand command = SPSqlCommandFactory.Make(sbsql.ToString());
		SqlSession.ExecuteNonQuery(command);
	}

	internal static bool AreLanguageResourcesPresent(uint lcid)
	{
		foreach (SPLanguage installedLanguage in InstalledLanguages)
		{
			if (installedLanguage.LCID == lcid)
			{
				return true;
			}
		}
		return false;
	}
}
