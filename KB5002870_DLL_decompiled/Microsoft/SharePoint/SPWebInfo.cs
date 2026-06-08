using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebInfo
{
	private string m_strTitle;

	private string m_strDescription;

	private string m_strServerRelUrl;

	private Guid m_id;

	private int m_WebTemplateId;

	private short m_ConfigurationId;

	private DateTime m_LastItemModifiedDate;

	private int m_UIVersion;

	private uint m_language;

	private int m_flags;

	private string m_masterUrl;

	private string m_customMasterUrl;

	private Guid m_appInstanceId;

	private Guid m_siteId;

	private Guid m_parentWebId;

	private DateTime m_timeCreated;

	private short m_dayLastAccessed;

	private bool m_allowMUI;

	private string m_alternateMUICultures;

	private bool m_overwriteMUICultures;

	private string m_themeDefinition;

	private string m_alternateCssUrl;

	private string m_customizedCss;

	private string m_customJavaScriptFileUrl;

	private string m_alternateHeaderUrl;

	private string m_siteLogoUrl;

	public string Title => m_strTitle;

	public string Description => m_strDescription;

	public string ServerRelativeUrl => m_strServerRelUrl;

	public Guid Id => m_id;

	public Guid SiteId => m_siteId;

	public Guid AppInstanceId => m_appInstanceId;

	public bool IsAppWeb => m_appInstanceId != Guid.Empty;

	public uint Language => m_language;

	public int WebTemplateId => m_WebTemplateId;

	public short Configuration => m_ConfigurationId;

	public DateTime LastItemModifiedDate => m_LastItemModifiedDate;

	public int UIVersion => m_UIVersion;

	public bool UIVersionConfigurationEnabled => (m_flags & 0x8000) == 32768;

	public string MasterUrl => m_masterUrl;

	public string CustomMasterUrl => m_customMasterUrl;

	public Guid ParentWebId => m_parentWebId;

	public DateTime TimeCreated => m_timeCreated;

	public short DayLastAccessed => m_dayLastAccessed;

	public bool AllowMUI => m_allowMUI;

	public string AlternateMUICultures => m_alternateMUICultures;

	public bool OverwriteMUICultures => m_overwriteMUICultures;

	public string ThemeDefinition => m_themeDefinition;

	public string AlternateCssUrl => m_alternateCssUrl;

	public string CustomizedCss => m_customizedCss;

	public string CustomJavaScriptFileUrl => m_customJavaScriptFileUrl;

	public string AlternateHeaderUrl => m_alternateHeaderUrl;

	public string SiteLogoUrl => m_siteLogoUrl;

	internal SPWebInfo(string title, string url, Guid id, uint language, string description, int templateid, short configid, string lastmodifiedtime, int uiVersion, int flags, string MasterUrl, string CustomMasterUrl, Guid appInstanceId, Guid siteId, Guid parentWebId, DateTime timeCreated, short dayLastAccessed)
		: this(title, url, id, language, description, templateid, configid, lastmodifiedtime, uiVersion, flags, MasterUrl, CustomMasterUrl, appInstanceId, siteId, parentWebId, timeCreated, dayLastAccessed, allowMUI: false, string.Empty, overwriteMUICultures: false, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty)
	{
	}

	internal SPWebInfo(string title, string url, Guid id, uint language, string description, int templateid, short configid, string lastmodifiedtime, int uiVersion, int flags, string MasterUrl, string CustomMasterUrl, Guid appInstanceId, Guid siteId, Guid parentWebId, DateTime timeCreated, short dayLastAccessed, bool allowMUI, string alternateMUICultures, bool overwriteMUICultures, string themeDefinition, string alternateCssUrl, string customizedCss, string customJavaScriptFileUrl, string alternateHeaderUrl, string siteLogoUrl)
	{
		m_strTitle = title;
		m_strServerRelUrl = url;
		m_id = id;
		m_language = language;
		m_strDescription = description;
		m_WebTemplateId = templateid;
		m_ConfigurationId = configid;
		if (!string.IsNullOrEmpty(lastmodifiedtime))
		{
			m_LastItemModifiedDate = SPUtility.CreateDateTimeFromSqlString(lastmodifiedtime);
		}
		m_UIVersion = uiVersion;
		m_flags = flags;
		m_masterUrl = MasterUrl;
		m_customMasterUrl = CustomMasterUrl;
		m_appInstanceId = appInstanceId;
		m_siteId = siteId;
		m_parentWebId = parentWebId;
		m_timeCreated = timeCreated;
		m_dayLastAccessed = dayLastAccessed;
		m_allowMUI = allowMUI;
		m_alternateMUICultures = alternateMUICultures;
		m_overwriteMUICultures = overwriteMUICultures;
		m_themeDefinition = themeDefinition;
		m_alternateCssUrl = alternateCssUrl;
		m_customizedCss = customizedCss;
		m_customJavaScriptFileUrl = customJavaScriptFileUrl;
		m_alternateHeaderUrl = alternateHeaderUrl;
		m_siteLogoUrl = siteLogoUrl;
	}
}
