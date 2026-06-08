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

namespace Microsoft.SharePoint;

internal sealed class SPInformationRightsManagementSettingsCommon
{
	internal const int MaxLicenseCacheExpireDays = 2555;

	internal const int MinLicenseCacheExpireDays = 0;

	internal const int MaxDocAccessExpireDays = 365;

	internal const int MinDocAccessExpireDays = 1;

	internal const int PropertyBool = 2;

	internal const string PropertyPolicySettingsVersion = "vti_IrmPolicySettingsVersion";

	private const string PropertyPrefix = "vti_irm_";

	private const string PropertyPrefixDlp = "vti_irm_dlp_";

	private const string PropertyEnabled = "vti_irm_IrmEnabled";

	private const string PropertyCopyFromLicense = "vti_irm_IrmCopyFromLicense";

	private const string PropertyTitle = "vti_irm_IrmTitle";

	private const string PropertyDescription = "vti_irm_IrmDescription";

	private const string PropertyLicenseCacheExpire = "vti_irm_IrmLicenseCacheExpire";

	private const string PropertyLicenseCacheExpireDays = "vti_irm_IrmLicenseCacheExpireDays";

	private const string PropertyDisableDocumentBrowserView = "vti_irm_IrmDisableDocumentBrowserView";

	private const string PropertyEnableDocumentBrowserPublishingView = "vti_irm_IrmEnableDocumentBrowserPublishingView";

	private const string PropertyPrint = "vti_irm_IrmPrint";

	private const string PropertyScript = "vti_irm_IrmVBA";

	private const string PropertyWriteCopy = "vti_irm_IrmWriteCopy";

	private const string PropertyDocAccessExpire = "vti_irm_IrmOffline";

	private const string PropertyDocAccessExpireDays = "vti_irm_IrmOfflineDays";

	private const string PropertyGroupProtection = "vti_irm_IrmGroupProtection";

	private const string PropertyGroupName = "vti_irm_IrmGroupName";

	private const string PropertyExpireDate = "vti_irm_IrmExpireDate";

	private const string PropertyTemplateId = "vti_irm_IrmTemplateId";

	private const string DefaultPolicyTitle = "";

	private const string DefaultPolicyDescription = "";

	private const bool DefaultEnableLicenseCacheExpire = false;

	private const int DefaultLicenseCacheExpireDays = 30;

	private const bool DefaultDisableDocumentBrowserView = false;

	private const bool DefaultEnableDocumentBrowserPublishingView = false;

	private const bool DefaultAllowPrint = false;

	private const bool DefaultAllowScript = false;

	private const bool DefaultAllowWriteCopy = false;

	private const bool DefaultEnableDocAccessExpire = false;

	private const int DefaultDocAccessExpireDays = 90;

	private const bool DefaultEnableGroupProtection = false;

	private const string DefaultGroupName = "";

	private const int DefaultExpireDays = 30;

	private const string DefaultTemplateId = "";

	private const int MaxLengthOfPolicyTitle = 255;

	private const int MaxLengthOfPolicyDescription = 1000;

	private const string IrmProtectorsKeyName = "IrmProtectors";

	private const string ExtensionsValueName = "Extensions";

	private SPList m_spList;

	private SPFolder m_spFolder;

	private SPFile m_spFile;

	private SPWeb m_spWeb;

	private bool m_useAdminSettings;

	private static string IrmProtectorsKeyPath = SPUtilityInternal.VKEY_FPSEVer + "\\IrmProtectors";

	private static string IrmSupportedExtensions = GetSupportedExtensions();

	private string m_initialPolicyState;

	private static object s_FileExtensionLock = new object();

	private static SPFileExtensionsCollection m_supportedExtensionsCollection = null;

	private static Guid s_DisableIrmPolicySettingsState = new Guid("46B3FD27-A6F0-434F-923B-C960848CC7DF");

	public bool IrmEnabled
	{
		get
		{
			if (m_spList != null)
			{
				return m_spList.IrmEnabled;
			}
			if (m_useAdminSettings)
			{
				return m_spFile.IrmEnabledByPolicy;
			}
			return m_spFile.IrmEnabled;
		}
		set
		{
			if (m_spList != null)
			{
				m_spList.IrmEnabled = value;
			}
			else
			{
				if (m_spFile == null)
				{
					return;
				}
				if (m_spFile.GetContainingList() == null)
				{
					throw new NotSupportedException();
				}
				Guid tenantId = Guid.Empty;
				if (m_spWeb.Site.SiteSubscription != null)
				{
					tenantId = m_spWeb.Site.SiteSubscription.Id.Id;
				}
				if (m_useAdminSettings)
				{
					if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForPolicy(tenantId))
					{
						throw new NotImplementedException();
					}
					SetProperty("vti_irm_IrmCopyFromLicense", 0);
					SetBoolProperty("vti_irm_IrmEnabled", value);
				}
				else
				{
					if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(tenantId))
					{
						throw new NotImplementedException();
					}
					m_spFile.IrmEnabled = value;
				}
			}
		}
	}

	public SPEffectiveInformationRightsManagementSettingsSource SettingSource
	{
		get
		{
			if (m_spFile != null && m_useAdminSettings && m_spFile.IrmEnabledByPolicy)
			{
				return SPEffectiveInformationRightsManagementSettingsSource.Rule;
			}
			if (m_spList != null && m_spList.IrmEnabled)
			{
				return SPEffectiveInformationRightsManagementSettingsSource.List;
			}
			if (m_spFile != null && !m_useAdminSettings && m_spFile.IrmEnabled)
			{
				return SPEffectiveInformationRightsManagementSettingsSource.File;
			}
			return SPEffectiveInformationRightsManagementSettingsSource.None;
		}
	}

	public string PolicyTitle
	{
		get
		{
			return GetPropertyAsString("vti_irm_IrmTitle", "");
		}
		set
		{
			if (!IsTitleLengthValid(value))
			{
				throw new SPException(SPResource.GetString("InvalidPolicyTitleLength", 0, 255));
			}
			if (!IsTitleCharacterValid(value))
			{
				throw new SPException(SPResource.GetString("InvalidTitleDesc"));
			}
			SetProperty("vti_irm_IrmTitle", value);
		}
	}

	public string PolicyDescription
	{
		get
		{
			return GetPropertyAsString("vti_irm_IrmDescription", "");
		}
		set
		{
			if (!IsDescriptionLengthValid(value))
			{
				throw new SPException(SPResource.GetString("InvalidPolicyTitleLength", 0, 1000));
			}
			if (!IsDescriptionCharacterValid(value))
			{
				throw new SPException(SPResource.GetString("InvalidTitleDesc"));
			}
			SetProperty("vti_irm_IrmDescription", value);
		}
	}

	public bool EnableLicenseCacheExpire
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmLicenseCacheExpire", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmLicenseCacheExpire", value);
		}
	}

	public int LicenseCacheExpireDays
	{
		get
		{
			if (IrmEnabled && EnableLicenseCacheExpire)
			{
				return GetPropertyAsInt32("vti_irm_IrmLicenseCacheExpireDays", 30);
			}
			return 30;
		}
		set
		{
			if (!IsLicenseCacheExpireDaysValid(value))
			{
				throw new SPException(SPResource.GetString("LicenseCacheExpireTimeOutOfRange", 0, 2555));
			}
			SetProperty("vti_irm_IrmLicenseCacheExpireDays", value);
		}
	}

	public bool DisableDocumentBrowserView
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmDisableDocumentBrowserView", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmDisableDocumentBrowserView", value);
		}
	}

	public bool EnableDocumentBrowserPublishingView
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmEnableDocumentBrowserPublishingView", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmEnableDocumentBrowserPublishingView", value);
		}
	}

	public bool AllowPrint
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmPrint", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmPrint", value);
		}
	}

	public bool AllowScript
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmVBA", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmVBA", value);
		}
	}

	public bool AllowWriteCopy
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmWriteCopy", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmWriteCopy", value);
		}
	}

	public bool EnableDocumentAccessExpire
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmOffline", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmOffline", value);
		}
	}

	public int DocumentAccessExpireDays
	{
		get
		{
			if (IrmEnabled && EnableDocumentAccessExpire)
			{
				return GetPropertyAsInt32("vti_irm_IrmOfflineDays", 90);
			}
			return 90;
		}
		set
		{
			if (!IsDocumentAccessExpireDaysValid(value))
			{
				throw new SPException(SPResource.GetString("DocAccessExpireTimeOutOfRange", 1, 365));
			}
			SetProperty("vti_irm_IrmOfflineDays", value);
		}
	}

	public bool EnableGroupProtection
	{
		get
		{
			return GetPropertyAsBool("vti_irm_IrmGroupProtection", defaultValue: false);
		}
		set
		{
			SetBoolProperty("vti_irm_IrmGroupProtection", value);
		}
	}

	public string GroupName
	{
		get
		{
			if (IrmEnabled && EnableGroupProtection)
			{
				return GetPropertyAsString("vti_irm_IrmGroupName", "");
			}
			return "";
		}
		set
		{
			if (!IsGroupNameValid(value))
			{
				throw new SPException(SPResource.GetString("InvalidGroupName"));
			}
			SetProperty("vti_irm_IrmGroupName", value);
		}
	}

	public string TemplateId
	{
		get
		{
			Guid tenantId = Guid.Empty;
			if (m_spWeb.Site.SiteSubscription != null)
			{
				tenantId = m_spWeb.Site.SiteSubscription.Id.Id;
			}
			if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUsingRMSTemplates(tenantId))
			{
				return "";
			}
			if (IrmEnabled)
			{
				return GetPropertyAsString("vti_irm_IrmTemplateId", "");
			}
			return "";
		}
		set
		{
			Guid tenantId = Guid.Empty;
			if (m_spWeb.Site.SiteSubscription != null)
			{
				tenantId = m_spWeb.Site.SiteSubscription.Id.Id;
			}
			if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUsingRMSTemplates(tenantId))
			{
				throw new NotImplementedException();
			}
			if (!IsTemplateIdValid(value, m_spWeb))
			{
				throw new SPException(SPResource.GetString("InvalidTemplateId"));
			}
			SetProperty("vti_irm_IrmTemplateId", value);
		}
	}

	public DateTime DocumentLibraryProtectionExpireDate
	{
		get
		{
			if (m_spList == null || m_spFolder == null)
			{
				throw new InvalidOperationException();
			}
			DateTime result = GetDateFromDays(30);
			string text = result.ToString("r", CultureInfo.InvariantCulture);
			string s = text;
			if (m_spList.IrmEnabled && m_spList.IrmExpire)
			{
				s = GetPropertyAsString("vti_irm_IrmExpireDate", text);
			}
			try
			{
				if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
				{
					result = result2.AddDays(-1.0);
				}
			}
			catch (ArgumentException)
			{
			}
			catch (NotSupportedException)
			{
			}
			return result;
		}
		set
		{
			if (m_spList == null || m_spFolder == null)
			{
				throw new InvalidOperationException();
			}
			if (!IsDocumentLibraryProtectionExpireDateValid(value))
			{
				throw new SPException(SPResource.GetString("ExpireDateInPast"));
			}
			try
			{
				DateTime dateTime = value.ToUniversalTime().AddDays(1.0);
				m_spFolder.Properties["vti_irm_IrmExpireDate"] = dateTime.ToString("r", CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				throw new SPException(SPResource.GetString("InvalidExpireDateTimeFormat"));
			}
		}
	}

	internal static string SupportedExtensions => IrmSupportedExtensions;

	internal int PolicySettingsVersion => GetPropertyAsInt32("vti_IrmPolicySettingsVersion", 0);

	internal static bool DisableIrmPolicySettingsState => SPKillSwitch.IsActivated(s_DisableIrmPolicySettingsState, "11/06/2017", "DisableIrmPolicySettingsState");

	internal SPInformationRightsManagementSettingsCommon(SPList spList)
	{
		if (spList == null)
		{
			throw SPUtility.GetStandardArgumentException("spList");
		}
		m_spList = spList;
		m_spFolder = m_spList.RootFolder;
		if (m_spFolder == null)
		{
			throw SPUtility.GetStandardArgumentException("spList.RootFolder");
		}
		m_spWeb = m_spList.ParentWeb;
		m_initialPolicyState = GetPolicyState();
	}

	internal SPInformationRightsManagementSettingsCommon(SPFile spFile, bool denyUserOverride = false)
	{
		if (spFile == null)
		{
			throw SPUtility.GetStandardArgumentException("spFile");
		}
		m_spFile = spFile;
		m_useAdminSettings = denyUserOverride;
		m_spWeb = m_spFile.Web;
		m_initialPolicyState = GetPolicyState();
	}

	private SPInformationRightsManagementSettingsCommon()
	{
	}

	public void Reset()
	{
		PolicyTitle = "";
		PolicyDescription = "";
		EnableLicenseCacheExpire = false;
		LicenseCacheExpireDays = 30;
		EnableDocumentAccessExpire = false;
		DocumentAccessExpireDays = 90;
		EnableGroupProtection = false;
		GroupName = "";
		EnableDocumentBrowserPublishingView = false;
		DisableDocumentBrowserView = false;
		AllowPrint = false;
		AllowScript = false;
		AllowWriteCopy = false;
		Guid tenantId = Guid.Empty;
		if (m_spWeb.Site.SiteSubscription != null)
		{
			tenantId = m_spWeb.Site.SiteSubscription.Id.Id;
		}
		if (SPInformationRightsManagementFileSettings.IsFlightingEnabledForUsingRMSTemplates(tenantId))
		{
			TemplateId = "";
		}
		if (m_spFolder != null)
		{
			DocumentLibraryProtectionExpireDate = GetDateFromDays(30);
		}
	}

	public void Update()
	{
		int num = -1;
		if (m_initialPolicyState != null)
		{
			string policyState = GetPolicyState();
			if (policyState != m_initialPolicyState)
			{
				num = GetPropertyAsInt32("vti_IrmPolicySettingsVersion", 0);
				SetProperty("vti_IrmPolicySettingsVersion", num + 1);
			}
		}
		if (m_spFolder != null)
		{
			m_spFolder.Update();
		}
		else if (m_useAdminSettings)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["vti_irm_dlp_IrmEnabled"] = (IrmEnabled ? 2 : 0);
			if (string.IsNullOrEmpty(TemplateId))
			{
				hashtable["vti_irm_dlp_IrmPrint"] = (AllowPrint ? 2 : 0);
				hashtable["vti_irm_dlp_IrmVBA"] = (AllowScript ? 2 : 0);
				hashtable["vti_irm_dlp_IrmWriteCopy"] = (AllowWriteCopy ? 2 : 0);
				hashtable["vti_irm_dlp_IrmDisableDocumentBrowserView"] = (DisableDocumentBrowserView ? 2 : 0);
				hashtable["vti_irm_dlp_IrmEnableDocumentBrowserPublishingView"] = (EnableDocumentBrowserPublishingView ? 2 : 0);
				hashtable["vti_irm_dlp_IrmOffline"] = (EnableDocumentAccessExpire ? 2 : 0);
				hashtable["vti_irm_dlp_IrmOfflineDays"] = DocumentAccessExpireDays;
				hashtable["vti_irm_dlp_IrmLicenseCacheExpire"] = (EnableLicenseCacheExpire ? 2 : 0);
				hashtable["vti_irm_dlp_IrmLicenseCacheExpireDays"] = LicenseCacheExpireDays;
				hashtable["vti_irm_dlp_IrmTitle"] = PolicyTitle;
				hashtable["vti_irm_dlp_IrmDescription"] = PolicyDescription;
				hashtable["vti_irm_dlp_IrmGroupProtection"] = (EnableGroupProtection ? 2 : 0);
				hashtable["vti_irm_dlp_IrmGroupName"] = GroupName;
			}
			else
			{
				hashtable["vti_irm_dlp_IrmTemplateId"] = TemplateId;
			}
			if (num != -1)
			{
				hashtable["vti_IrmPolicySettingsVersion"] = num + 1;
			}
			object o = null;
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			m_spFile.Web.Request.SetDocMetainfo(m_spFile.Url, o);
		}
		else
		{
			m_spFile.Update();
		}
	}

	internal static bool IsTitleLengthValid(string title)
	{
		if (title == null)
		{
			return false;
		}
		if (title.Length > 255)
		{
			return false;
		}
		return true;
	}

	internal static bool IsTitleCharacterValid(string title)
	{
		char[] anyOf = new char[2] { ';', ':' };
		if (title == null)
		{
			return false;
		}
		if (title.IndexOfAny(anyOf) >= 0)
		{
			return false;
		}
		return true;
	}

	internal static bool IsDescriptionLengthValid(string description)
	{
		if (description == null)
		{
			return false;
		}
		if (description.Length > 1000)
		{
			return false;
		}
		return true;
	}

	internal static bool IsDescriptionCharacterValid(string description)
	{
		char[] anyOf = new char[2] { ';', ':' };
		if (description == null)
		{
			return false;
		}
		if (description.IndexOfAny(anyOf) >= 0)
		{
			return false;
		}
		return true;
	}

	internal static bool IsDocumentLibraryProtectionExpireDateValid(DateTime expireDate)
	{
		expireDate = expireDate.ToUniversalTime();
		DateTime dateTime = DateTime.UtcNow.AddDays(-1.0);
		if (expireDate < dateTime)
		{
			return false;
		}
		return true;
	}

	internal static bool IsDocumentAccessExpireDaysValid(int expireDays)
	{
		if (expireDays < 1 || expireDays > 365)
		{
			return false;
		}
		return true;
	}

	internal static bool IsLicenseCacheExpireDaysValid(int expireDays)
	{
		if (expireDays < 0 || expireDays > 2555)
		{
			return false;
		}
		return true;
	}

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
		if (!regex.Match(groupName).Success)
		{
			return false;
		}
		return true;
	}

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
		Collection<TemplateInfo> templateList = new Collection<TemplateInfo>();
		bool flag = false;
		if (!SPIrmSettingsHelper.GetRMSTemplates(web, out templateList))
		{
			return false;
		}
		return templateList.Any((TemplateInfo template) => template.TemplateId.Equals(templateId, StringComparison.OrdinalIgnoreCase));
	}

	private string GetPropertyAsString(string propertyName, string defaultValue)
	{
		if (!IrmEnabled)
		{
			return defaultValue;
		}
		if (string.IsNullOrEmpty(defaultValue))
		{
			defaultValue = string.Empty;
		}
		object property = GetProperty(propertyName);
		if (property == null)
		{
			return defaultValue;
		}
		return (string)property;
	}

	private int GetPropertyAsInt32(string propertyName, int defaultValue)
	{
		object property = GetProperty(propertyName);
		if (property == null)
		{
			return defaultValue;
		}
		return (int)property;
	}

	private bool GetPropertyAsBool(string propertyName, bool defaultValue)
	{
		if (!IrmEnabled)
		{
			return false;
		}
		object property = GetProperty(propertyName);
		if (property == null)
		{
			return defaultValue;
		}
		return (int)property == 2;
	}

	private void SetBoolProperty(string propertyName, bool settingsValue)
	{
		SetProperty(propertyName, settingsValue ? 2 : 0);
	}

	private DateTime GetDateFromDays(int days)
	{
		if (days < 0)
		{
			throw SPUtility.GetStandardArgumentException("days");
		}
		return DateTime.UtcNow.AddDays(days + 1);
	}

	private object GetProperty(string propertyName)
	{
		if (m_spFolder != null)
		{
			return m_spFolder.Properties[propertyName];
		}
		string key = (m_useAdminSettings ? propertyName.Replace("vti_irm_", "vti_irm_dlp_") : propertyName);
		return m_spFile.GetProperty(key);
	}

	private void SetProperty(string propertyName, object propertyValue)
	{
		if (m_spFolder != null)
		{
			m_spFolder.Properties[propertyName] = propertyValue;
		}
		else
		{
			m_spFile.SetProperty(m_useAdminSettings ? propertyName.Replace("vti_irm_", "vti_irm_dlp_") : propertyName, propertyValue);
		}
	}

	private static string GetSupportedExtensions()
	{
		string text = null;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(IrmProtectorsKeyPath);
			if (registryKey != null)
			{
				List<string> list = new List<string>();
				string[] valueNames = registryKey.GetValueNames();
				foreach (string text2 in valueNames)
				{
					if (registryKey.GetValueKind(text2) != RegistryValueKind.String || !Guid.TryParse(text2, out var result))
					{
						continue;
					}
					string text3 = registryKey.GetValue(text2) as string;
					ULS.SendTraceTag(6689370u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Verbose, "Discovered IRM protector CLSID:{0}  Name:{1}", result, text3);
					if (!string.IsNullOrEmpty(text3))
					{
						int num = text3.LastIndexOf('.') + 1;
						if (num > 0)
						{
							list.Add(text3.Substring(num));
						}
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string item in list)
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(item);
					if (registryKey2 == null || registryKey2.GetValueKind("Extensions") != RegistryValueKind.String)
					{
						continue;
					}
					string text4 = registryKey2.GetValue("Extensions") as string;
					ULS.SendTraceTag(6689371u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Verbose, "Discovered supported extensions for protector: Name:{0}  Extensions:{1}", item, text4);
					if (!string.IsNullOrEmpty(text4))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(text4.ToLowerInvariant());
					}
				}
				text = stringBuilder.ToString();
				ULS.SendTraceTag(6689372u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Discovered IRM supported file types from registry: {0}", text);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(6689373u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "Exception extracting IRM supported file types from registry: {0}", ex3);
		}
		return text;
	}

	internal static SPFileExtensionsCollection GetSupportedFileExtensionCollection()
	{
		if (m_supportedExtensionsCollection == null)
		{
			lock (s_FileExtensionLock)
			{
				if (m_supportedExtensionsCollection == null)
				{
					string supportedExtensions = SupportedExtensions;
					if (!string.IsNullOrEmpty(supportedExtensions))
					{
						string[] fileExtensions = supportedExtensions.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						m_supportedExtensionsCollection = new SPFileExtensionsCollection(fileExtensions, writeRequireFarmAdmin: false);
					}
					else
					{
						ULS.SendTraceTag(22377822u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Received empty Irm supported extensions.");
					}
				}
			}
		}
		return m_supportedExtensionsCollection;
	}

	private string GetPolicyState()
	{
		if (DisableIrmPolicySettingsState)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AllowPrint ? '1' : '0');
		stringBuilder.Append(AllowScript ? '1' : '0');
		stringBuilder.Append(AllowWriteCopy ? '1' : '0');
		stringBuilder.Append(EnableLicenseCacheExpire ? '1' : '0');
		stringBuilder.Append(LicenseCacheExpireDays);
		stringBuilder.Append(EnableGroupProtection ? '1' : '0');
		stringBuilder.Append(GroupName);
		stringBuilder.Append(EnableDocumentAccessExpire ? '1' : '0');
		stringBuilder.Append(DocumentAccessExpireDays);
		stringBuilder.Append(PolicyTitle);
		stringBuilder.Append(PolicyDescription);
		stringBuilder.Append(TemplateId);
		return stringBuilder.ToString();
	}
}
