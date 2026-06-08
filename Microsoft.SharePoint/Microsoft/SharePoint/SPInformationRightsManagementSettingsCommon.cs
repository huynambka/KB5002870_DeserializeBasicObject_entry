using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C2 RID: 5314
	internal sealed class SPInformationRightsManagementSettingsCommon
	{
		// Token: 0x0600D787 RID: 55175 RVA: 0x005503B8 File Offset: 0x0054E5B8
		internal SPInformationRightsManagementSettingsCommon(SPList spList)
		{
			if (spList == null)
			{
				throw SPUtility.GetStandardArgumentException("spList");
			}
			this.m_spList = spList;
			this.m_spFolder = this.m_spList.RootFolder;
			if (this.m_spFolder == null)
			{
				throw SPUtility.GetStandardArgumentException("spList.RootFolder");
			}
			this.m_spWeb = this.m_spList.ParentWeb;
			this.m_initialPolicyState = this.GetPolicyState();
		}

		// Token: 0x0600D788 RID: 55176 RVA: 0x00550424 File Offset: 0x0054E624
		internal SPInformationRightsManagementSettingsCommon(SPFile spFile, bool denyUserOverride = false)
		{
			if (spFile == null)
			{
				throw SPUtility.GetStandardArgumentException("spFile");
			}
			this.m_spFile = spFile;
			this.m_useAdminSettings = denyUserOverride;
			this.m_spWeb = this.m_spFile.Web;
			this.m_initialPolicyState = this.GetPolicyState();
		}

		// Token: 0x0600D789 RID: 55177 RVA: 0x00550470 File Offset: 0x0054E670
		private SPInformationRightsManagementSettingsCommon()
		{
		}

		// Token: 0x170041F0 RID: 16880
		// (get) Token: 0x0600D78A RID: 55178 RVA: 0x00550478 File Offset: 0x0054E678
		// (set) Token: 0x0600D78B RID: 55179 RVA: 0x005504B0 File Offset: 0x0054E6B0
		public bool IrmEnabled
		{
			get
			{
				if (this.m_spList != null)
				{
					return this.m_spList.IrmEnabled;
				}
				if (this.m_useAdminSettings)
				{
					return this.m_spFile.IrmEnabledByPolicy;
				}
				return this.m_spFile.IrmEnabled;
			}
			set
			{
				if (this.m_spList != null)
				{
					this.m_spList.IrmEnabled = value;
					return;
				}
				if (this.m_spFile != null)
				{
					if (this.m_spFile.GetContainingList() == null)
					{
						throw new NotSupportedException();
					}
					Guid guid = Guid.Empty;
					if (this.m_spWeb.Site.SiteSubscription != null)
					{
						guid = this.m_spWeb.Site.SiteSubscription.Id.Id;
					}
					if (this.m_useAdminSettings)
					{
						if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForPolicy(guid))
						{
							throw new NotImplementedException();
						}
						this.SetProperty("vti_irm_IrmCopyFromLicense", 0);
						this.SetBoolProperty("vti_irm_IrmEnabled", value);
						return;
					}
					else
					{
						if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(guid))
						{
							throw new NotImplementedException();
						}
						this.m_spFile.IrmEnabled = value;
					}
				}
			}
		}

		// Token: 0x170041F1 RID: 16881
		// (get) Token: 0x0600D78C RID: 55180 RVA: 0x00550574 File Offset: 0x0054E774
		public SPEffectiveInformationRightsManagementSettingsSource SettingSource
		{
			get
			{
				if (this.m_spFile != null && this.m_useAdminSettings && this.m_spFile.IrmEnabledByPolicy)
				{
					return SPEffectiveInformationRightsManagementSettingsSource.Rule;
				}
				if (this.m_spList != null && this.m_spList.IrmEnabled)
				{
					return SPEffectiveInformationRightsManagementSettingsSource.List;
				}
				if (this.m_spFile != null && !this.m_useAdminSettings && this.m_spFile.IrmEnabled)
				{
					return SPEffectiveInformationRightsManagementSettingsSource.File;
				}
				return SPEffectiveInformationRightsManagementSettingsSource.None;
			}
		}

		// Token: 0x170041F2 RID: 16882
		// (get) Token: 0x0600D78D RID: 55181 RVA: 0x005505D7 File Offset: 0x0054E7D7
		// (set) Token: 0x0600D78E RID: 55182 RVA: 0x005505EC File Offset: 0x0054E7EC
		public string PolicyTitle
		{
			get
			{
				return this.GetPropertyAsString("vti_irm_IrmTitle", "");
			}
			set
			{
				if (!SPInformationRightsManagementSettingsCommon.IsTitleLengthValid(value))
				{
					throw new SPException(SPResource.GetString("InvalidPolicyTitleLength", new object[] { 0, 255 }));
				}
				if (!SPInformationRightsManagementSettingsCommon.IsTitleCharacterValid(value))
				{
					throw new SPException(SPResource.GetString("InvalidTitleDesc", new object[0]));
				}
				this.SetProperty("vti_irm_IrmTitle", value);
			}
		}

		// Token: 0x170041F3 RID: 16883
		// (get) Token: 0x0600D78F RID: 55183 RVA: 0x00550659 File Offset: 0x0054E859
		// (set) Token: 0x0600D790 RID: 55184 RVA: 0x0055066C File Offset: 0x0054E86C
		public string PolicyDescription
		{
			get
			{
				return this.GetPropertyAsString("vti_irm_IrmDescription", "");
			}
			set
			{
				if (!SPInformationRightsManagementSettingsCommon.IsDescriptionLengthValid(value))
				{
					throw new SPException(SPResource.GetString("InvalidPolicyTitleLength", new object[] { 0, 1000 }));
				}
				if (!SPInformationRightsManagementSettingsCommon.IsDescriptionCharacterValid(value))
				{
					throw new SPException(SPResource.GetString("InvalidTitleDesc", new object[0]));
				}
				this.SetProperty("vti_irm_IrmDescription", value);
			}
		}

		// Token: 0x170041F4 RID: 16884
		// (get) Token: 0x0600D791 RID: 55185 RVA: 0x005506D9 File Offset: 0x0054E8D9
		// (set) Token: 0x0600D792 RID: 55186 RVA: 0x005506E7 File Offset: 0x0054E8E7
		public bool EnableLicenseCacheExpire
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmLicenseCacheExpire", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmLicenseCacheExpire", value);
			}
		}

		// Token: 0x170041F5 RID: 16885
		// (get) Token: 0x0600D793 RID: 55187 RVA: 0x005506F5 File Offset: 0x0054E8F5
		// (set) Token: 0x0600D794 RID: 55188 RVA: 0x00550718 File Offset: 0x0054E918
		public int LicenseCacheExpireDays
		{
			get
			{
				if (this.IrmEnabled && this.EnableLicenseCacheExpire)
				{
					return this.GetPropertyAsInt32("vti_irm_IrmLicenseCacheExpireDays", 30);
				}
				return 30;
			}
			set
			{
				if (!SPInformationRightsManagementSettingsCommon.IsLicenseCacheExpireDaysValid(value))
				{
					throw new SPException(SPResource.GetString("LicenseCacheExpireTimeOutOfRange", new object[] { 0, 2555 }));
				}
				this.SetProperty("vti_irm_IrmLicenseCacheExpireDays", value);
			}
		}

		// Token: 0x170041F6 RID: 16886
		// (get) Token: 0x0600D795 RID: 55189 RVA: 0x0055076C File Offset: 0x0054E96C
		// (set) Token: 0x0600D796 RID: 55190 RVA: 0x0055077A File Offset: 0x0054E97A
		public bool DisableDocumentBrowserView
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmDisableDocumentBrowserView", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmDisableDocumentBrowserView", value);
			}
		}

		// Token: 0x170041F7 RID: 16887
		// (get) Token: 0x0600D797 RID: 55191 RVA: 0x00550788 File Offset: 0x0054E988
		// (set) Token: 0x0600D798 RID: 55192 RVA: 0x00550796 File Offset: 0x0054E996
		public bool EnableDocumentBrowserPublishingView
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmEnableDocumentBrowserPublishingView", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmEnableDocumentBrowserPublishingView", value);
			}
		}

		// Token: 0x170041F8 RID: 16888
		// (get) Token: 0x0600D799 RID: 55193 RVA: 0x005507A4 File Offset: 0x0054E9A4
		// (set) Token: 0x0600D79A RID: 55194 RVA: 0x005507B2 File Offset: 0x0054E9B2
		public bool AllowPrint
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmPrint", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmPrint", value);
			}
		}

		// Token: 0x170041F9 RID: 16889
		// (get) Token: 0x0600D79B RID: 55195 RVA: 0x005507C0 File Offset: 0x0054E9C0
		// (set) Token: 0x0600D79C RID: 55196 RVA: 0x005507CE File Offset: 0x0054E9CE
		public bool AllowScript
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmVBA", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmVBA", value);
			}
		}

		// Token: 0x170041FA RID: 16890
		// (get) Token: 0x0600D79D RID: 55197 RVA: 0x005507DC File Offset: 0x0054E9DC
		// (set) Token: 0x0600D79E RID: 55198 RVA: 0x005507EA File Offset: 0x0054E9EA
		public bool AllowWriteCopy
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmWriteCopy", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmWriteCopy", value);
			}
		}

		// Token: 0x170041FB RID: 16891
		// (get) Token: 0x0600D79F RID: 55199 RVA: 0x005507F8 File Offset: 0x0054E9F8
		// (set) Token: 0x0600D7A0 RID: 55200 RVA: 0x00550806 File Offset: 0x0054EA06
		public bool EnableDocumentAccessExpire
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmOffline", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmOffline", value);
			}
		}

		// Token: 0x170041FC RID: 16892
		// (get) Token: 0x0600D7A1 RID: 55201 RVA: 0x00550814 File Offset: 0x0054EA14
		// (set) Token: 0x0600D7A2 RID: 55202 RVA: 0x00550838 File Offset: 0x0054EA38
		public int DocumentAccessExpireDays
		{
			get
			{
				if (this.IrmEnabled && this.EnableDocumentAccessExpire)
				{
					return this.GetPropertyAsInt32("vti_irm_IrmOfflineDays", 90);
				}
				return 90;
			}
			set
			{
				if (!SPInformationRightsManagementSettingsCommon.IsDocumentAccessExpireDaysValid(value))
				{
					throw new SPException(SPResource.GetString("DocAccessExpireTimeOutOfRange", new object[] { 1, 365 }));
				}
				this.SetProperty("vti_irm_IrmOfflineDays", value);
			}
		}

		// Token: 0x170041FD RID: 16893
		// (get) Token: 0x0600D7A3 RID: 55203 RVA: 0x0055088C File Offset: 0x0054EA8C
		// (set) Token: 0x0600D7A4 RID: 55204 RVA: 0x0055089A File Offset: 0x0054EA9A
		public bool EnableGroupProtection
		{
			get
			{
				return this.GetPropertyAsBool("vti_irm_IrmGroupProtection", false);
			}
			set
			{
				this.SetBoolProperty("vti_irm_IrmGroupProtection", value);
			}
		}

		// Token: 0x170041FE RID: 16894
		// (get) Token: 0x0600D7A5 RID: 55205 RVA: 0x005508A8 File Offset: 0x0054EAA8
		// (set) Token: 0x0600D7A6 RID: 55206 RVA: 0x005508D0 File Offset: 0x0054EAD0
		public string GroupName
		{
			get
			{
				if (this.IrmEnabled && this.EnableGroupProtection)
				{
					return this.GetPropertyAsString("vti_irm_IrmGroupName", "");
				}
				return "";
			}
			set
			{
				if (!SPInformationRightsManagementSettingsCommon.IsGroupNameValid(value))
				{
					throw new SPException(SPResource.GetString("InvalidGroupName", new object[0]));
				}
				this.SetProperty("vti_irm_IrmGroupName", value);
			}
		}

		// Token: 0x170041FF RID: 16895
		// (get) Token: 0x0600D7A7 RID: 55207 RVA: 0x005508FC File Offset: 0x0054EAFC
		// (set) Token: 0x0600D7A8 RID: 55208 RVA: 0x00550968 File Offset: 0x0054EB68
		public string TemplateId
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.m_spWeb.Site.SiteSubscription != null)
				{
					guid = this.m_spWeb.Site.SiteSubscription.Id.Id;
				}
				if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUsingRMSTemplates(guid))
				{
					return "";
				}
				if (this.IrmEnabled)
				{
					return this.GetPropertyAsString("vti_irm_IrmTemplateId", "");
				}
				return "";
			}
			set
			{
				Guid guid = Guid.Empty;
				if (this.m_spWeb.Site.SiteSubscription != null)
				{
					guid = this.m_spWeb.Site.SiteSubscription.Id.Id;
				}
				if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUsingRMSTemplates(guid))
				{
					throw new NotImplementedException();
				}
				if (!SPInformationRightsManagementSettingsCommon.IsTemplateIdValid(value, this.m_spWeb))
				{
					throw new SPException(SPResource.GetString("InvalidTemplateId", new object[0]));
				}
				this.SetProperty("vti_irm_IrmTemplateId", value);
			}
		}

		// Token: 0x17004200 RID: 16896
		// (get) Token: 0x0600D7A9 RID: 55209 RVA: 0x005509E8 File Offset: 0x0054EBE8
		// (set) Token: 0x0600D7AA RID: 55210 RVA: 0x00550A9C File Offset: 0x0054EC9C
		public DateTime DocumentLibraryProtectionExpireDate
		{
			get
			{
				if (this.m_spList == null || this.m_spFolder == null)
				{
					throw new InvalidOperationException();
				}
				DateTime dateTime = this.GetDateFromDays(30);
				string text = dateTime.ToString("r", CultureInfo.InvariantCulture);
				string text2 = text;
				if (this.m_spList.IrmEnabled && this.m_spList.IrmExpire)
				{
					text2 = this.GetPropertyAsString("vti_irm_IrmExpireDate", text);
				}
				try
				{
					DateTime dateTime2;
					bool flag = DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime2);
					if (flag)
					{
						dateTime = dateTime2.AddDays(-1.0);
					}
				}
				catch (ArgumentException)
				{
				}
				catch (NotSupportedException)
				{
				}
				return dateTime;
			}
			set
			{
				if (this.m_spList == null || this.m_spFolder == null)
				{
					throw new InvalidOperationException();
				}
				if (!SPInformationRightsManagementSettingsCommon.IsDocumentLibraryProtectionExpireDateValid(value))
				{
					throw new SPException(SPResource.GetString("ExpireDateInPast", new object[0]));
				}
				try
				{
					DateTime dateTime = value.ToUniversalTime().AddDays(1.0);
					this.m_spFolder.Properties["vti_irm_IrmExpireDate"] = dateTime.ToString("r", CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					throw new SPException(SPResource.GetString("InvalidExpireDateTimeFormat", new object[0]));
				}
			}
		}

		// Token: 0x17004201 RID: 16897
		// (get) Token: 0x0600D7AB RID: 55211 RVA: 0x00550B48 File Offset: 0x0054ED48
		internal static string SupportedExtensions
		{
			get
			{
				return SPInformationRightsManagementSettingsCommon.IrmSupportedExtensions;
			}
		}

		// Token: 0x17004202 RID: 16898
		// (get) Token: 0x0600D7AC RID: 55212 RVA: 0x00550B4F File Offset: 0x0054ED4F
		internal int PolicySettingsVersion
		{
			get
			{
				return this.GetPropertyAsInt32("vti_IrmPolicySettingsVersion", 0);
			}
		}

		// Token: 0x0600D7AD RID: 55213 RVA: 0x00550B60 File Offset: 0x0054ED60
		public void Reset()
		{
			this.PolicyTitle = "";
			this.PolicyDescription = "";
			this.EnableLicenseCacheExpire = false;
			this.LicenseCacheExpireDays = 30;
			this.EnableDocumentAccessExpire = false;
			this.DocumentAccessExpireDays = 90;
			this.EnableGroupProtection = false;
			this.GroupName = "";
			this.EnableDocumentBrowserPublishingView = false;
			this.DisableDocumentBrowserView = false;
			this.AllowPrint = false;
			this.AllowScript = false;
			this.AllowWriteCopy = false;
			Guid guid = Guid.Empty;
			if (this.m_spWeb.Site.SiteSubscription != null)
			{
				guid = this.m_spWeb.Site.SiteSubscription.Id.Id;
			}
			if (SPInformationRightsManagementFileSettings.IsFlightingEnabledForUsingRMSTemplates(guid))
			{
				this.TemplateId = "";
			}
			if (this.m_spFolder != null)
			{
				this.DocumentLibraryProtectionExpireDate = this.GetDateFromDays(30);
			}
		}

		// Token: 0x0600D7AE RID: 55214 RVA: 0x00550C34 File Offset: 0x0054EE34
		public void Update()
		{
			int num = -1;
			if (this.m_initialPolicyState != null)
			{
				string policyState = this.GetPolicyState();
				if (policyState != this.m_initialPolicyState)
				{
					num = this.GetPropertyAsInt32("vti_IrmPolicySettingsVersion", 0);
					this.SetProperty("vti_IrmPolicySettingsVersion", num + 1);
				}
			}
			if (this.m_spFolder != null)
			{
				this.m_spFolder.Update();
				return;
			}
			if (this.m_useAdminSettings)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["vti_irm_dlp_IrmEnabled"] = (this.IrmEnabled ? 2 : 0);
				if (string.IsNullOrEmpty(this.TemplateId))
				{
					hashtable["vti_irm_dlp_IrmPrint"] = (this.AllowPrint ? 2 : 0);
					hashtable["vti_irm_dlp_IrmVBA"] = (this.AllowScript ? 2 : 0);
					hashtable["vti_irm_dlp_IrmWriteCopy"] = (this.AllowWriteCopy ? 2 : 0);
					hashtable["vti_irm_dlp_IrmDisableDocumentBrowserView"] = (this.DisableDocumentBrowserView ? 2 : 0);
					hashtable["vti_irm_dlp_IrmEnableDocumentBrowserPublishingView"] = (this.EnableDocumentBrowserPublishingView ? 2 : 0);
					hashtable["vti_irm_dlp_IrmOffline"] = (this.EnableDocumentAccessExpire ? 2 : 0);
					hashtable["vti_irm_dlp_IrmOfflineDays"] = this.DocumentAccessExpireDays;
					hashtable["vti_irm_dlp_IrmLicenseCacheExpire"] = (this.EnableLicenseCacheExpire ? 2 : 0);
					hashtable["vti_irm_dlp_IrmLicenseCacheExpireDays"] = this.LicenseCacheExpireDays;
					hashtable["vti_irm_dlp_IrmTitle"] = this.PolicyTitle;
					hashtable["vti_irm_dlp_IrmDescription"] = this.PolicyDescription;
					hashtable["vti_irm_dlp_IrmGroupProtection"] = (this.EnableGroupProtection ? 2 : 0);
					hashtable["vti_irm_dlp_IrmGroupName"] = this.GroupName;
				}
				else
				{
					hashtable["vti_irm_dlp_IrmTemplateId"] = this.TemplateId;
				}
				if (num != -1)
				{
					hashtable["vti_IrmPolicySettingsVersion"] = num + 1;
				}
				object obj = null;
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				this.m_spFile.Web.Request.SetDocMetainfo(this.m_spFile.Url, obj);
				return;
			}
			this.m_spFile.Update();
		}

		// Token: 0x0600D7AF RID: 55215 RVA: 0x00550E71 File Offset: 0x0054F071
		internal static bool IsTitleLengthValid(string title)
		{
			return title != null && title.Length <= 255;
		}

		// Token: 0x0600D7B0 RID: 55216 RVA: 0x00550E88 File Offset: 0x0054F088
		internal static bool IsTitleCharacterValid(string title)
		{
			char[] array = new char[] { ';', ':' };
			return title != null && title.IndexOfAny(array) < 0;
		}

		// Token: 0x0600D7B1 RID: 55217 RVA: 0x00550EBA File Offset: 0x0054F0BA
		internal static bool IsDescriptionLengthValid(string description)
		{
			return description != null && description.Length <= 1000;
		}

		// Token: 0x0600D7B2 RID: 55218 RVA: 0x00550ED4 File Offset: 0x0054F0D4
		internal static bool IsDescriptionCharacterValid(string description)
		{
			char[] array = new char[] { ';', ':' };
			return description != null && description.IndexOfAny(array) < 0;
		}

		// Token: 0x0600D7B3 RID: 55219 RVA: 0x00550F08 File Offset: 0x0054F108
		internal static bool IsDocumentLibraryProtectionExpireDateValid(DateTime expireDate)
		{
			expireDate = expireDate.ToUniversalTime();
			DateTime dateTime = DateTime.UtcNow.AddDays(-1.0);
			return !(expireDate < dateTime);
		}

		// Token: 0x0600D7B4 RID: 55220 RVA: 0x00550F41 File Offset: 0x0054F141
		internal static bool IsDocumentAccessExpireDaysValid(int expireDays)
		{
			return expireDays >= 1 && expireDays <= 365;
		}

		// Token: 0x0600D7B5 RID: 55221 RVA: 0x00550F52 File Offset: 0x0054F152
		internal static bool IsLicenseCacheExpireDaysValid(int expireDays)
		{
			return expireDays >= 0 && expireDays <= 2555;
		}

		// Token: 0x0600D7B6 RID: 55222 RVA: 0x00550F64 File Offset: 0x0054F164
		internal static bool IsGroupNameValid(string groupName)
		{
			if (groupName == null)
			{
				return false;
			}
			if (groupName.Length == 0)
			{
				return true;
			}
			Regex regex = new Regex("^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+)+))(\\.([\\w-]){1,64}){0,127}(\\]?)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
			return regex.Match(groupName).Success;
		}

		// Token: 0x0600D7B7 RID: 55223 RVA: 0x00550FBC File Offset: 0x0054F1BC
		internal static bool IsTemplateIdValid(string templateId, SPWeb web)
		{
			if (templateId == null)
			{
				return false;
			}
			if (templateId.Length == 0)
			{
				return true;
			}
			Collection<TemplateInfo> collection = new Collection<TemplateInfo>();
			if (!SPIrmSettingsHelper.GetRMSTemplates(web, out collection))
			{
				return false;
			}
			return collection.Any<TemplateInfo>((TemplateInfo template) => template.TemplateId.Equals(templateId, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0600D7B8 RID: 55224 RVA: 0x00551028 File Offset: 0x0054F228
		private string GetPropertyAsString(string propertyName, string defaultValue)
		{
			if (!this.IrmEnabled)
			{
				return defaultValue;
			}
			if (string.IsNullOrEmpty(defaultValue))
			{
				defaultValue = string.Empty;
			}
			object property = this.GetProperty(propertyName);
			if (property == null)
			{
				return defaultValue;
			}
			return (string)property;
		}

		// Token: 0x0600D7B9 RID: 55225 RVA: 0x00551064 File Offset: 0x0054F264
		private int GetPropertyAsInt32(string propertyName, int defaultValue)
		{
			object property = this.GetProperty(propertyName);
			if (property == null)
			{
				return defaultValue;
			}
			return (int)property;
		}

		// Token: 0x0600D7BA RID: 55226 RVA: 0x00551084 File Offset: 0x0054F284
		private bool GetPropertyAsBool(string propertyName, bool defaultValue)
		{
			if (!this.IrmEnabled)
			{
				return false;
			}
			object property = this.GetProperty(propertyName);
			if (property == null)
			{
				return defaultValue;
			}
			return (int)property == 2;
		}

		// Token: 0x0600D7BB RID: 55227 RVA: 0x005510B1 File Offset: 0x0054F2B1
		private void SetBoolProperty(string propertyName, bool settingsValue)
		{
			this.SetProperty(propertyName, settingsValue ? 2 : 0);
		}

		// Token: 0x0600D7BC RID: 55228 RVA: 0x005510C8 File Offset: 0x0054F2C8
		private DateTime GetDateFromDays(int days)
		{
			if (days < 0)
			{
				throw SPUtility.GetStandardArgumentException("days");
			}
			return DateTime.UtcNow.AddDays((double)(days + 1));
		}

		// Token: 0x0600D7BD RID: 55229 RVA: 0x005510F8 File Offset: 0x0054F2F8
		private object GetProperty(string propertyName)
		{
			if (this.m_spFolder != null)
			{
				return this.m_spFolder.Properties[propertyName];
			}
			string text = (this.m_useAdminSettings ? propertyName.Replace("vti_irm_", "vti_irm_dlp_") : propertyName);
			return this.m_spFile.GetProperty(text);
		}

		// Token: 0x0600D7BE RID: 55230 RVA: 0x00551148 File Offset: 0x0054F348
		private void SetProperty(string propertyName, object propertyValue)
		{
			if (this.m_spFolder != null)
			{
				this.m_spFolder.Properties[propertyName] = propertyValue;
				return;
			}
			this.m_spFile.SetProperty(this.m_useAdminSettings ? propertyName.Replace("vti_irm_", "vti_irm_dlp_") : propertyName, propertyValue);
		}

		// Token: 0x0600D7BF RID: 55231 RVA: 0x00551198 File Offset: 0x0054F398
		private static string GetSupportedExtensions()
		{
			string text = null;
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPInformationRightsManagementSettingsCommon.IrmProtectorsKeyPath))
				{
					if (registryKey != null)
					{
						List<string> list = new List<string>();
						foreach (string text2 in registryKey.GetValueNames())
						{
							Guid guid;
							if (registryKey.GetValueKind(text2) == RegistryValueKind.String && Guid.TryParse(text2, out guid))
							{
								string text3 = registryKey.GetValue(text2) as string;
								ULS.SendTraceTag(6689370U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Verbose, "Discovered IRM protector CLSID:{0}  Name:{1}", new object[] { guid, text3 });
								if (!string.IsNullOrEmpty(text3))
								{
									int num = text3.LastIndexOf('.') + 1;
									if (num > 0)
									{
										list.Add(text3.Substring(num));
									}
								}
							}
						}
						StringBuilder stringBuilder = new StringBuilder();
						foreach (string text4 in list)
						{
							using (RegistryKey registryKey2 = registryKey.OpenSubKey(text4))
							{
								if (registryKey2 != null && registryKey2.GetValueKind("Extensions") == RegistryValueKind.String)
								{
									string text5 = registryKey2.GetValue("Extensions") as string;
									ULS.SendTraceTag(6689371U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Verbose, "Discovered supported extensions for protector: Name:{0}  Extensions:{1}", new object[] { text4, text5 });
									if (!string.IsNullOrEmpty(text5))
									{
										if (stringBuilder.Length > 0)
										{
											stringBuilder.Append(',');
										}
										stringBuilder.Append(text5.ToLowerInvariant());
									}
								}
							}
						}
						text = stringBuilder.ToString();
						ULS.SendTraceTag(6689372U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Discovered IRM supported file types from registry: {0}", new object[] { text });
					}
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6689373U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "Exception extracting IRM supported file types from registry: {0}", new object[] { ex });
			}
			return text;
		}

		// Token: 0x0600D7C0 RID: 55232 RVA: 0x00551438 File Offset: 0x0054F638
		internal static SPFileExtensionsCollection GetSupportedFileExtensionCollection()
		{
			if (SPInformationRightsManagementSettingsCommon.m_supportedExtensionsCollection == null)
			{
				lock (SPInformationRightsManagementSettingsCommon.s_FileExtensionLock)
				{
					if (SPInformationRightsManagementSettingsCommon.m_supportedExtensionsCollection == null)
					{
						string supportedExtensions = SPInformationRightsManagementSettingsCommon.SupportedExtensions;
						if (!string.IsNullOrEmpty(supportedExtensions))
						{
							string[] array = supportedExtensions.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
							SPInformationRightsManagementSettingsCommon.m_supportedExtensionsCollection = new SPFileExtensionsCollection(array, false);
						}
						else
						{
							ULS.SendTraceTag(22377822U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Received empty Irm supported extensions.");
						}
					}
				}
			}
			return SPInformationRightsManagementSettingsCommon.m_supportedExtensionsCollection;
		}

		// Token: 0x0600D7C1 RID: 55233 RVA: 0x005514D0 File Offset: 0x0054F6D0
		private string GetPolicyState()
		{
			if (SPInformationRightsManagementSettingsCommon.DisableIrmPolicySettingsState)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.AllowPrint ? '1' : '0');
			stringBuilder.Append(this.AllowScript ? '1' : '0');
			stringBuilder.Append(this.AllowWriteCopy ? '1' : '0');
			stringBuilder.Append(this.EnableLicenseCacheExpire ? '1' : '0');
			stringBuilder.Append(this.LicenseCacheExpireDays);
			stringBuilder.Append(this.EnableGroupProtection ? '1' : '0');
			stringBuilder.Append(this.GroupName);
			stringBuilder.Append(this.EnableDocumentAccessExpire ? '1' : '0');
			stringBuilder.Append(this.DocumentAccessExpireDays);
			stringBuilder.Append(this.PolicyTitle);
			stringBuilder.Append(this.PolicyDescription);
			stringBuilder.Append(this.TemplateId);
			return stringBuilder.ToString();
		}

		// Token: 0x17004203 RID: 16899
		// (get) Token: 0x0600D7C2 RID: 55234 RVA: 0x005515BE File Offset: 0x0054F7BE
		internal static bool DisableIrmPolicySettingsState
		{
			get
			{
				return SPKillSwitch.IsActivated(SPInformationRightsManagementSettingsCommon.s_DisableIrmPolicySettingsState, "11/06/2017", "DisableIrmPolicySettingsState");
			}
		}

		// Token: 0x040087E4 RID: 34788
		internal const int MaxLicenseCacheExpireDays = 2555;

		// Token: 0x040087E5 RID: 34789
		internal const int MinLicenseCacheExpireDays = 0;

		// Token: 0x040087E6 RID: 34790
		internal const int MaxDocAccessExpireDays = 365;

		// Token: 0x040087E7 RID: 34791
		internal const int MinDocAccessExpireDays = 1;

		// Token: 0x040087E8 RID: 34792
		internal const int PropertyBool = 2;

		// Token: 0x040087E9 RID: 34793
		internal const string PropertyPolicySettingsVersion = "vti_IrmPolicySettingsVersion";

		// Token: 0x040087EA RID: 34794
		private const string PropertyPrefix = "vti_irm_";

		// Token: 0x040087EB RID: 34795
		private const string PropertyPrefixDlp = "vti_irm_dlp_";

		// Token: 0x040087EC RID: 34796
		private const string PropertyEnabled = "vti_irm_IrmEnabled";

		// Token: 0x040087ED RID: 34797
		private const string PropertyCopyFromLicense = "vti_irm_IrmCopyFromLicense";

		// Token: 0x040087EE RID: 34798
		private const string PropertyTitle = "vti_irm_IrmTitle";

		// Token: 0x040087EF RID: 34799
		private const string PropertyDescription = "vti_irm_IrmDescription";

		// Token: 0x040087F0 RID: 34800
		private const string PropertyLicenseCacheExpire = "vti_irm_IrmLicenseCacheExpire";

		// Token: 0x040087F1 RID: 34801
		private const string PropertyLicenseCacheExpireDays = "vti_irm_IrmLicenseCacheExpireDays";

		// Token: 0x040087F2 RID: 34802
		private const string PropertyDisableDocumentBrowserView = "vti_irm_IrmDisableDocumentBrowserView";

		// Token: 0x040087F3 RID: 34803
		private const string PropertyEnableDocumentBrowserPublishingView = "vti_irm_IrmEnableDocumentBrowserPublishingView";

		// Token: 0x040087F4 RID: 34804
		private const string PropertyPrint = "vti_irm_IrmPrint";

		// Token: 0x040087F5 RID: 34805
		private const string PropertyScript = "vti_irm_IrmVBA";

		// Token: 0x040087F6 RID: 34806
		private const string PropertyWriteCopy = "vti_irm_IrmWriteCopy";

		// Token: 0x040087F7 RID: 34807
		private const string PropertyDocAccessExpire = "vti_irm_IrmOffline";

		// Token: 0x040087F8 RID: 34808
		private const string PropertyDocAccessExpireDays = "vti_irm_IrmOfflineDays";

		// Token: 0x040087F9 RID: 34809
		private const string PropertyGroupProtection = "vti_irm_IrmGroupProtection";

		// Token: 0x040087FA RID: 34810
		private const string PropertyGroupName = "vti_irm_IrmGroupName";

		// Token: 0x040087FB RID: 34811
		private const string PropertyExpireDate = "vti_irm_IrmExpireDate";

		// Token: 0x040087FC RID: 34812
		private const string PropertyTemplateId = "vti_irm_IrmTemplateId";

		// Token: 0x040087FD RID: 34813
		private const string DefaultPolicyTitle = "";

		// Token: 0x040087FE RID: 34814
		private const string DefaultPolicyDescription = "";

		// Token: 0x040087FF RID: 34815
		private const bool DefaultEnableLicenseCacheExpire = false;

		// Token: 0x04008800 RID: 34816
		private const int DefaultLicenseCacheExpireDays = 30;

		// Token: 0x04008801 RID: 34817
		private const bool DefaultDisableDocumentBrowserView = false;

		// Token: 0x04008802 RID: 34818
		private const bool DefaultEnableDocumentBrowserPublishingView = false;

		// Token: 0x04008803 RID: 34819
		private const bool DefaultAllowPrint = false;

		// Token: 0x04008804 RID: 34820
		private const bool DefaultAllowScript = false;

		// Token: 0x04008805 RID: 34821
		private const bool DefaultAllowWriteCopy = false;

		// Token: 0x04008806 RID: 34822
		private const bool DefaultEnableDocAccessExpire = false;

		// Token: 0x04008807 RID: 34823
		private const int DefaultDocAccessExpireDays = 90;

		// Token: 0x04008808 RID: 34824
		private const bool DefaultEnableGroupProtection = false;

		// Token: 0x04008809 RID: 34825
		private const string DefaultGroupName = "";

		// Token: 0x0400880A RID: 34826
		private const int DefaultExpireDays = 30;

		// Token: 0x0400880B RID: 34827
		private const string DefaultTemplateId = "";

		// Token: 0x0400880C RID: 34828
		private const int MaxLengthOfPolicyTitle = 255;

		// Token: 0x0400880D RID: 34829
		private const int MaxLengthOfPolicyDescription = 1000;

		// Token: 0x0400880E RID: 34830
		private const string IrmProtectorsKeyName = "IrmProtectors";

		// Token: 0x0400880F RID: 34831
		private const string ExtensionsValueName = "Extensions";

		// Token: 0x04008810 RID: 34832
		private SPList m_spList;

		// Token: 0x04008811 RID: 34833
		private SPFolder m_spFolder;

		// Token: 0x04008812 RID: 34834
		private SPFile m_spFile;

		// Token: 0x04008813 RID: 34835
		private SPWeb m_spWeb;

		// Token: 0x04008814 RID: 34836
		private bool m_useAdminSettings;

		// Token: 0x04008815 RID: 34837
		private static string IrmProtectorsKeyPath = SPUtilityInternal.VKEY_FPSEVer + "\\IrmProtectors";

		// Token: 0x04008816 RID: 34838
		private static string IrmSupportedExtensions = SPInformationRightsManagementSettingsCommon.GetSupportedExtensions();

		// Token: 0x04008817 RID: 34839
		private string m_initialPolicyState;

		// Token: 0x04008818 RID: 34840
		private static object s_FileExtensionLock = new object();

		// Token: 0x04008819 RID: 34841
		private static SPFileExtensionsCollection m_supportedExtensionsCollection = null;

		// Token: 0x0400881A RID: 34842
		private static Guid s_DisableIrmPolicySettingsState = new Guid("46B3FD27-A6F0-434F-923B-C960848CC7DF");
	}
}
