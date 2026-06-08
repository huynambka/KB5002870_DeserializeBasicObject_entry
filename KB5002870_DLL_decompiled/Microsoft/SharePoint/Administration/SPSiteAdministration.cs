using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteAdministration : IDisposable
{
	private SPSite m_Site;

	public string OwnerLoginName
	{
		get
		{
			return m_Site.Owner.LoginName;
		}
		set
		{
			SetOwnerLoginName(value);
		}
	}

	public string OwnerEmail => GetSiteOwnerEmail();

	public string OwnerDisplayName => m_Site.Owner.Name;

	public string SecondaryContactLoginName
	{
		get
		{
			string result = string.Empty;
			if (m_Site.SecondaryContact != null)
			{
				result = m_Site.SecondaryContact.LoginName;
			}
			return result;
		}
		set
		{
			SetSecondaryContactLoginName(value);
		}
	}

	public string SecondaryContactEmail
	{
		get
		{
			if (m_Site.SecondaryContact != null)
			{
				return m_Site.SecondaryContact.Email;
			}
			return string.Empty;
		}
	}

	public string SecondaryContactDisplayName
	{
		get
		{
			if (m_Site.SecondaryContact != null)
			{
				return m_Site.SecondaryContact.Name;
			}
			return string.Empty;
		}
	}

	public string Url => m_Site.RootWeb.Url;

	public string Title => m_Site.RootWeb.Title;

	public string Description => m_Site.RootWeb.Description;

	public long DiskUsed => m_Site.Usage.Storage;

	public double CurrentResourceUsage => m_Site.CurrentResourceUsage;

	public double AverageResourceUsage => m_Site.AverageResourceUsage;

	public bool ReadLocked
	{
		get
		{
			return m_Site.IsReadLocked;
		}
		set
		{
			m_Site.IsReadLocked = value;
		}
	}

	public bool WriteLocked
	{
		get
		{
			return m_Site.WriteLocked;
		}
		set
		{
			m_Site.WriteLocked = value;
		}
	}

	public bool ReadOnly
	{
		get
		{
			return m_Site.ReadOnly;
		}
		set
		{
			m_Site.ReadOnly = value;
		}
	}

	internal bool MaintenanceMode => m_Site.MaintenanceMode;

	internal bool Archived
	{
		get
		{
			return m_Site.Archived;
		}
		set
		{
			m_Site.Archived = value;
		}
	}

	internal bool ReadOnlyMode
	{
		get
		{
			return m_Site.ReadOnlyMode;
		}
		set
		{
			m_Site.ReadOnlyMode = value;
		}
	}

	public string LockIssue
	{
		get
		{
			return m_Site.LockIssue;
		}
		set
		{
			m_Site.LockIssue = value;
		}
	}

	public SPQuota Quota
	{
		get
		{
			return m_Site.Quota;
		}
		set
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (m_Site.Quota != null && value != null && m_Site.Quota != value)
			{
				dictionary["QuotaID"] = Convert.ToString(value.QuotaID);
				if (m_Site.Quota.StorageMaximumLevel != value.StorageMaximumLevel)
				{
					dictionary["StorageMaximumLevel"] = Convert.ToString(value.StorageMaximumLevel);
				}
				if (m_Site.Quota.StorageWarningLevel != value.StorageWarningLevel)
				{
					dictionary["StorageWarningLevel"] = Convert.ToString(value.StorageWarningLevel);
				}
				if (m_Site.Quota.UserCodeMaximumLevel != value.UserCodeMaximumLevel)
				{
					dictionary["UserCodeMaximumLevel"] = Convert.ToString(value.UserCodeMaximumLevel);
				}
				if (m_Site.Quota.UserCodeWarningLevel != value.UserCodeWarningLevel)
				{
					dictionary["UserCodeWarningLevel"] = Convert.ToString(value.UserCodeWarningLevel);
				}
			}
			else if (m_Site.Quota != null && value == null)
			{
				dictionary["QuotaSetToNull"] = "true";
			}
			else if (m_Site.Quota == null && value != null)
			{
				dictionary["QuotaID"] = Convert.ToString(value.QuotaID);
				dictionary["StorageMaximumLevel"] = Convert.ToString(value.StorageMaximumLevel);
				dictionary["StorageWarningLevel"] = Convert.ToString(value.StorageWarningLevel);
				dictionary["UserCodeMaximumLevel"] = Convert.ToString(value.UserCodeMaximumLevel);
				dictionary["UserCodeWarningLevel"] = Convert.ToString(value.UserCodeWarningLevel);
			}
			if (dictionary.Count > 1)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Quota.Update", Url, dictionary);
			}
			m_Site.Quota = value;
		}
	}

	public SPSiteSubscription SiteSubscription => m_Site.SiteSubscription;

	public int UsersCount => m_Site.RootWeb.SiteUsers.Count;

	public SPAdministrationSiteType AdministrationSiteType
	{
		get
		{
			return m_Site.AdministrationSiteType;
		}
		set
		{
			m_Site.AdministrationSiteType = value;
		}
	}

	public bool AllowSelfServiceUpgrade
	{
		get
		{
			return m_Site.AllowSelfServiceUpgrade;
		}
		set
		{
			m_Site.AllowSelfServiceUpgrade = value;
		}
	}

	public bool InheritAllowSelfServiceUpgradeSetting
	{
		get
		{
			return m_Site.InheritAllowSelfServiceUpgradeSetting;
		}
		set
		{
			m_Site.InheritAllowSelfServiceUpgradeSetting = value;
		}
	}

	internal SPWeb RootWeb => m_Site.RootWeb;

	internal SPSite Site => m_Site;

	internal SPWebApplication WebApplication => m_Site.WebApplication;

	internal SPContentDatabase ContentDatabase => m_Site.ContentDatabase;

	internal Guid Id => m_Site.ID;

	internal bool Exists
	{
		get
		{
			try
			{
				_ = Url;
			}
			catch
			{
				return false;
			}
			return true;
		}
	}

	public bool RootWebProvisioned => m_Site.RootWeb.Provisioned;

	public string RootWebTemplate => m_Site.RootWeb.WebTemplate;

	internal void SetOwnerLoginName(string value, bool isSiteMasterClone = false)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new SPException(SPResource.GetString("OwnerNotSpecified"));
		}
		string text = string.Empty;
		try
		{
			text = m_Site.Owner.LoginName;
		}
		catch (SPException)
		{
		}
		SPUser value2 = m_Site.RootWeb.EnsureUser(value);
		m_Site.SetOwner(value2, isSiteMasterClone);
		if (!m_Site.Owner.LoginName.Equals(text))
		{
			string name = WindowsIdentity.GetCurrent().Name;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Url", Url);
			dictionary.Add("PreviousAdmin", text);
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Owner.Update", value, details);
			ULSEvent.eventULS6606.Send(name, SPResource.GetString("SiteOwnerReleasedEvent", text, Url));
			ULSEvent.eventULS6607.Send(name, SPResource.GetString("SiteOwnerGrantedEvent", m_Site.Owner.LoginName, Url));
		}
	}

	internal void SetSecondaryContactLoginName(string value, bool isSiteMasterClone = false)
	{
		string text = string.Empty;
		try
		{
			if (m_Site.SecondaryContact != null)
			{
				text = m_Site.SecondaryContact.LoginName;
			}
		}
		catch (SPException)
		{
		}
		if (value != null && value.Trim().Length != 0)
		{
			SPUser value2 = m_Site.RootWeb.EnsureUser(value);
			m_Site.SetSecondaryContact(value2, isSiteMasterClone);
		}
		else
		{
			m_Site.SecondaryContact = null;
		}
		string name = WindowsIdentity.GetCurrent().Name;
		if (text.Length > 0 && (m_Site.SecondaryContact == null || !m_Site.SecondaryContact.LoginName.Equals(text)))
		{
			ULSEvent.eventULS6608.Send(name, SPResource.GetString("SiteSecondaryOwnerReleasedEvent", text, Url));
		}
		if (m_Site.SecondaryContact != null && !m_Site.SecondaryContact.LoginName.Equals(text))
		{
			ULSEvent.eventULS6609.Send(name, SPResource.GetString("SiteSecondaryOwnerGrantedEvent", m_Site.SecondaryContact.LoginName, Url));
		}
		if (text != value)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Url", Url);
			dictionary.Add("Previous", Convert.ToString(text));
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.SecondContact.Update", Convert.ToString(value), details);
		}
	}

	public SPSiteAdministration(string url)
		: this(new SPSite(url))
	{
	}

	public SPSiteAdministration(Guid siteId)
		: this(new SPSite(siteId))
	{
	}

	internal SPSiteAdministration(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_Site = site;
		if (m_Site.WebApplication.Farm.CurrentUserIsAdministrator())
		{
			m_Site.AdministratorOperationMode = true;
		}
	}

	internal SPSiteAdministration(SPContentDatabase contentDatabase, string serverUri)
		: this(contentDatabase.Sites[serverUri])
	{
	}

	public void AddWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
	{
		m_Site.AllWebs.Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
	}

	internal void AddWeb(string strFullWebUrl, string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
	{
		m_Site.AllWebs.Add(strFullWebUrl, strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
	}

	public void ApplyWebTemplate(string strWebTemplate)
	{
		m_Site.RootWeb.ApplyWebTemplate(strWebTemplate);
	}

	public void Delete()
	{
		m_Site.Delete();
	}

	public void Delete(bool bDeleteADAccounts)
	{
		m_Site.Delete(bDeleteADAccounts);
	}

	public void Delete(bool deleteADAccounts, bool gradualDelete)
	{
		m_Site.Delete(deleteADAccounts, gradualDelete);
	}

	internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteForMigration)
	{
		m_Site.Delete(deleteADAccounts, gradualDelete, deleteForMigration);
	}

	internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteForMigration, bool checkComplianceFlags)
	{
		m_Site.Delete(deleteADAccounts, gradualDelete, deleteForMigration, checkComplianceFlags);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (m_Site != null)
		{
			m_Site.Dispose();
			m_Site = null;
		}
	}

	internal void RecycleBinDeleteAll()
	{
		m_Site.RecycleBin.DeleteAll();
	}

	public void CreatePreviewSPSite(bool upgrade, bool sendemail)
	{
		SPPreviewSitesManager.RequestNewPreviewSite(m_Site, upgrade, sendemail);
	}

	public void ClearMaintenanceMode()
	{
		if (m_Site.MaintenanceMode)
		{
			m_Site.MaintenanceMode = false;
		}
	}

	private string GetSiteOwnerEmail()
	{
		string text = string.Empty;
		try
		{
			if (m_Site.Owner != null)
			{
				text = m_Site.Owner.Email;
			}
			if (!IsValidEmail(text))
			{
				text = string.Empty;
				SPUser owner = m_Site.GetOwner(bNoAdminCheck: true);
				if (owner != null)
				{
					text = owner.EmailWithFallback;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25797842u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetSiteOwnerEmail: Exception getting OwnerEmail for Site [Id={0}]: {1}.", m_Site.ID, ex.Message);
		}
		ULS.SendTraceTag(25797843u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetSiteOwnerEmail: Returning [{0}] for Site [Id={0}].", text, m_Site.ID);
		return text;
	}

	private static bool IsValidEmail(string email)
	{
		bool result = false;
		if (!string.IsNullOrWhiteSpace(email))
		{
			try
			{
				MailAddress mailAddress = new MailAddress(email);
				result = string.Equals(mailAddress.Address, email, StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25797844u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception converting [{0}] to MailAddress: {1}.", email, ex.Message);
			}
		}
		return result;
	}
}
