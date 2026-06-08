using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009CE RID: 2510
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteAdministration : IDisposable
	{
		// Token: 0x17001D5F RID: 7519
		// (get) Token: 0x060067B1 RID: 26545 RVA: 0x0030E5DC File Offset: 0x0030C7DC
		// (set) Token: 0x060067B2 RID: 26546 RVA: 0x0030E5EE File Offset: 0x0030C7EE
		public string OwnerLoginName
		{
			get
			{
				return this.m_Site.Owner.LoginName;
			}
			set
			{
				this.SetOwnerLoginName(value, false);
			}
		}

		// Token: 0x060067B3 RID: 26547 RVA: 0x0030E5F8 File Offset: 0x0030C7F8
		internal void SetOwnerLoginName(string value, bool isSiteMasterClone = false)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new SPException(SPResource.GetString("OwnerNotSpecified", new object[0]));
			}
			string text = string.Empty;
			try
			{
				text = this.m_Site.Owner.LoginName;
			}
			catch (SPException)
			{
			}
			SPUser spuser = this.m_Site.RootWeb.EnsureUser(value);
			this.m_Site.SetOwner(spuser, isSiteMasterClone);
			if (!this.m_Site.Owner.LoginName.Equals(text))
			{
				string name = WindowsIdentity.GetCurrent().Name;
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "Url", this.Url },
					{ "PreviousAdmin", text }
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Owner.Update", value, dictionary);
				ULSEvent.eventULS6606.Send(name, SPResource.GetString("SiteOwnerReleasedEvent", new object[] { text, this.Url }));
				ULSEvent.eventULS6607.Send(name, SPResource.GetString("SiteOwnerGrantedEvent", new object[]
				{
					this.m_Site.Owner.LoginName,
					this.Url
				}));
			}
		}

		// Token: 0x17001D60 RID: 7520
		// (get) Token: 0x060067B4 RID: 26548 RVA: 0x0030E734 File Offset: 0x0030C934
		public string OwnerEmail
		{
			get
			{
				return this.GetSiteOwnerEmail();
			}
		}

		// Token: 0x17001D61 RID: 7521
		// (get) Token: 0x060067B5 RID: 26549 RVA: 0x0030E73C File Offset: 0x0030C93C
		public string OwnerDisplayName
		{
			get
			{
				return this.m_Site.Owner.Name;
			}
		}

		// Token: 0x17001D62 RID: 7522
		// (get) Token: 0x060067B6 RID: 26550 RVA: 0x0030E750 File Offset: 0x0030C950
		// (set) Token: 0x060067B7 RID: 26551 RVA: 0x0030E782 File Offset: 0x0030C982
		public string SecondaryContactLoginName
		{
			get
			{
				string text = string.Empty;
				if (this.m_Site.SecondaryContact != null)
				{
					text = this.m_Site.SecondaryContact.LoginName;
				}
				return text;
			}
			set
			{
				this.SetSecondaryContactLoginName(value, false);
			}
		}

		// Token: 0x060067B8 RID: 26552 RVA: 0x0030E78C File Offset: 0x0030C98C
		internal void SetSecondaryContactLoginName(string value, bool isSiteMasterClone = false)
		{
			string text = string.Empty;
			try
			{
				if (this.m_Site.SecondaryContact != null)
				{
					text = this.m_Site.SecondaryContact.LoginName;
				}
			}
			catch (SPException)
			{
			}
			if (value != null && value.Trim().Length != 0)
			{
				SPUser spuser = this.m_Site.RootWeb.EnsureUser(value);
				this.m_Site.SetSecondaryContact(spuser, isSiteMasterClone);
			}
			else
			{
				this.m_Site.SecondaryContact = null;
			}
			string name = WindowsIdentity.GetCurrent().Name;
			if (text.Length > 0 && (this.m_Site.SecondaryContact == null || !this.m_Site.SecondaryContact.LoginName.Equals(text)))
			{
				ULSEvent.eventULS6608.Send(name, SPResource.GetString("SiteSecondaryOwnerReleasedEvent", new object[] { text, this.Url }));
			}
			if (this.m_Site.SecondaryContact != null && !this.m_Site.SecondaryContact.LoginName.Equals(text))
			{
				ULSEvent.eventULS6609.Send(name, SPResource.GetString("SiteSecondaryOwnerGrantedEvent", new object[]
				{
					this.m_Site.SecondaryContact.LoginName,
					this.Url
				}));
			}
			if (text != value)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "Url", this.Url },
					{
						"Previous",
						Convert.ToString(text)
					}
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.SecondContact.Update", Convert.ToString(value), dictionary);
			}
		}

		// Token: 0x17001D63 RID: 7523
		// (get) Token: 0x060067B9 RID: 26553 RVA: 0x0030E920 File Offset: 0x0030CB20
		public string SecondaryContactEmail
		{
			get
			{
				if (this.m_Site.SecondaryContact != null)
				{
					return this.m_Site.SecondaryContact.Email;
				}
				return string.Empty;
			}
		}

		// Token: 0x17001D64 RID: 7524
		// (get) Token: 0x060067BA RID: 26554 RVA: 0x0030E945 File Offset: 0x0030CB45
		public string SecondaryContactDisplayName
		{
			get
			{
				if (this.m_Site.SecondaryContact != null)
				{
					return this.m_Site.SecondaryContact.Name;
				}
				return string.Empty;
			}
		}

		// Token: 0x17001D65 RID: 7525
		// (get) Token: 0x060067BB RID: 26555 RVA: 0x0030E96A File Offset: 0x0030CB6A
		public string Url
		{
			get
			{
				return this.m_Site.RootWeb.Url;
			}
		}

		// Token: 0x17001D66 RID: 7526
		// (get) Token: 0x060067BC RID: 26556 RVA: 0x0030E97C File Offset: 0x0030CB7C
		public string Title
		{
			get
			{
				return this.m_Site.RootWeb.Title;
			}
		}

		// Token: 0x17001D67 RID: 7527
		// (get) Token: 0x060067BD RID: 26557 RVA: 0x0030E98E File Offset: 0x0030CB8E
		public string Description
		{
			get
			{
				return this.m_Site.RootWeb.Description;
			}
		}

		// Token: 0x17001D68 RID: 7528
		// (get) Token: 0x060067BE RID: 26558 RVA: 0x0030E9A0 File Offset: 0x0030CBA0
		public long DiskUsed
		{
			get
			{
				return this.m_Site.Usage.Storage;
			}
		}

		// Token: 0x17001D69 RID: 7529
		// (get) Token: 0x060067BF RID: 26559 RVA: 0x0030E9B2 File Offset: 0x0030CBB2
		public double CurrentResourceUsage
		{
			get
			{
				return this.m_Site.CurrentResourceUsage;
			}
		}

		// Token: 0x17001D6A RID: 7530
		// (get) Token: 0x060067C0 RID: 26560 RVA: 0x0030E9BF File Offset: 0x0030CBBF
		public double AverageResourceUsage
		{
			get
			{
				return this.m_Site.AverageResourceUsage;
			}
		}

		// Token: 0x17001D6B RID: 7531
		// (get) Token: 0x060067C1 RID: 26561 RVA: 0x0030E9CC File Offset: 0x0030CBCC
		// (set) Token: 0x060067C2 RID: 26562 RVA: 0x0030E9D9 File Offset: 0x0030CBD9
		public bool ReadLocked
		{
			get
			{
				return this.m_Site.IsReadLocked;
			}
			set
			{
				this.m_Site.IsReadLocked = value;
			}
		}

		// Token: 0x17001D6C RID: 7532
		// (get) Token: 0x060067C3 RID: 26563 RVA: 0x0030E9E7 File Offset: 0x0030CBE7
		// (set) Token: 0x060067C4 RID: 26564 RVA: 0x0030E9F4 File Offset: 0x0030CBF4
		public bool WriteLocked
		{
			get
			{
				return this.m_Site.WriteLocked;
			}
			set
			{
				this.m_Site.WriteLocked = value;
			}
		}

		// Token: 0x17001D6D RID: 7533
		// (get) Token: 0x060067C5 RID: 26565 RVA: 0x0030EA02 File Offset: 0x0030CC02
		// (set) Token: 0x060067C6 RID: 26566 RVA: 0x0030EA0F File Offset: 0x0030CC0F
		public bool ReadOnly
		{
			get
			{
				return this.m_Site.ReadOnly;
			}
			set
			{
				this.m_Site.ReadOnly = value;
			}
		}

		// Token: 0x17001D6E RID: 7534
		// (get) Token: 0x060067C7 RID: 26567 RVA: 0x0030EA1D File Offset: 0x0030CC1D
		internal bool MaintenanceMode
		{
			get
			{
				return this.m_Site.MaintenanceMode;
			}
		}

		// Token: 0x17001D6F RID: 7535
		// (get) Token: 0x060067C8 RID: 26568 RVA: 0x0030EA2A File Offset: 0x0030CC2A
		// (set) Token: 0x060067C9 RID: 26569 RVA: 0x0030EA37 File Offset: 0x0030CC37
		internal bool Archived
		{
			get
			{
				return this.m_Site.Archived;
			}
			set
			{
				this.m_Site.Archived = value;
			}
		}

		// Token: 0x17001D70 RID: 7536
		// (get) Token: 0x060067CA RID: 26570 RVA: 0x0030EA45 File Offset: 0x0030CC45
		// (set) Token: 0x060067CB RID: 26571 RVA: 0x0030EA52 File Offset: 0x0030CC52
		internal bool ReadOnlyMode
		{
			get
			{
				return this.m_Site.ReadOnlyMode;
			}
			set
			{
				this.m_Site.ReadOnlyMode = value;
			}
		}

		// Token: 0x17001D71 RID: 7537
		// (get) Token: 0x060067CC RID: 26572 RVA: 0x0030EA60 File Offset: 0x0030CC60
		// (set) Token: 0x060067CD RID: 26573 RVA: 0x0030EA6D File Offset: 0x0030CC6D
		public string LockIssue
		{
			get
			{
				return this.m_Site.LockIssue;
			}
			set
			{
				this.m_Site.LockIssue = value;
			}
		}

		// Token: 0x17001D72 RID: 7538
		// (get) Token: 0x060067CE RID: 26574 RVA: 0x0030EA7B File Offset: 0x0030CC7B
		// (set) Token: 0x060067CF RID: 26575 RVA: 0x0030EA88 File Offset: 0x0030CC88
		public SPQuota Quota
		{
			get
			{
				return this.m_Site.Quota;
			}
			set
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (this.m_Site.Quota != null && value != null && this.m_Site.Quota != value)
				{
					dictionary["QuotaID"] = Convert.ToString(value.QuotaID);
					if (this.m_Site.Quota.StorageMaximumLevel != value.StorageMaximumLevel)
					{
						dictionary["StorageMaximumLevel"] = Convert.ToString(value.StorageMaximumLevel);
					}
					if (this.m_Site.Quota.StorageWarningLevel != value.StorageWarningLevel)
					{
						dictionary["StorageWarningLevel"] = Convert.ToString(value.StorageWarningLevel);
					}
					if (this.m_Site.Quota.UserCodeMaximumLevel != value.UserCodeMaximumLevel)
					{
						dictionary["UserCodeMaximumLevel"] = Convert.ToString(value.UserCodeMaximumLevel);
					}
					if (this.m_Site.Quota.UserCodeWarningLevel != value.UserCodeWarningLevel)
					{
						dictionary["UserCodeWarningLevel"] = Convert.ToString(value.UserCodeWarningLevel);
					}
				}
				else if (this.m_Site.Quota != null && value == null)
				{
					dictionary["QuotaSetToNull"] = "true";
				}
				else if (this.m_Site.Quota == null && value != null)
				{
					dictionary["QuotaID"] = Convert.ToString(value.QuotaID);
					dictionary["StorageMaximumLevel"] = Convert.ToString(value.StorageMaximumLevel);
					dictionary["StorageWarningLevel"] = Convert.ToString(value.StorageWarningLevel);
					dictionary["UserCodeMaximumLevel"] = Convert.ToString(value.UserCodeMaximumLevel);
					dictionary["UserCodeWarningLevel"] = Convert.ToString(value.UserCodeWarningLevel);
				}
				if (dictionary.Count > 1)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Quota.Update", this.Url, dictionary);
				}
				this.m_Site.Quota = value;
			}
		}

		// Token: 0x17001D73 RID: 7539
		// (get) Token: 0x060067D0 RID: 26576 RVA: 0x0030EC5E File Offset: 0x0030CE5E
		public SPSiteSubscription SiteSubscription
		{
			get
			{
				return this.m_Site.SiteSubscription;
			}
		}

		// Token: 0x17001D74 RID: 7540
		// (get) Token: 0x060067D1 RID: 26577 RVA: 0x0030EC6B File Offset: 0x0030CE6B
		public int UsersCount
		{
			get
			{
				return this.m_Site.RootWeb.SiteUsers.Count;
			}
		}

		// Token: 0x17001D75 RID: 7541
		// (get) Token: 0x060067D2 RID: 26578 RVA: 0x0030EC82 File Offset: 0x0030CE82
		// (set) Token: 0x060067D3 RID: 26579 RVA: 0x0030EC8F File Offset: 0x0030CE8F
		public SPAdministrationSiteType AdministrationSiteType
		{
			get
			{
				return this.m_Site.AdministrationSiteType;
			}
			set
			{
				this.m_Site.AdministrationSiteType = value;
			}
		}

		// Token: 0x17001D76 RID: 7542
		// (get) Token: 0x060067D4 RID: 26580 RVA: 0x0030EC9D File Offset: 0x0030CE9D
		// (set) Token: 0x060067D5 RID: 26581 RVA: 0x0030ECAA File Offset: 0x0030CEAA
		public bool AllowSelfServiceUpgrade
		{
			get
			{
				return this.m_Site.AllowSelfServiceUpgrade;
			}
			set
			{
				this.m_Site.AllowSelfServiceUpgrade = value;
			}
		}

		// Token: 0x17001D77 RID: 7543
		// (get) Token: 0x060067D6 RID: 26582 RVA: 0x0030ECB8 File Offset: 0x0030CEB8
		// (set) Token: 0x060067D7 RID: 26583 RVA: 0x0030ECC5 File Offset: 0x0030CEC5
		public bool InheritAllowSelfServiceUpgradeSetting
		{
			get
			{
				return this.m_Site.InheritAllowSelfServiceUpgradeSetting;
			}
			set
			{
				this.m_Site.InheritAllowSelfServiceUpgradeSetting = value;
			}
		}

		// Token: 0x17001D78 RID: 7544
		// (get) Token: 0x060067D8 RID: 26584 RVA: 0x0030ECD3 File Offset: 0x0030CED3
		internal SPWeb RootWeb
		{
			get
			{
				return this.m_Site.RootWeb;
			}
		}

		// Token: 0x17001D79 RID: 7545
		// (get) Token: 0x060067D9 RID: 26585 RVA: 0x0030ECE0 File Offset: 0x0030CEE0
		internal SPSite Site
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x17001D7A RID: 7546
		// (get) Token: 0x060067DA RID: 26586 RVA: 0x0030ECE8 File Offset: 0x0030CEE8
		internal SPWebApplication WebApplication
		{
			get
			{
				return this.m_Site.WebApplication;
			}
		}

		// Token: 0x17001D7B RID: 7547
		// (get) Token: 0x060067DB RID: 26587 RVA: 0x0030ECF5 File Offset: 0x0030CEF5
		internal SPContentDatabase ContentDatabase
		{
			get
			{
				return this.m_Site.ContentDatabase;
			}
		}

		// Token: 0x17001D7C RID: 7548
		// (get) Token: 0x060067DC RID: 26588 RVA: 0x0030ED02 File Offset: 0x0030CF02
		internal Guid Id
		{
			get
			{
				return this.m_Site.ID;
			}
		}

		// Token: 0x17001D7D RID: 7549
		// (get) Token: 0x060067DD RID: 26589 RVA: 0x0030ED10 File Offset: 0x0030CF10
		internal bool Exists
		{
			get
			{
				try
				{
					string url = this.Url;
				}
				catch
				{
					return false;
				}
				return true;
			}
		}

		// Token: 0x060067DE RID: 26590 RVA: 0x0030ED40 File Offset: 0x0030CF40
		public SPSiteAdministration(string url)
			: this(new SPSite(url))
		{
		}

		// Token: 0x060067DF RID: 26591 RVA: 0x0030ED4E File Offset: 0x0030CF4E
		public SPSiteAdministration(Guid siteId)
			: this(new SPSite(siteId))
		{
		}

		// Token: 0x060067E0 RID: 26592 RVA: 0x0030ED5C File Offset: 0x0030CF5C
		internal SPSiteAdministration(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_Site = site;
			if (!this.m_Site.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				return;
			}
			this.m_Site.AdministratorOperationMode = true;
		}

		// Token: 0x060067E1 RID: 26593 RVA: 0x0030EDA8 File Offset: 0x0030CFA8
		internal SPSiteAdministration(SPContentDatabase contentDatabase, string serverUri)
			: this(contentDatabase.Sites[serverUri])
		{
		}

		// Token: 0x060067E2 RID: 26594 RVA: 0x0030EDBC File Offset: 0x0030CFBC
		public void AddWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
		{
			this.m_Site.AllWebs.Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
		}

		// Token: 0x060067E3 RID: 26595 RVA: 0x0030EDDC File Offset: 0x0030CFDC
		internal void AddWeb(string strFullWebUrl, string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
		{
			this.m_Site.AllWebs.Add(strFullWebUrl, strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
		}

		// Token: 0x060067E4 RID: 26596 RVA: 0x0030EE07 File Offset: 0x0030D007
		public void ApplyWebTemplate(string strWebTemplate)
		{
			this.m_Site.RootWeb.ApplyWebTemplate(strWebTemplate);
		}

		// Token: 0x17001D7E RID: 7550
		// (get) Token: 0x060067E5 RID: 26597 RVA: 0x0030EE1A File Offset: 0x0030D01A
		public bool RootWebProvisioned
		{
			get
			{
				return this.m_Site.RootWeb.Provisioned;
			}
		}

		// Token: 0x17001D7F RID: 7551
		// (get) Token: 0x060067E6 RID: 26598 RVA: 0x0030EE2C File Offset: 0x0030D02C
		public string RootWebTemplate
		{
			get
			{
				return this.m_Site.RootWeb.WebTemplate;
			}
		}

		// Token: 0x060067E7 RID: 26599 RVA: 0x0030EE3E File Offset: 0x0030D03E
		public void Delete()
		{
			this.m_Site.Delete();
		}

		// Token: 0x060067E8 RID: 26600 RVA: 0x0030EE4B File Offset: 0x0030D04B
		public void Delete(bool bDeleteADAccounts)
		{
			this.m_Site.Delete(bDeleteADAccounts);
		}

		// Token: 0x060067E9 RID: 26601 RVA: 0x0030EE59 File Offset: 0x0030D059
		public void Delete(bool deleteADAccounts, bool gradualDelete)
		{
			this.m_Site.Delete(deleteADAccounts, gradualDelete);
		}

		// Token: 0x060067EA RID: 26602 RVA: 0x0030EE68 File Offset: 0x0030D068
		internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteForMigration)
		{
			this.m_Site.Delete(deleteADAccounts, gradualDelete, deleteForMigration);
		}

		// Token: 0x060067EB RID: 26603 RVA: 0x0030EE78 File Offset: 0x0030D078
		internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteForMigration, bool checkComplianceFlags)
		{
			this.m_Site.Delete(deleteADAccounts, gradualDelete, deleteForMigration, checkComplianceFlags);
		}

		// Token: 0x060067EC RID: 26604 RVA: 0x0030EE8A File Offset: 0x0030D08A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this.m_Site != null)
			{
				this.m_Site.Dispose();
				this.m_Site = null;
			}
		}

		// Token: 0x060067ED RID: 26605 RVA: 0x0030EEA6 File Offset: 0x0030D0A6
		internal void RecycleBinDeleteAll()
		{
			this.m_Site.RecycleBin.DeleteAll();
		}

		// Token: 0x060067EE RID: 26606 RVA: 0x0030EEB8 File Offset: 0x0030D0B8
		public void CreatePreviewSPSite(bool upgrade, bool sendemail)
		{
			SPPreviewSitesManager.RequestNewPreviewSite(this.m_Site, upgrade, sendemail);
		}

		// Token: 0x060067EF RID: 26607 RVA: 0x0030EEC7 File Offset: 0x0030D0C7
		public void ClearMaintenanceMode()
		{
			if (this.m_Site.MaintenanceMode)
			{
				this.m_Site.MaintenanceMode = false;
			}
		}

		// Token: 0x060067F0 RID: 26608 RVA: 0x0030EEE4 File Offset: 0x0030D0E4
		private string GetSiteOwnerEmail()
		{
			string text = string.Empty;
			try
			{
				if (this.m_Site.Owner != null)
				{
					text = this.m_Site.Owner.Email;
				}
				if (!SPSiteAdministration.IsValidEmail(text))
				{
					text = string.Empty;
					SPUser owner = this.m_Site.GetOwner(true);
					if (owner != null)
					{
						text = owner.EmailWithFallback;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25797842U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetSiteOwnerEmail: Exception getting OwnerEmail for Site [Id={0}]: {1}.", new object[]
				{
					this.m_Site.ID,
					ex.Message
				});
			}
			ULS.SendTraceTag(25797843U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetSiteOwnerEmail: Returning [{0}] for Site [Id={0}].", new object[]
			{
				text,
				this.m_Site.ID
			});
			return text;
		}

		// Token: 0x060067F1 RID: 26609 RVA: 0x0030EFC4 File Offset: 0x0030D1C4
		private static bool IsValidEmail(string email)
		{
			bool flag = false;
			if (!string.IsNullOrWhiteSpace(email))
			{
				try
				{
					MailAddress mailAddress = new MailAddress(email);
					flag = string.Equals(mailAddress.Address, email, StringComparison.OrdinalIgnoreCase);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25797844U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception converting [{0}] to MailAddress: {1}.", new object[] { email, ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x04003DA5 RID: 15781
		private SPSite m_Site;
	}
}
