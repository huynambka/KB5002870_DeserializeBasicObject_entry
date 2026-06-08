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

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003360 RID: 13152
	internal abstract class SPWebTemplateSequence : SPMondoSequence
	{
		// Token: 0x17009F6A RID: 40810
		// (get) Token: 0x0601ED6A RID: 126314 RVA: 0x00A9DD1C File Offset: 0x00A9BF1C
		internal SPWebTemplate WebTemplate
		{
			get
			{
				if (this.m_webTemplate == null)
				{
					List<SPWebTemplate> webTemplates = SPSiteWssSequence.GetWebTemplates(base.UpgradableObject is SPSite, this.Site.ContentDatabase, this.Web, base.Session);
					if (webTemplates.Count > 0)
					{
						this.m_webTemplate = webTemplates[0];
					}
				}
				return this.m_webTemplate;
			}
		}

		// Token: 0x17009F6B RID: 40811
		// (get) Token: 0x0601ED6B RID: 126315 RVA: 0x00A9DD78 File Offset: 0x00A9BF78
		internal int WebTemplateID
		{
			get
			{
				if (this.WebTemplate != null)
				{
					return this.WebTemplate.ID;
				}
				return this.Web.WebTemplateId;
			}
		}

		// Token: 0x17009F6C RID: 40812
		// (get) Token: 0x0601ED6C RID: 126316
		internal abstract SPSite Site { get; }

		// Token: 0x17009F6D RID: 40813
		// (get) Token: 0x0601ED6D RID: 126317
		internal abstract SPWeb Web { get; }

		// Token: 0x17009F6E RID: 40814
		// (get) Token: 0x0601ED6E RID: 126318 RVA: 0x00A9DD9C File Offset: 0x00A9BF9C
		private string Name
		{
			get
			{
				if (this.m_strWebTemplateName == null)
				{
					this.m_strWebTemplateName = ((this.WebTemplate != null) ? this.WebTemplate.Name.Substring(0, this.WebTemplate.Name.IndexOf('#')) : this.Web.WebTemplate);
				}
				return this.m_strWebTemplateName;
			}
		}

		// Token: 0x17009F6F RID: 40815
		// (get) Token: 0x0601ED6F RID: 126319 RVA: 0x00A9DDF5 File Offset: 0x00A9BFF5
		private uint LCID
		{
			get
			{
				if (this.WebTemplate == null)
				{
					return this.Web.Language;
				}
				return (uint)this.WebTemplate.UpgradeContext[typeof(uint)];
			}
		}

		// Token: 0x17009F70 RID: 40816
		// (get) Token: 0x0601ED70 RID: 126320 RVA: 0x00A9DE2C File Offset: 0x00A9C02C
		internal SPContentDatabase ContentDatabase
		{
			get
			{
				if (this.m_dbContent == null)
				{
					if (this.WebTemplate != null)
					{
						this.m_dbContent = this.WebTemplate.UpgradeContext[typeof(SPContentDatabase)] as SPContentDatabase;
					}
					else
					{
						this.m_dbContent = this.Site.ContentDatabase;
					}
				}
				return this.m_dbContent;
			}
		}

		// Token: 0x17009F71 RID: 40817
		// (get) Token: 0x0601ED71 RID: 126321 RVA: 0x00A9DE90 File Offset: 0x00A9C090
		public override bool CanUpgrade
		{
			get
			{
				SPServiceInstance spserviceInstance = SPWebServiceInstance.LocalContent;
				bool flag = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
				spserviceInstance = SPWebServiceInstance.LocalAdministration;
				bool flag2 = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
				return !this.ContentDatabase.NeedsUpgradeOutOfCompatibilityRange && ((!flag && !flag2) || this.WebTemplate != null) && base.CanUpgrade;
			}
		}

		// Token: 0x17009F72 RID: 40818
		// (get) Token: 0x0601ED72 RID: 126322 RVA: 0x00A9DEFC File Offset: 0x00A9C0FC
		internal SPXmlWebTemplateConfiguration XmlConfiguration
		{
			get
			{
				if (this.m_xwtcWebTemplate == null)
				{
					int targetMajorVersion = this.TargetMajorVersion;
					SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(targetMajorVersion);
					List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
					foreach (SPXmlConfiguration spxmlConfiguration in list)
					{
						List<SPXmlWebTemplateConfiguration> webTemplateConfigurations = spxmlConfiguration.GetWebTemplateConfigurations(this.WebTemplateID, this.LCID);
						int revision = this.TargetWebTemplateVersion.Revision;
						foreach (SPXmlWebTemplateConfiguration spxmlWebTemplateConfiguration in webTemplateConfigurations)
						{
							if (spxmlWebTemplateConfiguration.IsApplicable(this))
							{
								this.m_xwtcWebTemplate = spxmlWebTemplateConfiguration;
								goto IL_00B1;
							}
						}
					}
				}
				IL_00B1:
				return this.m_xwtcWebTemplate;
			}
		}

		// Token: 0x17009F73 RID: 40819
		// (get) Token: 0x0601ED73 RID: 126323 RVA: 0x00A9DFDC File Offset: 0x00A9C1DC
		private string RootFilesPath
		{
			get
			{
				if (this.m_strRootFilesPath == null)
				{
					string text;
					if (string.IsNullOrEmpty(this.WebTemplate.SetupPath))
					{
						text = string.Format(CultureInfo.InvariantCulture, "Template\\SiteTemplates\\{0}", new object[] { this.Name });
					}
					else
					{
						text = "Template\\" + this.WebTemplate.SetupPath;
					}
					this.m_strRootFilesPath = SPUtility.GetGenericSetupPathWithFallback(text, this.TargetMajorVersion);
				}
				return this.m_strRootFilesPath;
			}
		}

		// Token: 0x17009F74 RID: 40820
		// (get) Token: 0x0601ED74 RID: 126324 RVA: 0x00A9E058 File Offset: 0x00A9C258
		private XmlDocument OnetXml
		{
			get
			{
				if (this.m_xdOnet == null)
				{
					string onetXmlPath = this.OnetXmlPath;
					base.Log.DebugTag(2459682U, string.Format(CultureInfo.InvariantCulture, "Loading onet.xml at {0}", new object[] { onetXmlPath }));
					if (File.Exists(onetXmlPath))
					{
						try
						{
							this.m_xdOnet = new XmlDocument();
							this.m_xdOnet.Load(onetXmlPath);
							goto IL_00D5;
						}
						catch (XmlException ex)
						{
							base.Log.DebugTag(2459683U, string.Format(CultureInfo.InvariantCulture, "Fail to load onet.xml at {0}", new object[] { onetXmlPath }), ex);
							goto IL_00D5;
						}
					}
					base.Log.WarningTag(2459712U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Failed to find onet.xml for '{0}' template: tried '{1}'.", new object[]
					{
						this.WebTemplate.Name,
						onetXmlPath
					}));
				}
				IL_00D5:
				return this.m_xdOnet;
			}
		}

		// Token: 0x17009F75 RID: 40821
		// (get) Token: 0x0601ED75 RID: 126325 RVA: 0x00A9E150 File Offset: 0x00A9C350
		private string OnetXmlPath
		{
			get
			{
				return Path.Combine(this.RootFilesPath, "xml\\onet.xml");
			}
		}

		// Token: 0x17009F76 RID: 40822
		// (get) Token: 0x0601ED76 RID: 126326 RVA: 0x00A9E164 File Offset: 0x00A9C364
		private XmlNamespaceManager NamespaceManager
		{
			get
			{
				if (this.m_nsmgr == null)
				{
					XmlNameTable xmlNameTable = new NameTable();
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlNameTable);
					xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
					this.m_nsmgr = xmlNamespaceManager;
				}
				return this.m_nsmgr;
			}
		}

		// Token: 0x17009F77 RID: 40823
		// (get) Token: 0x0601ED77 RID: 126327 RVA: 0x00A9E1A4 File Offset: 0x00A9C3A4
		internal Version TargetWebTemplateVersion
		{
			get
			{
				if (this.m_verTargetWebTemplate == null)
				{
					if (this.OnetXml != null)
					{
						XmlNode xmlNode = this.OnetXml.SelectSingleNode("Project");
						if (xmlNode == null)
						{
							xmlNode = this.OnetXml.SelectSingleNode("wss:Project", this.NamespaceManager);
						}
						if (xmlNode != null)
						{
							int num = 0;
							XmlNode namedItem = xmlNode.Attributes.GetNamedItem("Revision");
							if (namedItem != null)
							{
								num = int.Parse(namedItem.Value, CultureInfo.InvariantCulture);
							}
							this.m_verTargetWebTemplate = new Version(this.TargetMajorVersion, 0, 0, num);
							base.Log.DebugTag(2459713U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Calculated a target template version of '{1}' with target compatibility level of '{2}' for the '{0}' template.", new object[]
							{
								this.WebTemplate.Name,
								this.m_verTargetWebTemplate,
								this.TargetMajorVersion
							}));
						}
						else
						{
							base.Log.WarningTag(2459714U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Failed to find the <Project> tag for template '{0}' in onet.xml at \"{1}\".  Tried both global namespace and \"{2}\" namespace.", new object[]
							{
								this.WebTemplate.Name,
								this.OnetXmlPath,
								"http://schemas.microsoft.com/sharepoint/"
							}));
						}
					}
					if (this.m_verTargetWebTemplate == null)
					{
						this.m_verTargetWebTemplate = SPConstant.NullVersion;
						base.Log.WarningTag(2459715U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Failed to determine the target template version for the '{0}' template, assuming '{1}'.", new object[]
						{
							this.WebTemplate.Name,
							this.m_verTargetWebTemplate
						}));
					}
				}
				return this.m_verTargetWebTemplate;
			}
		}

		// Token: 0x17009F78 RID: 40824
		// (get) Token: 0x0601ED78 RID: 126328 RVA: 0x00A9E354 File Offset: 0x00A9C554
		internal Version WebTemplateVersion
		{
			get
			{
				if (this.m_webTemplateVersion == null)
				{
					Version version = SPConstant.NullVersion;
					using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                        DECLARE @TV int\r\n                        DECLARE @PV int\r\n                        SELECT\r\n                            @PV = ProductVersion,\r\n                            @TV = TemplateVersion\r\n                        FROM\r\n                            TVF_Webs_Id(@SiteId, @WebId)\r\n\r\n                        SELECT @PV, @TV\r\n                        "))
					{
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
						sqlParameter.Value = this.Site.ID;
						SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier);
						sqlParameter2.Value = this.Web.ID;
						using (SqlDataReader sqlDataReader = this.ContentDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.Default))
						{
							while (sqlDataReader.Read())
							{
								int num = (sqlDataReader.IsDBNull(0) ? 0 : sqlDataReader.GetInt32(0));
								int num2 = (sqlDataReader.IsDBNull(1) ? 0 : sqlDataReader.GetInt32(1));
								version = new Version(num, 0, 0, num2);
							}
						}
					}
					this.m_webTemplateVersion = version;
				}
				return this.m_webTemplateVersion;
			}
		}

		// Token: 0x17009F79 RID: 40825
		// (get) Token: 0x0601ED79 RID: 126329 RVA: 0x00A9E474 File Offset: 0x00A9C674
		public override bool NeedsUpgrade
		{
			get
			{
				bool flag = false;
				if (this.WebTemplate != null && this.WebTemplateVersion < this.TargetWebTemplateVersion && this.XmlConfiguration != null)
				{
					flag = true;
				}
				if (this.WebTemplate != null && base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(2459716U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "VERSION LOG (GET): NeedsUpgrade is {4} for web {5}, '{0}' [{6}] template: WebTemplateVersion={1}, TargetWebTemplateVersion={2}, Language={3}.", new object[]
					{
						this.Name,
						this.WebTemplateVersion,
						this.TargetWebTemplateVersion,
						this.LCID,
						flag,
						this.Web.Url,
						this.WebTemplateID
					}));
				}
				return flag;
			}
		}

		// Token: 0x17009F7A RID: 40826
		// (get) Token: 0x0601ED7A RID: 126330 RVA: 0x00A9E545 File Offset: 0x00A9C745
		private SqlSession SqlSession
		{
			get
			{
				return this.ContentDatabase.SqlSession;
			}
		}

		// Token: 0x17009F7B RID: 40827
		// (get) Token: 0x0601ED7B RID: 126331 RVA: 0x00A9E552 File Offset: 0x00A9C752
		private int TargetMajorVersion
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

		// Token: 0x0601ED7C RID: 126332 RVA: 0x00A9E56F File Offset: 0x00A9C76F
		public void UpgradeWrapper()
		{
			this.DoUpgrade();
		}

		// Token: 0x0601ED7D RID: 126333 RVA: 0x00A9E578 File Offset: 0x00A9C778
		protected override void DoUpgrade()
		{
			if (!this.NeedsUpgrade)
			{
				base.Log.InfoTag(2459717U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Web template upgrade for web/site {0} returned NeedsUpgrade false. Not upgrading. Web template: {1}, web template version: {2}, target web template version: {3}", new object[]
				{
					this.Web.Url,
					this.WebTemplate.Name,
					this.WebTemplateVersion,
					this.TargetWebTemplateVersion
				}));
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			List<Guid> list = this.DetermineSitesToUpgrade();
			bool upgradeRootWebs = this.WebTemplate.UpgradeRootWebs;
			if (upgradeRootWebs)
			{
				base.Log.DebugTag(2459718U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Upgrading the root webs/site collections for web {4}, '{0}' template: WebTemplateVersion={1}, TargetWebTemplateVersion={2}, Language={3}.", new object[]
				{
					this.WebTemplate.Name,
					this.WebTemplateVersion,
					this.TargetWebTemplateVersion,
					this.WebTemplate.Lcid,
					this.Web.Url
				}));
				this.RemoveSiteExternalSecurityProviders(list);
			}
			else
			{
				base.Log.DebugTag(2459719U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Upgrading the subweb {4}, '{0}' template: WebTemplateVersion={1}, TargetWebTemplateVersion={2}, Language={3}.", new object[]
				{
					this.WebTemplate.Name,
					this.WebTemplateVersion,
					this.TargetWebTemplateVersion,
					this.WebTemplate.Lcid,
					this.Web.Url
				}));
			}
			this.CreateFileMappingTable(ref stringBuilder);
			this.PopulateFileMappingTable(ref stringBuilder);
			this.CreateListMappingTable(ref stringBuilder);
			this.PopulateListMappingTable(ref stringBuilder);
			List<SPWebTemplateSequence.WebInfo> list2 = new List<SPWebTemplateSequence.WebInfo>();
			List<Guid> list3 = new List<Guid>();
			List<SPWebTemplateSequence.WebInfo> list4 = this.DetermineWebsToUpgrade();
			this.ApplyGlobalTemplateToWebs(list4, ref list2);
			this.GenerateFileUpgradeQuery(ref stringBuilder, list4);
			this.GenerateListUpgradeQuery(ref stringBuilder, list4);
			try
			{
				this.RunTemplateUpgradeQuery(stringBuilder.ToString(), list3, list2);
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2459720U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Exception thrown when executing the SQL update query. Exception: {0}", new object[] { ex.ToString() }));
				throw;
			}
			if (upgradeRootWebs)
			{
				try
				{
					this.ActivateSiteFeatures(list, ref list3, upgradeRootWebs);
					if (this.Site != null)
					{
						this.Site.ClearFeatures();
					}
				}
				catch (Exception ex2)
				{
					base.Log.ErrorTag(2459721U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Exception thrown when activating site-collection-scoped features. Exception: {0}", new object[] { ex2.ToString() }));
					throw;
				}
			}
			try
			{
				this.ActivateWebFeatures(list4, ref list3, ref list2);
				if (this.Web != null)
				{
					this.Web.ClearFeatures();
				}
			}
			catch (Exception ex3)
			{
				base.Log.ErrorTag(2459722U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Exception thrown when activating site-collection-scoped features. Exception: {0}", new object[] { ex3.ToString() }));
				throw;
			}
			this.UpdateWebTemplateVersion(list3, list2);
		}

		// Token: 0x0601ED7E RID: 126334 RVA: 0x00A9E8B4 File Offset: 0x00A9CAB4
		private List<Guid> DetermineSitesToUpgrade()
		{
			base.Log.DebugTag(2459723U, this.LogPreamble + "Determining the set of root webs/site collections to upgrade.");
			return new List<Guid> { this.Site.ID };
		}

		// Token: 0x0601ED7F RID: 126335 RVA: 0x00A9E8FC File Offset: 0x00A9CAFC
		private List<SPWebTemplateSequence.WebInfo> DetermineWebsToUpgrade()
		{
			base.Log.DebugTag(2459724U, this.LogPreamble + "Determining the set of webs to upgrade.");
			return new List<SPWebTemplateSequence.WebInfo>
			{
				new SPWebTemplateSequence.WebInfo
				{
					siteid = this.Site.ID,
					webid = this.Web.ID,
					dburl = this.Web.ServerRelativeUrl
				}
			};
		}

		// Token: 0x0601ED80 RID: 126336 RVA: 0x00A9E978 File Offset: 0x00A9CB78
		private void RemoveSiteExternalSecurityProviders(List<Guid> lstsiteidToUpgrade)
		{
			if (!this.XmlConfiguration.RemoveSiteExternalSecurityProvider)
			{
				base.Log.DebugTag(2459725U, this.LogPreamble + "No RemoveSiteExternalSecurityProvider flag specified.");
				return;
			}
			if (lstsiteidToUpgrade.Count < 1)
			{
				base.Log.DebugTag(2459726U, this.LogPreamble + "Not removing site SecurityProvider since no matching site is found");
				return;
			}
			base.Log.DebugTag(2459727U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Removing SecurityProvider for sites with root web template ID '{0}'.", new object[] { this.WebTemplateID }));
			string text = "UPDATE Webs SET SecurityProvider = NULL WHERE SiteId in (";
			for (int i = 0; i < lstsiteidToUpgrade.Count; i++)
			{
				Guid guid = lstsiteidToUpgrade[i];
				if (i > 0)
				{
					text += ", '";
				}
				else
				{
					text += "'";
				}
				text = text + guid.ToString() + "'";
			}
			text += ")\n";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				this.ContentDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0601ED81 RID: 126337 RVA: 0x00A9EAC0 File Offset: 0x00A9CCC0
		private void ApplyGlobalTemplateToWebs(List<SPWebTemplateSequence.WebInfo> lstwebinfoToUpgrade, ref List<SPWebTemplateSequence.WebInfo> lstwebinfoExceptions)
		{
			base.Log.DebugTag(2459728U, this.LogPreamble + "Applying the global template to all webs that require it.");
			foreach (SPWebTemplateSequence.WebInfo webInfo in lstwebinfoToUpgrade)
			{
				if (lstwebinfoExceptions.Contains(webInfo))
				{
					base.Log.DebugTag(2459729U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Not applying the global template to web Id '{0}' (site Id '{1}') because it is in the exception list.  (See above in the log.)", new object[] { webInfo.webid, webInfo.siteid }));
				}
				else
				{
					SPSite spsite = null;
					SPWeb spweb = null;
					try
					{
						spsite = new SPSite(webInfo.siteid);
						spweb = spsite.OpenWeb(webInfo.webid);
						if (spweb == null)
						{
							base.Log.WarningTag(2459730U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Failed to open the site in attempting to applying the global template, web Id '{1}', site Id '{2}'. Adding web to the exceptions list.", new object[] { webInfo.webid, webInfo.siteid }));
							lstwebinfoExceptions.Add(webInfo);
						}
						else if (!SPWebTemplateSequence.AreLanguageResourcesPresent(spweb.Language))
						{
							base.Log.WarningTag(2459731U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Not applying the global template to web with URL \"{0}\" (Id '{1}', site Id '{2}') because no SharePoint Foundation language resources are present for language '{3}'. Adding web to the exceptions list.", new object[]
							{
								spweb.Url,
								webInfo.webid,
								webInfo.siteid,
								spweb.LanguageCulture.EnglishName
							}));
							lstwebinfoExceptions.Add(webInfo);
						}
						else
						{
							base.Log.DebugTag(2459732U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Applying the global template to the web with URL \"{0}\".", new object[] { spweb.Url }));
							SPWebTemplateSequence.EnsureGlobalTemplateAppliedToWeb(spweb, base.Log);
						}
					}
					catch (Exception ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Exception thrown while applying the global template to the web with URL \"{0}\" (Id: '{1}') from site with URL \"{2}\" (Id: '{3}'). Adding web to the exceptions list. Exception: {4}", new object[]
						{
							(spweb != null) ? spweb.Url : "(unknown)",
							webInfo.webid,
							(spsite != null) ? spsite.Url : "(unknown)",
							webInfo.siteid,
							ex.ToString()
						});
						base.Log.DebugTag(2459733U, text);
						lstwebinfoExceptions.Add(webInfo);
					}
					finally
					{
						if (spweb != null)
						{
							spweb.Close();
						}
						if (spsite != null)
						{
							spsite.Close();
						}
					}
				}
			}
		}

		// Token: 0x0601ED82 RID: 126338 RVA: 0x00A9EDD0 File Offset: 0x00A9CFD0
		internal static void EnsureGlobalTemplateAppliedToWeb(SPWeb web, SPLog log)
		{
			SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			Guid userInfoListId = web.UserInfoListId;
			if (catalog != null && userInfoListId != Guid.Empty)
			{
				log.DebugTag(2476067U, string.Format(CultureInfo.InvariantCulture, "Ensure Global Template: Skipping global template application for site with URL \"{0}\". A master page gallery already exists at \"{1}\" and the UserInfo list already exists.", new object[] { web.Url, catalog.RootFolderUrl }));
				return;
			}
			if (!SPWebTemplateSequence.AreLanguageResourcesPresent(web.Language))
			{
				log.WarningTag(2476096U, string.Format(CultureInfo.InvariantCulture, "Ensure Global Template: Not applying the global template to web with URL \"{0}\" (Id '{1}') because no SharePoint Foundation language resources are present for language '{2}'. Adding web to the exceptions list.", new object[]
				{
					web.Url,
					web.ID.ToString(),
					web.LanguageCulture.EnglishName
				}));
				return;
			}
			log.DebugTag(2476097U, string.Format(CultureInfo.InvariantCulture, "Ensure Global Template: Applying the global template in site with URL \"{0}\".", new object[] { web.Url }));
			try
			{
				web.Request.AddOnProvision(web.Url, 0, 0, false);
			}
			catch (SPException ex)
			{
				log.ErrorTag(2476098U, string.Format(CultureInfo.InvariantCulture, "Failed to apply the global template to site with URL \"{0}\", error code {1:x}. Exception thrown: {2}", new object[]
				{
					web.Url,
					ex.ErrorCode,
					ex.ToString()
				}));
				log.ErrorTag(2476099U, string.Format(CultureInfo.InvariantCulture, "The above failure is likely due to the web site with URL \"{0}\" being incompletely provisioned, or due to missing some of the required lists within the web site. This will likely cause the site to malfunction and/or make its contained data inaccessible.", new object[] { web.Url }));
				throw;
			}
		}

		// Token: 0x0601ED83 RID: 126339 RVA: 0x00A9EF64 File Offset: 0x00A9D164
		private void CreateFileMappingTable(ref StringBuilder sbUpgradeQuery)
		{
			base.Log.DebugTag(2459734U, string.Format(CultureInfo.InvariantCulture, "Template Upgrade: Creating the @UpgradeSetupPathMapper table.", new object[0]));
			sbUpgradeQuery.Append("DECLARE @UpgradeSetupPathMapper TABLE(\n  WebTemplate int,\n  OldPath nvarchar(255),\n  NewPath nvarchar(255),\n  Size int NOT NULL,\n  PRIMARY KEY CLUSTERED (OldPath,WebTemplate))\n");
		}

		// Token: 0x0601ED84 RID: 126340 RVA: 0x00A9EF98 File Offset: 0x00A9D198
		private void CreateListMappingTable(ref StringBuilder sbUpgradeQuery)
		{
			base.Log.DebugTag(2459735U, string.Format(CultureInfo.InvariantCulture, "Template Upgrade: Creating the @UpgradeListMapper table.", new object[0]));
			sbUpgradeQuery.Append("DECLARE @UpgradeListMapper TABLE(\n  WebTemplate int,\n  FromTemplateId int,\n  ToFeatureId uniqueidentifier\n)\n");
		}

		// Token: 0x0601ED85 RID: 126341 RVA: 0x00A9EFCC File Offset: 0x00A9D1CC
		private void PopulateFileMappingTable(ref StringBuilder sbUpgradeQuery)
		{
			List<SPMap<string, string>> fileMappings = this.XmlConfiguration.FileMappings;
			if (fileMappings == null || fileMappings.Count == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template", 15);
			ArrayList arrayList = new ArrayList();
			foreach (SPMap<string, string> spmap in fileMappings)
			{
				string text = this.LCID.ToString(CultureInfo.InvariantCulture);
				string text2 = spmap.From.Replace("{LocaleId}", text);
				string text3 = spmap.To.Replace("{LocaleId}", text);
				string text4 = versionedGenericSetupPath + '\\' + text3;
				FileInfo fileInfo = new FileInfo(text4);
				long num = 0L;
				try
				{
					num = fileInfo.Length;
				}
				catch (Exception ex)
				{
					if (!(ex is FileNotFoundException) && !(ex is DirectoryNotFoundException))
					{
						base.Log.ErrorTag(2459737U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Failed to determine the file size of the target file \"{0}\" for source \"{1}\".", new object[] { text3, text2 }));
						throw;
					}
					base.Log.WarningTag(2459736U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "WARNING: Could not find the target file \"{0}\" for source \"{1}\", skipping.", new object[] { text3, text2 }));
				}
				base.Log.DebugTag(2459738U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Creating a file mapping for the file tuple <{0}, {1}, {2}>.", new object[] { text2, text3, num }));
				foreach (object obj in arrayList)
				{
					string text5 = (string)obj;
					if (string.Compare(text5, text2, true, CultureInfo.InvariantCulture) == 0)
					{
						base.Log.ErrorTag(2459739U, string.Format(CultureInfo.InvariantCulture, "Duplicated oldpath {0} found for tempalte id {1}", new object[] { text2, this.WebTemplateID }));
					}
				}
				arrayList.Add(text2);
				stringBuilder.Append("INSERT INTO @UpgradeSetupPathMapper VALUES (");
				stringBuilder.Append(this.WebTemplateID.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(", '");
				stringBuilder.Append(text2);
				stringBuilder.Append("', '");
				stringBuilder.Append(text3);
				stringBuilder.Append("', ");
				stringBuilder.Append(num);
				stringBuilder.Append(")\n");
			}
			string text6 = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text6))
			{
				base.Log.DebugTag(2459740U, "Template Upgrade: Appending the file mapping upgrade query.");
				sbUpgradeQuery.Append(text6);
				return;
			}
			string text7 = string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "WARNING: No valid file mappings found while upgrading web template {0}. (Reference the <Files> section of the upgrade configuration file '{1}'.)", new object[]
			{
				this.WebTemplateID,
				this.XmlConfiguration.Parent.FileName
			});
			base.Log.WarningTag(2459741U, text7);
		}

		// Token: 0x0601ED86 RID: 126342 RVA: 0x00A9F368 File Offset: 0x00A9D568
		private void PopulateListMappingTable(ref StringBuilder sbUpgradeQuery)
		{
			List<SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo>> listMappings = this.XmlConfiguration.ListMappings;
			if (listMappings == null || listMappings.Count == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPMap<string, SPXmlWebTemplateConfiguration.ListMappingInfo> spmap in listMappings)
			{
				SPXmlWebTemplateConfiguration.ListMappingInfo to = spmap.To;
				base.Log.DebugTag(2459742U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Creating a list mapping for the tuple <{0}, {1}>.", new object[] { to.FromTemplateId, to.ToFeatureId }));
				stringBuilder.Append("INSERT INTO @UpgradeListMapper VALUES (");
				stringBuilder.Append(this.WebTemplateID.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(", ");
				stringBuilder.Append(to.FromTemplateId);
				stringBuilder.Append(", '");
				stringBuilder.Append(to.ToFeatureId);
				stringBuilder.Append("')\n");
			}
			string text = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				base.Log.DebugTag(2459743U, "Template Upgrade: Appending the list upgrade query.");
				sbUpgradeQuery.Append(text);
				return;
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "WARNING: No valid list mappings found while upgrading web template {0}. (Reference the <Lists> section of the upgrade configuration file '{1}'.)", new object[]
			{
				this.WebTemplateID,
				this.XmlConfiguration.Parent.FileName
			});
			base.Log.DebugTag(2459744U, text2);
		}

		// Token: 0x0601ED87 RID: 126343 RVA: 0x00A9F524 File Offset: 0x00A9D724
		private void GenerateFileUpgradeQuery(ref StringBuilder sbUpgradeQuery, List<SPWebTemplateSequence.WebInfo> websToUpgrade)
		{
			base.Log.DebugTag(2459745U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Generating the file upgrade query.", new object[0]));
			foreach (SPWebTemplateSequence.WebInfo webInfo in websToUpgrade)
			{
				sbUpgradeQuery.Append(string.Format(CultureInfo.InvariantCulture, SPWebTemplateSequence.s_GenerateFileUpdateQuery, new object[]
				{
					this.TargetMajorVersion,
					this.WebTemplateID,
					this.Site.ID,
					webInfo.webid
				}));
			}
		}

		// Token: 0x0601ED88 RID: 126344 RVA: 0x00A9F5F8 File Offset: 0x00A9D7F8
		private void GenerateListUpgradeQuery(ref StringBuilder sbUpgradeQuery, List<SPWebTemplateSequence.WebInfo> websToUpgrade)
		{
			base.Log.DebugTag(2459746U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Generating the list upgrade query.", new object[0]));
			foreach (SPWebTemplateSequence.WebInfo webInfo in websToUpgrade)
			{
				sbUpgradeQuery.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                UPDATE\r\n                    AL\r\n                SET\r\n                    tp_FeatureId = M.ToFeatureId\r\n                FROM\r\n                    TVF_Webs_Id('{0}','{1}') AS W\r\n                CROSS APPLY\r\n                    TVF_AllLists_WebId(W.SiteId, W.Id) AL\r\n                INNER JOIN\r\n                    @UpgradeListMapper AS M\r\n                ON\r\n                    W.WebTemplate = M.WebTemplate\r\n                WHERE\r\n                    AL.tp_ServerTemplate = M.FromTemplateId AND\r\n                    AL.tp_FeatureId IS NULL\r\n           ", new object[]
				{
					this.Site.ID,
					webInfo.webid
				}));
			}
		}

		// Token: 0x0601ED89 RID: 126345 RVA: 0x00A9F6B0 File Offset: 0x00A9D8B0
		private void ActivateSiteFeatures(List<Guid> lstsiteidToUpgrade, ref List<Guid> lstsiteidExceptions, bool fUpgradingRootWeb)
		{
			List<SPXmlWebTemplateConfiguration.FeatureInfo> siteFeatures = this.XmlConfiguration.SiteFeatures;
			if (siteFeatures == null || siteFeatures.Count == 0)
			{
				base.Log.DebugTag(2459747U, this.LogPreamble + "Empty <SiteFeatures> section in upgrade template, skipping site-collection-scoped feature activation.");
				return;
			}
			if (lstsiteidToUpgrade == null || lstsiteidToUpgrade.Count == 0)
			{
				base.Log.DebugTag(2459776U, this.LogPreamble + "No site collections to upgrade, skipping site-collection-scoped feature activation.");
				return;
			}
			base.Log.DebugTag(2459777U, this.LogPreamble + "Activating site-collection-scoped features...");
			foreach (Guid guid in lstsiteidToUpgrade)
			{
				SPSite spsite = null;
				if (lstsiteidExceptions.Contains(guid))
				{
					base.Log.ErrorTag(2459778U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPSite Id={0} is in the exceptions list.  Skipping SPSite feature activation for this SPSite.", new object[] { guid }));
				}
				else
				{
					string url;
					try
					{
						spsite = new SPSite(guid);
						if (spsite == null)
						{
							base.Log.ErrorTag(2459779U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPSite Id={0} could not be accessed. Skipping this SPSite for template upgrade.", new object[] { guid }));
							lstsiteidExceptions.Add(guid);
							continue;
						}
						url = spsite.Url;
					}
					catch (Exception ex)
					{
						base.Log.ErrorTag(2459780U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPSite Id={0} could not be accessed due to exception. Skipping this SPSite for template upgrade.  Exception: {1}", new object[]
						{
							guid,
							ex.ToString()
						}));
						lstsiteidExceptions.Add(guid);
						continue;
					}
					try
					{
						foreach (SPXmlWebTemplateConfiguration.FeatureInfo featureInfo in siteFeatures)
						{
							Guid id = featureInfo.Id;
							SPFeatureCollection features = spsite.Features;
							if (features.GetFeature(id) != null && !featureInfo.Force)
							{
								base.Log.DebugTag(2459781U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Feature {0} is already activated in site collection with URL \"{1}\", no activation required.", new object[] { id, url }));
							}
							else
							{
								base.Log.DebugTag(2459782U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Activating feature {0} in site collection with URL \"{1}\", force={2}.", new object[]
								{
									id,
									url,
									featureInfo.Force.ToString()
								}));
								if (fUpgradingRootWeb)
								{
									spsite.Features.Add(id, featureInfo.Force, SPFeatureDefinitionScope.Farm);
								}
							}
						}
					}
					catch (Exception ex2)
					{
						base.Log.ErrorTag(2459783U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Exception thrown in activating SPSite scoped features for SPSite with URL \"{0}\" (Id={1}). Skipping this SPSite for template upgrade.  Exception: {2}", new object[]
						{
							url,
							guid,
							ex2.ToString()
						}));
						lstsiteidExceptions.Add(guid);
					}
					finally
					{
						if (spsite != null)
						{
							spsite.Dispose();
						}
					}
				}
			}
		}

		// Token: 0x0601ED8A RID: 126346 RVA: 0x00A9FA68 File Offset: 0x00A9DC68
		private void ActivateWebFeatures(List<SPWebTemplateSequence.WebInfo> lstwebinfoToUpgrade, ref List<Guid> lstsiteidExceptions, ref List<SPWebTemplateSequence.WebInfo> lstwebinfoExceptions)
		{
			List<SPXmlWebTemplateConfiguration.FeatureInfo> webFeatures = this.XmlConfiguration.WebFeatures;
			if (webFeatures == null || webFeatures.Count == 0)
			{
				base.Log.DebugTag(2459784U, this.LogPreamble + "Empty <WebFeatures> section in upgrade template, skipping SPWeb scoped feature activation.");
				return;
			}
			if (lstwebinfoToUpgrade == null || lstwebinfoToUpgrade.Count == 0)
			{
				base.Log.DebugTag(2459785U, this.LogPreamble + "No SPWebs to upgrade, skipping SPSite scoped feature activation.");
				return;
			}
			base.Log.DebugTag(2459786U, this.LogPreamble + "Activating SPWeb scoped features...");
			SPWeb spweb = null;
			SPSite spsite = null;
			foreach (SPWebTemplateSequence.WebInfo webInfo in lstwebinfoToUpgrade)
			{
				try
				{
					spsite = new SPSite(webInfo.siteid);
					if (spsite == null)
					{
						base.Log.ErrorTag(2459787U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPSite Id={0} could not be accessed. Skipping SPWeb Id={1} for template upgrade.", new object[] { webInfo.siteid, webInfo.webid }));
						lstwebinfoExceptions.Add(webInfo);
						continue;
					}
				}
				catch (Exception ex)
				{
					base.Log.ErrorTag(2459788U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPSite Id={0} could not be accessed due to exception. Skipping SPWeb Id={1} for template upgrade. Exception: {2}", new object[]
					{
						webInfo.siteid,
						webInfo.webid,
						ex.ToString()
					}));
					lstwebinfoExceptions.Add(webInfo);
					continue;
				}
				string url;
				try
				{
					spweb = spsite.OpenWeb(webInfo.webid);
					if (spweb == null)
					{
						base.Log.ErrorTag(2459789U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPWeb Id={0} could not be accessed in SPSite Id={1}. Skipping this SPWeb for template upgrade.", new object[] { webInfo.webid, webInfo.siteid }));
						lstwebinfoExceptions.Add(webInfo);
						continue;
					}
					url = spweb.Url;
				}
				catch (Exception ex2)
				{
					base.Log.ErrorTag(2459790U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "SPWeb Id={0} could not be accessed in SPSite Id={1} due to exception. Skipping this SPWeb for template upgrade. Exception: {2}", new object[]
					{
						webInfo.webid,
						webInfo.siteid,
						ex2.ToString()
					}));
					lstwebinfoExceptions.Add(webInfo);
					continue;
				}
				try
				{
					foreach (SPXmlWebTemplateConfiguration.FeatureInfo featureInfo in webFeatures)
					{
						Guid id = featureInfo.Id;
						SPFeatureCollection features = spweb.Features;
						if (features.GetFeature(id) != null && !featureInfo.Force)
						{
							base.Log.DebugTag(2459791U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Feature {0} is already activated in site with URL \"{1}\", no activation required.", new object[] { id, url }));
						}
						else
						{
							base.Log.DebugTag(2459792U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Activating feature {0} in site with URL \"{1}\", force={2}.", new object[]
							{
								id,
								url,
								featureInfo.Force.ToString()
							}));
							spweb.Features.Add(id, featureInfo.Force, SPFeatureDefinitionScope.Farm);
						}
					}
				}
				catch (Exception ex3)
				{
					base.Log.ErrorTag(2459793U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Exception occurred in activating features in site with URL \"{0}\" (SPWeb Id={1}, SPSite Id={2}). Skipping this site for template upgrade. Exception: {3}", new object[]
					{
						url,
						webInfo.webid,
						webInfo.siteid,
						ex3.ToString()
					}));
					lstwebinfoExceptions.Add(webInfo);
				}
				finally
				{
					if (spweb != null)
					{
						spweb.Dispose();
					}
					if (spsite != null)
					{
						spsite.Dispose();
					}
				}
			}
		}

		// Token: 0x0601ED8B RID: 126347 RVA: 0x00A9FF24 File Offset: 0x00A9E124
		private void RunTemplateUpgradeQuery(string sqlQuery, List<Guid> lstsiteidExceptions, List<SPWebTemplateSequence.WebInfo> lstwebinfoExceptions)
		{
			if (!string.IsNullOrEmpty(sqlQuery))
			{
				base.Log.DebugTag(2459794U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Begin running the template upgrade query.", new object[0]));
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(sqlQuery))
				{
					this.SqlSession.ExecuteNonQuery(sqlCommand);
				}
				base.Log.DebugTag(2459795U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "End running the template upgrade query.", new object[0]));
			}
		}

		// Token: 0x0601ED8C RID: 126348 RVA: 0x00A9FFCC File Offset: 0x00A9E1CC
		private void AppendCustomJsUrlUpdateSql(ref StringBuilder sbsql)
		{
			SPXmlWebTemplateConfiguration.UrlColumnInfo customJsUrlMapping = this.XmlConfiguration.CustomJsUrlMapping;
			this.AppendGenericUrlMappingUpdateSql(ref sbsql, customJsUrlMapping, "CustomJsUrl");
		}

		// Token: 0x0601ED8D RID: 126349 RVA: 0x00A9FFF4 File Offset: 0x00A9E1F4
		private void AppendAlternateCssUrlUpdateSql(ref StringBuilder sbsql)
		{
			SPXmlWebTemplateConfiguration.UrlColumnInfo alternateCssUrlMapping = this.XmlConfiguration.AlternateCssUrlMapping;
			this.AppendGenericUrlMappingUpdateSql(ref sbsql, alternateCssUrlMapping, "AlternateCSSUrl");
		}

		// Token: 0x0601ED8E RID: 126350 RVA: 0x00AA001C File Offset: 0x00A9E21C
		private void AppendAlternateHeaderUrlUpdateSql(ref StringBuilder sbsql)
		{
			SPXmlWebTemplateConfiguration.UrlColumnInfo alternateHeaderUrlMapping = this.XmlConfiguration.AlternateHeaderUrlMapping;
			this.AppendGenericUrlMappingUpdateSql(ref sbsql, alternateHeaderUrlMapping, "AlternateHeaderUrl");
		}

		// Token: 0x0601ED8F RID: 126351 RVA: 0x00AA0044 File Offset: 0x00A9E244
		private void AppendGenericUrlMappingUpdateSql(ref StringBuilder sbsqlUpdateUrlMapping, SPXmlWebTemplateConfiguration.UrlColumnInfo urlInfo, string strColumnName)
		{
			if (urlInfo != null)
			{
				sbsqlUpdateUrlMapping.Append(", ");
				sbsqlUpdateUrlMapping.Append(strColumnName);
				sbsqlUpdateUrlMapping.Append("= ");
				string text;
				if (string.IsNullOrEmpty(urlInfo.ToUrl))
				{
					text = "NULL";
				}
				else
				{
					text = "'" + urlInfo.ToUrl.Replace("{LocaleId}", this.LCID.ToString(CultureInfo.InvariantCulture)) + "'";
				}
				string text2;
				if (string.IsNullOrEmpty(urlInfo.FromUrl))
				{
					text2 = "<Any>";
					sbsqlUpdateUrlMapping.Append(text);
				}
				else
				{
					text2 = "'" + urlInfo.FromUrl.Replace("{LocaleId}", this.LCID.ToString(CultureInfo.InvariantCulture)) + "'";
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
				base.Log.DebugTag(2459796U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "url column {0} Mapped from {1} to {2}", new object[] { strColumnName, text2, text }));
				return;
			}
			base.Log.DebugTag(2459797U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "No url mapping provided for {0}", new object[] { strColumnName }));
		}

		// Token: 0x0601ED90 RID: 126352 RVA: 0x00AA01F8 File Offset: 0x00A9E3F8
		private void AppendVersionRestrictionSql(ref StringBuilder sbSqlUpdateQuery)
		{
			string text = this.TargetWebTemplateVersion.Major.ToString(CultureInfo.InvariantCulture);
			string text2 = this.TargetWebTemplateVersion.Revision.ToString(CultureInfo.InvariantCulture);
			sbSqlUpdateQuery.Append("(W.ProductVersion < ");
			sbSqlUpdateQuery.Append(text);
			sbSqlUpdateQuery.Append(" OR (W.ProductVersion = ");
			sbSqlUpdateQuery.Append(text);
			sbSqlUpdateQuery.Append(" AND W.TemplateVersion < ");
			sbSqlUpdateQuery.Append(text2);
			sbSqlUpdateQuery.Append("))");
		}

		// Token: 0x0601ED91 RID: 126353 RVA: 0x00AA0288 File Offset: 0x00A9E488
		private void UpdateWebTemplateVersion(List<Guid> lstsiteidExceptions, List<SPWebTemplateSequence.WebInfo> lstwebinfoExceptions)
		{
			if (lstsiteidExceptions.Contains(this.Site.ID))
			{
				base.Log.ErrorTag(2459798U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Skipping web template version update for this SPSite due to previous error.", new object[0]));
				return;
			}
			foreach (SPWebTemplateSequence.WebInfo webInfo in lstwebinfoExceptions)
			{
				Guid webid = webInfo.webid;
				if (webid.Equals(this.Web.ID))
				{
					base.Log.ErrorTag(2459799U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Skipping web template version update for this SPWeb due to previous error.", new object[0]));
					return;
				}
			}
			base.Log.DebugTag(2459800U, string.Format(CultureInfo.InvariantCulture, this.LogPreamble + "Update the web template version in the Webs table.", new object[0]));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE W SET ProductVersion=");
			stringBuilder.Append(this.TargetWebTemplateVersion.Major.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(",  TemplateVersion=");
			stringBuilder.Append(this.TargetWebTemplateVersion.Revision.ToString(CultureInfo.InvariantCulture));
			this.AppendCustomJsUrlUpdateSql(ref stringBuilder);
			this.AppendAlternateCssUrlUpdateSql(ref stringBuilder);
			this.AppendAlternateHeaderUrlUpdateSql(ref stringBuilder);
			stringBuilder.Append(" FROM TVF_Webs_Id('");
			stringBuilder.Append(this.Site.ID.ToString());
			stringBuilder.Append("','");
			stringBuilder.Append(this.Web.ID.ToString());
			stringBuilder.Append("') AS W");
			stringBuilder.Append(" WHERE WebTemplate=");
			stringBuilder.Append(this.WebTemplateID.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(" AND Language=");
			stringBuilder.Append(this.LCID.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(" AND ");
			this.AppendVersionRestrictionSql(ref stringBuilder);
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(stringBuilder.ToString()))
			{
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x17009F7C RID: 40828
		// (get) Token: 0x0601ED92 RID: 126354 RVA: 0x00AA0504 File Offset: 0x00A9E704
		private string LogPreamble
		{
			get
			{
				if (this.m_sLogPreamble == null)
				{
					this.m_sLogPreamble = "Template " + this.WebTemplate.Name + ": ";
				}
				return this.m_sLogPreamble;
			}
		}

		// Token: 0x17009F7D RID: 40829
		// (get) Token: 0x0601ED93 RID: 126355 RVA: 0x00AA0534 File Offset: 0x00A9E734
		private static SPLanguageCollection InstalledLanguages
		{
			get
			{
				if (SPWebTemplateSequence.s_langcoll == null)
				{
					SPGlobalAdmin spglobalAdmin = new SPGlobalAdmin();
					SPWebTemplateSequence.s_langcoll = spglobalAdmin.InstalledLanguages;
				}
				return SPWebTemplateSequence.s_langcoll;
			}
		}

		// Token: 0x0601ED94 RID: 126356 RVA: 0x00AA0560 File Offset: 0x00A9E760
		internal static bool AreLanguageResourcesPresent(uint lcid)
		{
			foreach (object obj in SPWebTemplateSequence.InstalledLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				if ((long)splanguage.LCID == (long)((ulong)lcid))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040195E2 RID: 103906
		private SPWebTemplate m_webTemplate;

		// Token: 0x040195E3 RID: 103907
		private Version m_webTemplateVersion;

		// Token: 0x040195E4 RID: 103908
		private string m_strWebTemplateName;

		// Token: 0x040195E5 RID: 103909
		private SPXmlWebTemplateConfiguration m_xwtcWebTemplate;

		// Token: 0x040195E6 RID: 103910
		private string m_strRootFilesPath;

		// Token: 0x040195E7 RID: 103911
		private XmlDocument m_xdOnet;

		// Token: 0x040195E8 RID: 103912
		private SPContentDatabase m_dbContent;

		// Token: 0x040195E9 RID: 103913
		private Version m_verTargetWebTemplate;

		// Token: 0x040195EA RID: 103914
		private static readonly string s_GenerateFileUpdateQuery = "\r\n                UPDATE\r\n                    AD\r\n                SET\r\n                    SetupPathVersion = {0}\r\n                FROM\r\n                    TVF_AllDocs_Site('{2}') AS AD\r\n                CROSS APPLY\r\n                    TVF_Webs_Id(AD.SiteId, AD.WebId) AS W\r\n                WHERE\r\n                    AD.WebId = '{3}' AND\r\n                    AD.WebId = W.Id AND\r\n                    W.WebTemplate = {1} AND\r\n                    AD.SetupPath IS NOT NULL\r\n\r\n                UPDATE\r\n                    AD\r\n                SET\r\n                    SetupPath = M.NewPath,\r\n                    Size = CASE\r\n                    WHEN AD.HasStream = 0\r\n                      THEN M.Size\r\n                    ELSE\r\n                      AD.Size\r\n                    END\r\n                FROM\r\n                    TVF_AllDocs_Site('{2}') AS AD\r\n                CROSS APPLY\r\n                    TVF_Webs_Id(AD.SiteId, AD.WebId) W\r\n                INNER JOIN\r\n                    @UpgradeSetupPathMapper AS M\r\n                ON\r\n                    AD.SetupPath IS NOT NULL AND\r\n                    AD.SetupPath = M.OldPath COLLATE Latin1_General_CI_AS_KS_WS AND\r\n                    W.WebTemplate = M.WebTemplate\r\n                WHERE\r\n                    AD.WebId = '{3}'\r\n\r\n                ";

		// Token: 0x040195EB RID: 103915
		private string m_sLogPreamble;

		// Token: 0x040195EC RID: 103916
		private XmlNamespaceManager m_nsmgr;

		// Token: 0x040195ED RID: 103917
		private static SPLanguageCollection s_langcoll;

		// Token: 0x02003361 RID: 13153
		private struct WebInfo
		{
			// Token: 0x040195EE RID: 103918
			public Guid siteid;

			// Token: 0x040195EF RID: 103919
			public Guid webid;

			// Token: 0x040195F0 RID: 103920
			public string dburl;
		}
	}
}
