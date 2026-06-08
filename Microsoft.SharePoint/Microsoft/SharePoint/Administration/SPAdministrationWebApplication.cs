using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A86 RID: 2694
	[Guid("4C0FA7BC-0812-4ed2-80AB-89D752898BC6")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAdministrationWebApplication : SPWebApplication, IBackupRestore
	{
		// Token: 0x17002140 RID: 8512
		// (get) Token: 0x060072F3 RID: 29427 RVA: 0x0034EA38 File Offset: 0x0034CC38
		protected internal override string[] DatabaseRoles
		{
			get
			{
				return new string[] { "AdminContent" };
			}
		}

		// Token: 0x17002141 RID: 8513
		// (get) Token: 0x060072F4 RID: 29428 RVA: 0x0034EA57 File Offset: 0x0034CC57
		public override string DefaultServerComment
		{
			get
			{
				return SPConstants.AdminSiteName;
			}
		}

		// Token: 0x17002142 RID: 8514
		// (get) Token: 0x060072F5 RID: 29429 RVA: 0x0034EA5E File Offset: 0x0034CC5E
		public static SPAdministrationWebApplication Local
		{
			get
			{
				return SPAdministrationWebApplication.GetInstanceLocalToFarm(SPFarm.Local);
			}
		}

		// Token: 0x17002143 RID: 8515
		// (get) Token: 0x060072F6 RID: 29430 RVA: 0x0034EA6C File Offset: 0x0034CC6C
		[Obsolete("The admin task list is obsolete.", false)]
		public SPList AdministrativeTasks
		{
			get
			{
				Uri responseUri = base.GetResponseUri(SPUrlZone.Default);
				SPList splist2;
				using (SPSite spsite = new SPSite(base.Farm, responseUri, false))
				{
					SPListCollection lists = spsite.RootWeb.Lists;
					foreach (object obj in lists)
					{
						SPList splist = (SPList)obj;
						if (splist.BaseTemplate == SPListTemplateType.AdminTasks)
						{
							return splist;
						}
					}
					splist2 = null;
				}
				return splist2;
			}
		}

		// Token: 0x17002144 RID: 8516
		// (get) Token: 0x060072F7 RID: 29431 RVA: 0x0034EB14 File Offset: 0x0034CD14
		public SPHealthRulesList HealthRules
		{
			get
			{
				SPSite spsite = base.Sites["/"];
				if (spsite == null)
				{
					return null;
				}
				SPWeb rootWeb = spsite.RootWeb;
				if (rootWeb == null)
				{
					spsite.Dispose();
					return null;
				}
				SPListCollection listsOfTemplate = rootWeb.GetListsOfTemplate(SPListTemplateType.HealthRules);
				if (listsOfTemplate.Count != 1)
				{
					ULS.SendTraceTag(1647602808U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "More than one list is using the health rules template.  This is unsupported.  The new list should be deleted.");
				}
				if (listsOfTemplate.Count > 0)
				{
					return listsOfTemplate[0] as SPHealthRulesList;
				}
				rootWeb.Dispose();
				spsite.Dispose();
				return null;
			}
		}

		// Token: 0x17002145 RID: 8517
		// (get) Token: 0x060072F8 RID: 29432 RVA: 0x0034EB98 File Offset: 0x0034CD98
		public SPHealthReportsList HealthReports
		{
			get
			{
				SPSite spsite = base.Sites["/"];
				if (spsite == null)
				{
					return null;
				}
				SPWeb rootWeb = spsite.RootWeb;
				if (rootWeb == null)
				{
					spsite.Dispose();
					return null;
				}
				SPListCollection listsOfTemplate = rootWeb.GetListsOfTemplate(SPListTemplateType.HealthReports);
				if (listsOfTemplate.Count != 1)
				{
					ULS.SendTraceTag(1664573812U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "More than one list is using the health reports template.  This is unsupported.  The new list should be deleted.");
				}
				if (listsOfTemplate.Count > 0)
				{
					return listsOfTemplate[0] as SPHealthReportsList;
				}
				rootWeb.Dispose();
				spsite.Dispose();
				return null;
			}
		}

		// Token: 0x17002146 RID: 8518
		// (get) Token: 0x060072F9 RID: 29433 RVA: 0x0034EC1B File Offset: 0x0034CE1B
		public override bool IsAdministrationWebApplication
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002147 RID: 8519
		// (get) Token: 0x060072FA RID: 29434 RVA: 0x0034EC1E File Offset: 0x0034CE1E
		// (set) Token: 0x060072FB RID: 29435 RVA: 0x0034EC26 File Offset: 0x0034CE26
		public bool StatusBarEnabled
		{
			get
			{
				return this.m_StatusBarEnabled;
			}
			set
			{
				this.m_StatusBarEnabled = value;
			}
		}

		// Token: 0x17002148 RID: 8520
		// (get) Token: 0x060072FC RID: 29436 RVA: 0x0034EC2F File Offset: 0x0034CE2F
		// (set) Token: 0x060072FD RID: 29437 RVA: 0x0034EC37 File Offset: 0x0034CE37
		public bool EndOfSupportNotificationHidden
		{
			get
			{
				return this.m_EndOfSupportNotificationHidden;
			}
			set
			{
				this.m_EndOfSupportNotificationHidden = value;
			}
		}

		// Token: 0x060072FE RID: 29438 RVA: 0x0034EC40 File Offset: 0x0034CE40
		public SPAdministrationWebApplication()
		{
			this.m_BrowserCEIPEnabled = true;
		}

		// Token: 0x060072FF RID: 29439 RVA: 0x0034EC61 File Offset: 0x0034CE61
		public SPAdministrationWebApplication(string name, SPWebService service, SPApplicationPool applicationPool)
			: base(name, service, applicationPool)
		{
			base.InheritDataRetrievalSettings = false;
			this.m_BrowserCEIPEnabled = true;
		}

		// Token: 0x06007300 RID: 29440 RVA: 0x0034EC8C File Offset: 0x0034CE8C
		internal static SPAdministrationWebApplication CreateDefaultInstance(SqlConnectionStringBuilder administrationContentDatabase, SPWebService adminService, IdentityType identityType, string farmUser, SecureString farmPassword)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = administrationContentDatabase;
			if (sqlConnectionStringBuilder == null)
			{
				sqlConnectionStringBuilder = new SqlConnectionStringBuilder(adminService.ConfigurationDatabase.DatabaseConnectionString);
				sqlConnectionStringBuilder.InitialCatalog = SPConstants.DefaultAdminContentDbName;
				SPDatabase.GenerateRandomName(ref sqlConnectionStringBuilder);
			}
			int num = (SPGlobal.IsSPO ? 10000 : SPGlobalAdmin.GenerateRandomPort());
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Port = num;
			uriBuilder.Scheme = Uri.UriSchemeHttp;
			uriBuilder.Host = Environment.MachineName;
			bool valueOrDefault = adminService.Farm.InitializationSettings.GetValueOrDefault<bool>("CentralAdminNTLM", false);
			SPWebApplication spwebApplication = SPWebApplication.CreateDefaultInstance(adminService, Guid.NewGuid(), SPConstants.AdminSiteName, identityType, farmUser, farmPassword, SPConstants.AdminSiteName, false, string.Empty, num, false, null, uriBuilder.Uri, valueOrDefault, true, sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.UserID, sqlConnectionStringBuilder.Password, null, true);
			if (!spwebApplication.IsPrebaked)
			{
				SPSite spsite = null;
				try
				{
					spsite = spwebApplication.Sites["/"];
				}
				catch
				{
					spsite = null;
				}
				if (spsite != null)
				{
					spsite.RootWeb.SiteLogoUrl = "/_layouts/15/images/siteIcon.png";
					spsite.RootWeb.SiteLogoDescription = string.Empty;
					spsite.RootWeb.Update();
				}
				else
				{
					string text = null;
					using (WindowsIdentity current = WindowsIdentity.GetCurrent())
					{
						text = current.Name;
					}
					spwebApplication.ContentDatabases[0].GetSiteCountFromDb(spwebApplication.ConfigurationDatabase);
					using (SPSite spsite2 = spwebApplication.Sites.Add(string.Empty, "$Resources:core,nav_CentralAdministrationHome;", null, (uint)SPGlobal.ServerCulture.LCID, 15, "CENTRALADMIN", text, null, null, null, null, null))
					{
						SPAdministrationWebApplication.CreateAdministratorsGroup(spsite2, farmUser);
						SPAdministrationWebApplication.EnsureContentApplicationSqlRole(spsite2.ContentDatabase);
						using (SPWeb rootWeb = spsite2.RootWeb)
						{
							HelpContextManager.SetAdminHelpPreferences(rootWeb);
							rootWeb.SiteLogoUrl = "/_layouts/15/images/siteIcon.png";
							rootWeb.SiteLogoDescription = string.Empty;
							rootWeb.Update();
						}
						spsite2.ActivateHelpCollection("WSSCentralAdmin");
					}
				}
			}
			return (SPAdministrationWebApplication)spwebApplication;
		}

		// Token: 0x06007301 RID: 29441 RVA: 0x0034EEC8 File Offset: 0x0034D0C8
		internal static void EnsureContentApplicationSqlRole(SPContentDatabase db)
		{
			ULS.SendTraceTag(959734628U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Ensuring that the sql role, {0}, exists in the administration content database, {1}.", new object[]
			{
				SPConstants.ContentApplicationSqlRole,
				SqlSession.GetConnectionStringForLogging(db.DatabaseConnectionString)
			});
			try
			{
				db.AddRole(SPConstants.ContentApplicationSqlRole);
			}
			catch (SqlException)
			{
				ULS.SendTraceTag(959734629U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "The sql role, {0}, could not be created in the configuration database.  This message may be expected if the role already exists.", new object[] { SPConstants.ContentApplicationSqlRole });
			}
			ULS.SendTraceTag(959734630U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some tables in the admin content database.", new object[] { SPConstants.ContentApplicationSqlRole });
			for (int i = 0; i < SPAdministrationWebApplication.s_AdminContentDbTablesUsedByContentApplications.GetLength(0); i++)
			{
				db.GrantTableAccess(SPConstants.ContentApplicationSqlRole, SPAdministrationWebApplication.s_AdminContentDbTablesUsedByContentApplications[i, 0], SPAdministrationWebApplication.s_AdminContentDbTablesUsedByContentApplications[i, 1]);
			}
			SPAdministrationWebApplication.GrantContentAppPoolRoleAccessToNVPTables(db);
			ULS.SendTraceTag(959734631U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some stored procedures in the admin content database.", new object[] { SPConstants.ContentApplicationSqlRole });
			foreach (string text in SPAdministrationWebApplication.s_AdminContentDbSprocsUsedByContentApplications)
			{
				db.GrantStoredProcedureAccess(SPConstants.ContentApplicationSqlRole, text);
			}
		}

		// Token: 0x06007302 RID: 29442 RVA: 0x0034F00C File Offset: 0x0034D20C
		public override void Provision()
		{
			SPWebServiceInstance localAdministration = SPWebServiceInstance.LocalAdministration;
			if (localAdministration.Status != SPObjectStatus.Provisioning && localAdministration.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(946614390U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning of the web application, {0}, has been bypassed because the service instance {1} has a status of {2}.", new object[]
				{
					this.ToString(),
					localAdministration.ToString(),
					localAdministration.Status.ToString()
				}) });
				return;
			}
			base.Provision();
			List<SPIisWebSite> localIisWebSites = base.GetLocalIisWebSites();
			foreach (SPIisWebSite spiisWebSite in localIisWebSites)
			{
				if (spiisWebSite != null)
				{
					ULS.SendTraceTag(946614391U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning the administration web application at iis instance {0} on the local machine.", new object[] { spiisWebSite.InstanceId }) });
					try
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer, true))
						{
							if (registryKey != null)
							{
								ULS.SendTraceTag(946614392U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Storing the instance id ({0}) of the admin site in the registry.", new object[] { spiisWebSite.InstanceId }) });
								registryKey.SetValue(SPConstants.AdminServerLocationName, spiisWebSite.InstanceId.ToString(CultureInfo.InvariantCulture), RegistryValueKind.String);
							}
						}
					}
					catch
					{
						ULS.SendTraceTag(1635149168U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The location of the administration site will not be explicitly set on this machine.  Backward compatibility code which relies on this may not function correctly.");
					}
					Uri uri = spiisWebSite.GetUrisFromBindings()[0];
					ULS.SendTraceTag(946614393U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Adding a new admin site uri, {0}, to the alternate url mappings for the admin web app.", new object[] { uri.OriginalString }) });
					base.AlternateUrls.Add(new SPAlternateUrl(uri, SPUrlZone.Default), true, false);
					spiisWebSite.Dispose();
					break;
				}
			}
		}

		// Token: 0x06007303 RID: 29443 RVA: 0x0034F28C File Offset: 0x0034D48C
		public override void Unprovision()
		{
			List<SPIisWebSite> localIisWebSites = base.GetLocalIisWebSites();
			foreach (SPIisWebSite spiisWebSite in localIisWebSites)
			{
				foreach (Uri uri in spiisWebSite.GetUrisFromBindings())
				{
					SPAlternateUrl spalternateUrl = new SPAlternateUrl(uri, SPUrlZone.Default);
					if (base.AlternateUrls.Contains(spalternateUrl) && !base.AlternateUrls.GetResponseUrl(SPUrlZone.Default, false).Equals(spalternateUrl))
					{
						base.AlternateUrls.Remove(spalternateUrl);
					}
				}
			}
			base.Unprovision();
			foreach (SPIisWebSite spiisWebSite2 in localIisWebSites)
			{
				spiisWebSite2.Unprovision();
				spiisWebSite2.Dispose();
			}
			this.CleanupAdminWebConfigs();
		}

		// Token: 0x06007304 RID: 29444 RVA: 0x0034F3A0 File Offset: 0x0034D5A0
		public static SPAdministrationWebApplication GetInstanceLocalToFarm(SPFarm farm)
		{
			if (farm != null && farm.Services != null)
			{
				SPWebService value = farm.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
				if (value != null)
				{
					return value.WebApplications.GetValue<SPAdministrationWebApplication>();
				}
			}
			return null;
		}

		// Token: 0x06007305 RID: 29445 RVA: 0x0034F3E8 File Offset: 0x0034D5E8
		public override void UpdateCredentials(string formerUsername)
		{
			ULS.SendTraceTag(946614394U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPAdministrationWebApplication.UpdateCredentials({0})", new object[] { formerUsername }) });
			if (SPUserUtility.VirtualAccountEnabled && base.ApplicationPool.CurrentIdentityType == IdentityType.ApplicationPoolIdentity)
			{
				ULS.SendTraceTag(34165981U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPAdministrationWebApplication is provisioned using virtual account. Skip updating timer service and wss writer service process identity.");
				return;
			}
			SPTimerService timerService = base.Farm.TimerService;
			if (timerService != null)
			{
				SPProcessIdentity processIdentity = timerService.ProcessIdentity;
				processIdentity.Username = base.ApplicationPool.Username;
				processIdentity.CurrentIdentityType = base.ApplicationPool.CurrentIdentityType;
				processIdentity.Update();
			}
			SPWriterService value = base.Farm.Services.GetValue<SPWriterService>(SPConstants.VssWriterServiceName);
			if (value != null)
			{
				SPProcessIdentity processIdentity2 = value.ProcessIdentity;
				processIdentity2.Username = base.ApplicationPool.Username;
				processIdentity2.CurrentIdentityType = base.ApplicationPool.CurrentIdentityType;
				processIdentity2.Update();
			}
			ULS.SendTraceTag(946614576U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPAdministrationWebApplication.UpdateCredentials" });
		}

		// Token: 0x06007306 RID: 29446 RVA: 0x0034F520 File Offset: 0x0034D720
		[Obsolete("The admin task list is obsolete.", false)]
		public bool AdministrativeTaskExists(string systemId)
		{
			if (string.IsNullOrEmpty(systemId))
			{
				throw new ArgumentNullException("systemId");
			}
			SPList administrativeTasks = this.AdministrativeTasks;
			if (administrativeTasks != null)
			{
				SPListItemCollection items = administrativeTasks.Items;
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					string text = (string)splistItem["SystemID"];
					if (!string.IsNullOrEmpty(text) && systemId.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06007307 RID: 29447 RVA: 0x0034F5C4 File Offset: 0x0034D7C4
		[Obsolete("The admin task list is obsolete.", false)]
		public SPListItem AddAdministrativeTask(string title, string description, int priority, string actionTitle, string actionUrl)
		{
			SPList administrativeTasks = this.AdministrativeTasks;
			if (administrativeTasks != null)
			{
				SPListItem splistItem = administrativeTasks.AddItem();
				splistItem["Title"] = title;
				splistItem["Description"] = description;
				splistItem["Priority"] = priority;
				splistItem["Action"] = actionUrl + ", " + actionTitle;
				splistItem.Update();
				return splistItem;
			}
			return null;
		}

		// Token: 0x06007308 RID: 29448 RVA: 0x0034F630 File Offset: 0x0034D830
		[Obsolete("The admin task list is obsolete.", false)]
		public void RemoveAdministrativeTask(string systemId)
		{
			if (string.IsNullOrEmpty(systemId))
			{
				throw new ArgumentNullException("systemId");
			}
			string text = string.Empty;
			try
			{
				SPList administrativeTasks = this.AdministrativeTasks;
				if (administrativeTasks != null)
				{
					SPListItemCollection items = administrativeTasks.GetItems(new string[] { "SystemID" });
					int num = 0;
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						text = (string)splistItem["SystemID"];
						if (!string.IsNullOrEmpty(text) && SPUtility.StsCompareStrings(systemId, text))
						{
							items.Delete(num);
							break;
						}
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959473779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The administration task with SystemId '{0}' could not be deleted. {1}", new object[] { text, ex.Message });
			}
		}

		// Token: 0x06007309 RID: 29449 RVA: 0x0034F73C File Offset: 0x0034D93C
		[Obsolete("The admin task list is obsolete.", false)]
		public void SwitchAdministrativeTasksView(string baseViewId)
		{
			string text = null;
			if (!string.IsNullOrEmpty(baseViewId))
			{
				SPViewCollection views = this.AdministrativeTasks.Views;
				foreach (object obj in views)
				{
					SPView spview = (SPView)obj;
					if (spview.BaseViewID.Equals(baseViewId, StringComparison.OrdinalIgnoreCase))
					{
						text = spview.InternalName;
						break;
					}
				}
			}
			SPSite spsite = null;
			SPWeb spweb = null;
			try
			{
				spsite = base.Sites["/"];
				if (spsite != null)
				{
					spweb = spsite.RootWeb;
					if (spweb != null)
					{
						SPLimitedWebPartManager limitedWebPartManager = spweb.GetLimitedWebPartManager(spsite.Url + "/default.aspx", PersonalizationScope.Shared);
						foreach (object obj2 in limitedWebPartManager.WebParts)
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj2;
							ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
							if (listViewWebPart != null && listViewWebPart.List.BaseTemplate == SPListTemplateType.AdminTasks)
							{
								uint num = 0U;
								uint num2 = 0U;
								limitedWebPartManager.WebPartManager.SPWebParts.ApplyViewToListWebPart(listViewWebPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture), listViewWebPart.ListName, text, 1U, out num, out num2);
								listViewWebPart.ViewGuid = listViewWebPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture);
								IListWebPart listWebPart = listViewWebPart;
								listWebPart.ViewFlags = (SPViewFlags)((ulong)num);
								listWebPart.ViewId = (int)num2;
								break;
							}
						}
					}
				}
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

		// Token: 0x0600730A RID: 29450 RVA: 0x0034F944 File Offset: 0x0034DB44
		[Obsolete("The admin task list is obsolete.", false)]
		public SPListItem EnsureSystemTask(string title, string description, int priority, string actionTitle, string actionUrl, string service, string systemId)
		{
			SPList administrativeTasks = this.AdministrativeTasks;
			if (administrativeTasks != null)
			{
				SPListItemCollection items = administrativeTasks.Items;
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(splistItem["SystemID"] as string, systemId))
					{
						return splistItem;
					}
				}
				SPListItem splistItem2 = items.Add();
				splistItem2["Title"] = title;
				splistItem2["Description"] = description;
				splistItem2["Priority"] = priority;
				splistItem2["Action"] = actionUrl + ", " + actionTitle;
				splistItem2["SystemID"] = systemId;
				splistItem2["Service"] = service;
				splistItem2["SystemTask"] = true;
				splistItem2.Update();
				return splistItem2;
			}
			return null;
		}

		// Token: 0x0600730B RID: 29451 RVA: 0x0034FA50 File Offset: 0x0034DC50
		public bool CurrentUserIsDelegatedAdministrator()
		{
			bool flag = false;
			SPGroup delegatedAdmins = SPCentralAdministrationAcl.DelegatedAdmins;
			if (delegatedAdmins != null && delegatedAdmins.ContainsCurrentUser)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600730C RID: 29452 RVA: 0x0034FA74 File Offset: 0x0034DC74
		public void GetEndOfSupportMessage(bool useHtml, out SPAdministrationWebApplication.SPEndOfSupportSeverityLevel endOfSupportSeverityLevel, out string endOfSupportMessage)
		{
			endOfSupportSeverityLevel = SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Default;
			DateTime dateTime = SPConstants.EndOfSupportDate.AddYears(-2);
			DateTime dateTime2 = SPConstants.EndOfSupportDate.AddMonths(-18);
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			string text = null;
			using (SPSite spsite = local.Sites["/"])
			{
				text = SPUtility.FormatDate(spsite.RootWeb, SPConstants.EndOfSupportDate, SPDateFormat.LongDate);
			}
			string text2 = string.Format(SPResource.GetString("EndOfSupportNotification_Message_Approaching", new object[0]), text);
			if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), dateTime) >= 0)
			{
				if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), dateTime2) < 0)
				{
					endOfSupportSeverityLevel = SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Attention;
				}
				else if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), SPConstants.EndOfSupportDate) < 0)
				{
					endOfSupportSeverityLevel = SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Warning;
				}
				else
				{
					endOfSupportSeverityLevel = SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Alert;
					text2 = string.Format(SPResource.GetString("EndOfSupportNotification_Message_Reached", new object[0]), text);
				}
			}
			if (useHtml)
			{
				endOfSupportMessage = string.Format("{0} <a href=\"{1}\">{2}</a>", SPHttpUtility.HtmlEncode(text2), SPConstants.EndOfSupportNotificationLink, SPHttpUtility.HtmlEncode(SPResource.GetString("EndOfSupportNotification_Learn_CentralAdmin", new object[0])));
				return;
			}
			string text3 = string.Format(SPResource.GetString("EndOfSupportNotification_Learn_PowerShell", new object[0]), SPConstants.EndOfSupportNotificationLink);
			endOfSupportMessage = string.Format("{0} {1}", text2, text3);
		}

		// Token: 0x0600730D RID: 29453 RVA: 0x0034FBE8 File Offset: 0x0034DDE8
		public void GetEndOfSupportSeverityLevelData(SPAdministrationWebApplication.SPEndOfSupportSeverityLevel endOfSupportSeverityLevel, out string color, out string endOfSupportSeverityLevelMessage)
		{
			switch (endOfSupportSeverityLevel)
			{
			case SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Attention:
				color = "blue";
				endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Attention", new object[0]);
				return;
			case SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Warning:
				color = "yellow";
				endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Warning", new object[0]);
				return;
			case SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Alert:
				color = "red";
				endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Alert", new object[0]);
				return;
			default:
				color = "green";
				endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Default", new object[0]);
				return;
			}
		}

		// Token: 0x0600730E RID: 29454 RVA: 0x0034FC74 File Offset: 0x0034DE74
		public void GetScsEndOfSupportMessage(bool useHtml, out SPAdministrationWebApplication.SPEndOfSupportSeverityLevel scsEndOfSupportSeverityLevel, out string endOfSupportMessage)
		{
			scsEndOfSupportSeverityLevel = SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Warning;
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			string text = null;
			using (SPSite spsite = local.Sites["/"])
			{
				text = SPUtility.FormatDate(spsite.RootWeb, SPConstants.ScsEndOfSupportDate, SPDateFormat.LongDate);
			}
			string text2 = string.Format(SPResource.GetString("ScsEndOfSupportNotification_Message_Approaching", new object[0]), text);
			if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), SPConstants.ScsEndOfSupportDate) >= 0)
			{
				scsEndOfSupportSeverityLevel = SPAdministrationWebApplication.SPEndOfSupportSeverityLevel.Alert;
			}
			if (useHtml)
			{
				endOfSupportMessage = string.Format("{0} <a href=\"{1}\">{2}</a>", SPHttpUtility.HtmlEncode(text2), SPConstants.ScsEndOfSupportNotificationLink, SPHttpUtility.HtmlEncode(SPResource.GetString("ScsEndOfSupportNotification_Learn_CentralAdmin", new object[0])));
				return;
			}
			string text3 = string.Format(SPResource.GetString("ScsEndOfSupportNotification_Learn_PowerShell", new object[0]), SPConstants.ScsEndOfSupportNotificationLink);
			endOfSupportMessage = string.Format("{0} {1}", text2, text3);
		}

		// Token: 0x0600730F RID: 29455 RVA: 0x0034FD64 File Offset: 0x0034DF64
		private static void GrantContentAppPoolRoleAccessToNVPTables(SPContentDatabase db)
		{
			List<string> list = new List<string>();
			using (SqlCommand sqlCommand = new SqlCommand("SELECT name FROM sys.tables WHERE name LIKE 'NameValuePair%'"))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetString(0));
					}
				}
			}
			foreach (string text in list)
			{
				db.GrantTableAccess(SPConstants.ContentApplicationSqlRole, text, "select");
			}
		}

		// Token: 0x06007310 RID: 29456 RVA: 0x0034FE24 File Offset: 0x0034E024
		private static void CreateAdministratorsGroup(SPSite site, string farmUser)
		{
			SPWeb rootWeb = site.RootWeb;
			SPGroupCollection siteGroups = rootWeb.SiteGroups;
			siteGroups.Add(SPConstants.FarmAdministratorsGroupId, site.Owner, site.Owner, SPResource.GetString("SharePointAdministratorsSiteGroupDescription", new object[0]));
			SPGroup spgroup = siteGroups[SPConstants.FarmAdministratorsGroupId];
			spgroup.Owner = spgroup;
			string value = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null).Translate(typeof(NTAccount)).Value;
			spgroup.AddUser(value, null, value, null);
			if (!string.IsNullOrEmpty(farmUser))
			{
				spgroup.AddUser(farmUser, null, farmUser, null);
			}
			spgroup.Update();
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(spgroup);
			sproleAssignment.RoleDefinitionBindings.Add(rootWeb.RoleDefinitions.GetByType(SPRoleType.Administrator));
			rootWeb.RoleAssignments.Add(sproleAssignment);
			rootWeb.AllProperties["vti_associategroups"] = spgroup.ID.ToString(NumberFormatInfo.InvariantInfo);
			rootWeb.AllProperties["vti_associateownergroup"] = spgroup.ID.ToString(NumberFormatInfo.InvariantInfo);
			rootWeb.Update();
		}

		// Token: 0x06007311 RID: 29457 RVA: 0x0034FF34 File Offset: 0x0034E134
		protected internal override void InstallFiles(DirectoryInfo virtualDirectoryPath, string validationKey, string decryptionKey)
		{
			string rootSetupPath = SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH);
			string rootSetupPath2 = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
			SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath2 + "\\adminweb.config"), new DirectoryInfo(rootSetupPath), null, null, false, true);
			SPAdministrationWebApplication.UpdateAdminWebConfigAuthorization();
			SPAdministrationWebApplication.CopyAdminAppDomainDirectories(virtualDirectoryPath, SPProvisioningAssistant.OverwriteSetting.Always);
			base.InstallFiles(virtualDirectoryPath, validationKey, decryptionKey);
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				using (new SPMonitoredScope("Merge adminweb.config"))
				{
					FileInfo fileInfo = new FileInfo(virtualDirectoryPath.ToString() + "\\web.config");
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(fileInfo.ToString());
					ULS.SendTraceTag(4318936U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPAdministrationWebApplication.InstallFiles: Merging admin web.config for file '{0}'.", new object[] { fileInfo.ToString() });
					SPAspConfigurationFile.MergeWebConfig(xmlDocument, "adminwebconfig.*.xml");
					xmlDocument.Save(fileInfo.ToString());
					return;
				}
			}
			ULS.SendTraceTag(4318937U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping web.config merge in IIS Blast mode.");
		}

		// Token: 0x06007312 RID: 29458 RVA: 0x00350040 File Offset: 0x0034E240
		internal static void CopyAdminAppDomainDirectories(DirectoryInfo virtualDirectoryPath, SPProvisioningAssistant.OverwriteSetting overwrite)
		{
			string text = virtualDirectoryPath.ToString();
			string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				string text2 = text + "\\App_GlobalResources";
				SPServer.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\AdminResources"), text2, SPAclGroupAccessLevel.WSSWPG_ReadExecute, false, overwrite);
				string text3 = text + "\\_app_bin";
				SPServer.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\AdminBin"), text3, SPAclGroupAccessLevel.AppBinFolder, false, overwrite);
				string rootSetupPath2 = SPAdministrationServiceUtilities.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH);
				SPAspSiteMapFile.Copy(rootSetupPath2, string.Empty, "admin.sitemap", text3, true, true);
			}
		}

		// Token: 0x06007313 RID: 29459 RVA: 0x003500D0 File Offset: 0x0034E2D0
		internal static void UpdateAdminWebConfigAuthorization()
		{
			string[] array = new string[]
			{
				SPAdministrationWebApplication.ADMIN_SETTINGS_PATH,
				SPAdministrationWebApplication.ADMIN_SOAP_PATH
			};
			foreach (string text in array)
			{
				string text2 = SPUtility.GetRootSetupPath(text) + "\\web.config";
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(text2);
				SPAspConfigurationFile.UpdateAuthorizationInWebConfigXmlDocument(xmlDocument, text2);
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					xmlDocument.Save(text2);
				}
				else
				{
					try
					{
						SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
						if (!administrationOperation.DoSaveXmlDocument(xmlDocument.InnerXml, text2))
						{
							throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", new object[] { text2 }));
						}
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
			}
		}

		// Token: 0x06007314 RID: 29460 RVA: 0x003501B0 File Offset: 0x0034E3B0
		private void CleanupAdminWebConfigs()
		{
			string[] array = new string[] { SPAdministrationWebApplication.ADMIN_SETTINGS_PATH };
			foreach (string text in array)
			{
				string text2 = SPUtility.GetRootSetupPath(text) + "\\web.config";
				try
				{
					File.Delete(text2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946614577U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The administration web.config file, {0}, could not be deleted. {1}", new object[] { text2, ex.Message });
				}
			}
		}

		// Token: 0x17002149 RID: 8521
		// (get) Token: 0x06007315 RID: 29461 RVA: 0x00350248 File Offset: 0x0034E448
		// (set) Token: 0x06007316 RID: 29462 RVA: 0x0035024F File Offset: 0x0034E44F
		string IBackupRestore.Name
		{
			get
			{
				return SPConstants.AdminSiteName;
			}
			set
			{
			}
		}

		// Token: 0x06007317 RID: 29463 RVA: 0x00350254 File Offset: 0x0034E454
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPAdministrationWebApplication spadministrationWebApplication = SPAdministrationWebApplication.Local;
			if (spadministrationWebApplication == null)
			{
				base.OnRestore(sender, info);
				spadministrationWebApplication = SPAdministrationWebApplication.Local;
			}
			Uri responseUri = spadministrationWebApplication.GetResponseUri(SPUrlZone.Default);
			string text = info.GetParameter("SPServer");
			string parameter = info.GetParameter("SPNewServer");
			if (!string.IsNullOrEmpty(parameter))
			{
				text = parameter;
			}
			Uri uri = new Uri(text);
			if (uri.Port != responseUri.Port)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("GetAdminPort", new object[] { uri.Port }));
				using (SPGlobalAdmin spglobalAdmin = new SPGlobalAdmin())
				{
					spglobalAdmin.SetAdminPort(uri.Port, uri.Scheme == Uri.UriSchemeHttps);
					return true;
				}
			}
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("GetAdminPort", new object[] { responseUri.Port }));
			return true;
		}

		// Token: 0x06007318 RID: 29464 RVA: 0x00350368 File Offset: 0x0034E568
		// Note: this type is marked as 'beforefieldinit'.
		static SPAdministrationWebApplication()
		{
			string[,] array = new string[10, 2];
			array[0, 0] = "AllUserData";
			array[0, 1] = "select";
			array[1, 0] = "AllDocs";
			array[1, 1] = "select";
			array[2, 0] = "AppPrincipals";
			array[2, 1] = "select";
			array[3, 0] = "Docs";
			array[3, 1] = "select";
			array[4, 0] = "DocsToStreams";
			array[4, 1] = "select";
			array[5, 0] = "StorageMetrics";
			array[5, 1] = "select";
			array[6, 0] = "TVF_Docs_Url";
			array[6, 1] = "select";
			array[7, 0] = "TVF_Webs_Id";
			array[7, 1] = "select";
			array[8, 0] = "UserData";
			array[8, 1] = "select";
			array[9, 0] = "versions";
			array[9, 1] = "select";
			SPAdministrationWebApplication.s_AdminContentDbTablesUsedByContentApplications = array;
			SPAdministrationWebApplication.s_AdminContentDbSprocsUsedByContentApplications = new string[]
			{
				"proc_EnumResourcesAtScope", "proc_EnumResourceValuesForAllLangs", "proc_FetchDocForHttpGet", "proc_GetTpWebMetaDataAndListMetaData", "proc_GetAuditMask", "proc_GetContainingList", "proc_GetListFields", "proc_GetListMetaDataAndEventReceivers", "proc_GetDocIdUrl", "proc_GetDocsMetaInfo",
				"proc_GetWebFeatureList", "proc_ListUrls", "proc_SecAddWebMembership", "proc_SecGetSiteGroupByTitle", "proc_SecGetUserAccountDirectoryPath", "proc_SecGetUserPermissionOnGroup", "proc_SecRefreshDynamicClaims", "proc_SecRefreshToken"
			};
			SPAdministrationWebApplication.ADMIN_SOAP_PATH = "16\\admisapi";
			SPAdministrationWebApplication.ADMIN_SETTINGS_PATH = "16\\template\\admin";
		}

		// Token: 0x040042A8 RID: 17064
		private const string ADMIN_RESOURCES_PATH = "AdminResources";

		// Token: 0x040042A9 RID: 17065
		private const string ADMIN_BIN_PATH = "AdminBin";

		// Token: 0x040042AA RID: 17066
		internal const string ADMIN_HELP_COLLECTION = "WSSCentralAdmin";

		// Token: 0x040042AB RID: 17067
		internal const string ADMIN_SITE_LOGO_URL = "/_layouts/15/images/siteIcon.png";

		// Token: 0x040042AC RID: 17068
		internal const string ADMIN_SITEMAP_NAME = "admin.sitemap";

		// Token: 0x040042AD RID: 17069
		private static readonly string[,] s_AdminContentDbTablesUsedByContentApplications;

		// Token: 0x040042AE RID: 17070
		private static readonly string[] s_AdminContentDbSprocsUsedByContentApplications;

		// Token: 0x040042AF RID: 17071
		internal static readonly string ADMIN_SOAP_PATH;

		// Token: 0x040042B0 RID: 17072
		internal static readonly string ADMIN_SETTINGS_PATH;

		// Token: 0x040042B1 RID: 17073
		[Persisted]
		private DateTime m_UpgradeJobSuccessTime = DateTime.MinValue;

		// Token: 0x040042B2 RID: 17074
		[Persisted]
		private bool m_StatusBarEnabled = true;

		// Token: 0x040042B3 RID: 17075
		[Persisted]
		private bool m_EndOfSupportNotificationHidden;

		// Token: 0x02000A87 RID: 2695
		public enum SPEndOfSupportSeverityLevel
		{
			// Token: 0x040042B5 RID: 17077
			Default,
			// Token: 0x040042B6 RID: 17078
			Attention,
			// Token: 0x040042B7 RID: 17079
			Warning,
			// Token: 0x040042B8 RID: 17080
			Alert
		}
	}
}
