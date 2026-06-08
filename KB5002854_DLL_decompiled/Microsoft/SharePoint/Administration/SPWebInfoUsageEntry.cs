using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid? m_WebId;

	private Guid? m_ContentDBId;

	private Guid? m_SiteId;

	private Guid? m_ParentWebId;

	private DateTime m_TimeCreated;

	private DateTime? m_DayLastAccessed;

	private int m_WebTemplate;

	private string m_MasterUrl;

	private string m_CustomMasterUrl;

	private uint m_Language;

	private bool m_AllowMUI;

	private string m_AlternateMUICultures;

	private bool m_OverwriteMUICultures;

	private string m_ThemeDefinition;

	private string m_AlternateCssUrl;

	private string m_CustomizedCss;

	private string m_CustomJavaScriptFileUrl;

	private string m_AlternateHeaderUrl;

	private string m_SiteLogoUrl;

	public override Type ParentType => typeof(SPWebInfoUsageDefinition);

	public Guid? WebId
	{
		get
		{
			return m_WebId;
		}
		set
		{
			m_WebId = value;
		}
	}

	public Guid? ContentDBId
	{
		get
		{
			return m_ContentDBId;
		}
		set
		{
			m_ContentDBId = value;
		}
	}

	public Guid? SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public uint Language
	{
		get
		{
			return m_Language;
		}
		set
		{
			m_Language = value;
		}
	}

	public Guid? ParentWebId
	{
		get
		{
			return m_ParentWebId;
		}
		set
		{
			m_ParentWebId = value;
		}
	}

	public DateTime TimeCreated
	{
		get
		{
			return m_TimeCreated;
		}
		set
		{
			m_TimeCreated = value;
		}
	}

	public DateTime? DayLastAccessed
	{
		get
		{
			return m_DayLastAccessed;
		}
		set
		{
			m_DayLastAccessed = value;
		}
	}

	public int WebTemplate
	{
		get
		{
			return m_WebTemplate;
		}
		set
		{
			m_WebTemplate = value;
		}
	}

	public string MasterUrl
	{
		get
		{
			return m_MasterUrl;
		}
		set
		{
			m_MasterUrl = value;
		}
	}

	public string CustomMasterUrl
	{
		get
		{
			return m_CustomMasterUrl;
		}
		set
		{
			m_CustomMasterUrl = value;
		}
	}

	public bool AllowMUI
	{
		get
		{
			return m_AllowMUI;
		}
		set
		{
			m_AllowMUI = value;
		}
	}

	public string AlternateMUICultures
	{
		get
		{
			return m_AlternateMUICultures;
		}
		set
		{
			m_AlternateMUICultures = value;
		}
	}

	public bool OverwriteMUICultures
	{
		get
		{
			return m_OverwriteMUICultures;
		}
		set
		{
			m_OverwriteMUICultures = value;
		}
	}

	public string ThemeDefinition
	{
		get
		{
			return m_ThemeDefinition;
		}
		set
		{
			m_ThemeDefinition = value;
		}
	}

	public string AlternateCssUrl
	{
		get
		{
			return m_AlternateCssUrl;
		}
		set
		{
			m_AlternateCssUrl = value;
		}
	}

	public string CustomizedCss
	{
		get
		{
			return m_CustomizedCss;
		}
		set
		{
			m_CustomizedCss = value;
		}
	}

	public string CustomJavaScriptFileUrl
	{
		get
		{
			return m_CustomJavaScriptFileUrl;
		}
		set
		{
			m_CustomJavaScriptFileUrl = value;
		}
	}

	public string AlternateHeaderUrl
	{
		get
		{
			return m_AlternateHeaderUrl;
		}
		set
		{
			m_AlternateHeaderUrl = value;
		}
	}

	public string SiteLogoUrl
	{
		get
		{
			return m_SiteLogoUrl;
		}
		set
		{
			m_SiteLogoUrl = value;
		}
	}

	internal SPWebInfoUsageEntry()
	{
	}

	internal SPWebInfoUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid?>("WebId", out m_WebId);
		info.TryGetValue<Guid?>("ContentDBId", out m_ContentDBId);
		info.TryGetValue<Guid?>("SiteId", out m_SiteId);
		info.TryGetValue<Guid?>("ParentWebId", out m_ParentWebId);
		info.TryGetValue<DateTime>("TimeCreated", out m_TimeCreated);
		info.TryGetValue<DateTime?>("DayLastAccessed", out m_DayLastAccessed);
		info.TryGetValue<int>("WebTemplate", out m_WebTemplate);
		info.TryGetValue<string>("MasterUrl", out m_MasterUrl);
		info.TryGetValue<string>("CustomMasterUrl", out m_CustomMasterUrl);
		info.TryGetValue<uint>("Language", out m_Language);
		info.TryGetValue<bool>("AllowMUI", out m_AllowMUI);
		info.TryGetValue<string>("AlternateMUICultures", out m_AlternateMUICultures);
		info.TryGetValue<bool>("OverwriteMUICultures", out m_OverwriteMUICultures);
		info.TryGetValue<string>("ThemeDefinition", out m_ThemeDefinition);
		info.TryGetValue<string>("AlternateCSSUrl", out m_AlternateCssUrl);
		info.TryGetValue<string>("CustomizedCss", out m_CustomizedCss);
		info.TryGetValue<string>("CustomJSUrl", out m_CustomJavaScriptFileUrl);
		info.TryGetValue<string>("AlternateHeaderURL", out m_AlternateHeaderUrl);
		info.TryGetValue<string>("SiteLogoURL", out m_SiteLogoUrl);
	}

	public SPWebInfoUsageEntry(object[] value)
		: base(value)
	{
		m_WebId = (Guid?)value[SPUsageEntry.CommonColumnCount];
		m_ContentDBId = (Guid?)value[SPUsageEntry.CommonColumnCount + 1];
		m_SiteId = (Guid?)value[SPUsageEntry.CommonColumnCount + 2];
		m_ParentWebId = (Guid?)value[SPUsageEntry.CommonColumnCount + 3];
		m_TimeCreated = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
		m_DayLastAccessed = (DateTime?)value[SPUsageEntry.CommonColumnCount + 5];
		m_WebTemplate = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_MasterUrl = (string)value[SPUsageEntry.CommonColumnCount + 7];
		m_CustomMasterUrl = (string)value[SPUsageEntry.CommonColumnCount + 8];
		m_Language = (uint)value[SPUsageEntry.CommonColumnCount + 9];
		m_AllowMUI = (bool)value[SPUsageEntry.CommonColumnCount + 10];
		m_AlternateMUICultures = (string)value[SPUsageEntry.CommonColumnCount + 11];
		m_OverwriteMUICultures = (bool)value[SPUsageEntry.CommonColumnCount + 12];
		m_ThemeDefinition = (string)value[SPUsageEntry.CommonColumnCount + 13];
		m_AlternateCssUrl = (string)value[SPUsageEntry.CommonColumnCount + 14];
		m_CustomizedCss = (string)value[SPUsageEntry.CommonColumnCount + 15];
		m_CustomJavaScriptFileUrl = (string)value[SPUsageEntry.CommonColumnCount + 16];
		m_AlternateHeaderUrl = (string)value[SPUsageEntry.CommonColumnCount + 17];
		m_SiteLogoUrl = (string)value[SPUsageEntry.CommonColumnCount + 18];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("WebId", m_WebId);
		info.AddValue("ContentDBId", m_ContentDBId);
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("ParentWebId", m_ParentWebId);
		info.AddValue("TimeCreated", m_TimeCreated);
		info.AddValue("DayLastAccessed", m_DayLastAccessed);
		info.AddValue("WebTemplate", m_WebTemplate);
		info.AddValue("MasterUrl", m_MasterUrl);
		info.AddValue("CustomMasterUrl", m_CustomMasterUrl);
		info.AddValue("Language", m_Language);
		info.AddValue("AllowMUI", m_AllowMUI);
		info.AddValue("AlternateMUICultures", m_AlternateMUICultures);
		info.AddValue("OverwriteMUICultures", m_OverwriteMUICultures);
		info.AddValue("ThemeDefinition", m_ThemeDefinition);
		info.AddValue("AlternateCssUrl", m_AlternateCssUrl);
		info.AddValue("CustomizedCss", m_CustomizedCss);
		info.AddValue("CustomJavaScriptFileUrl", m_CustomJavaScriptFileUrl);
		info.AddValue("AlternateHeaderUrl", m_AlternateHeaderUrl);
		info.AddValue("SiteLogoUrl", m_SiteLogoUrl);
	}
}
