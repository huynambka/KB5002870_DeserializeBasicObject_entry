using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPListInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_SiteId;

	private Guid m_WebId;

	private Guid m_ListId;

	private int m_BaseType;

	private int m_ServerTemplate;

	private DateTime m_Created;

	private Guid m_ScopeId;

	private DateTime m_Modified;

	private int m_Version;

	private Guid m_Template;

	private int m_ItemCount;

	private bool m_Followable;

	private int m_SampleType;

	private double m_SamplePercentage;

	private ulong m_Flags;

	private bool m_IrmEnabled;

	private bool m_IrmExpire;

	private bool m_IrmReject;

	private Guid m_ContentDBId;

	private int m_ContentTypesCount;

	private int m_CustomFieldsCount;

	private int m_RequiredFieldsCount;

	private int m_ViewsCount;

	private int m_DefaultItemOpenSetting;

	private int m_VersioningSetting;

	private bool m_DefaultViewCustomized;

	private bool m_HasCustomDocumentTemplate;

	private bool m_HasCustomSortField;

	private bool m_HasGroupByView;

	private bool m_HasCustomFilter;

	private bool m_CheckInCheckOutRequired;

	private bool m_HasValidationFormulas;

	private bool m_HasWorkflows;

	private string m_FieldTypesString;

	private bool m_SystemList;

	private int m_CustomFilterCount;

	private int m_CustomSortCount;

	private int m_GroupByCount;

	public override Type ParentType => typeof(SPListInfoUsageDefinition);

	public Guid SiteId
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

	public Guid WebId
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

	public Guid ListId
	{
		get
		{
			return m_ListId;
		}
		set
		{
			m_ListId = value;
		}
	}

	public int BaseType
	{
		get
		{
			return m_BaseType;
		}
		set
		{
			m_BaseType = value;
		}
	}

	public int ServerTemplate
	{
		get
		{
			return m_ServerTemplate;
		}
		set
		{
			m_ServerTemplate = value;
		}
	}

	public DateTime Created
	{
		get
		{
			return m_Created;
		}
		set
		{
			m_Created = value;
		}
	}

	public Guid ScopeId
	{
		get
		{
			return m_ScopeId;
		}
		set
		{
			m_ScopeId = value;
		}
	}

	public DateTime Modified
	{
		get
		{
			return m_Modified;
		}
		set
		{
			m_Modified = value;
		}
	}

	public int Version
	{
		get
		{
			return m_Version;
		}
		set
		{
			m_Version = value;
		}
	}

	public Guid Template
	{
		get
		{
			return m_Template;
		}
		set
		{
			m_Template = value;
		}
	}

	public int ItemCount
	{
		get
		{
			return m_ItemCount;
		}
		set
		{
			m_ItemCount = value;
		}
	}

	public bool Followable
	{
		get
		{
			return m_Followable;
		}
		set
		{
			m_Followable = value;
		}
	}

	public int SampleType
	{
		get
		{
			return m_SampleType;
		}
		set
		{
			m_SampleType = value;
		}
	}

	public double SamplePercentage
	{
		get
		{
			return m_SamplePercentage;
		}
		set
		{
			m_SamplePercentage = value;
		}
	}

	public ulong Flags
	{
		get
		{
			return m_Flags;
		}
		set
		{
			m_Flags = value;
		}
	}

	public bool IrmEnabled
	{
		get
		{
			return m_IrmEnabled;
		}
		set
		{
			m_IrmEnabled = value;
		}
	}

	public bool IrmExpire
	{
		get
		{
			return m_IrmExpire;
		}
		set
		{
			m_IrmExpire = value;
		}
	}

	public bool IrmReject
	{
		get
		{
			return m_IrmReject;
		}
		set
		{
			m_IrmReject = value;
		}
	}

	public Guid ContentDBId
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

	public int ViewsCount
	{
		get
		{
			return m_ViewsCount;
		}
		set
		{
			m_ViewsCount = value;
		}
	}

	public int ContentTypesCount
	{
		get
		{
			return m_ContentTypesCount;
		}
		set
		{
			m_ContentTypesCount = value;
		}
	}

	public int RequiredFieldsCount
	{
		get
		{
			return m_RequiredFieldsCount;
		}
		set
		{
			m_RequiredFieldsCount = value;
		}
	}

	public int CustomFieldsCount
	{
		get
		{
			return m_CustomFieldsCount;
		}
		set
		{
			m_CustomFieldsCount = value;
		}
	}

	public int DefaultItemOpenSetting
	{
		get
		{
			return m_DefaultItemOpenSetting;
		}
		set
		{
			m_DefaultItemOpenSetting = value;
		}
	}

	public int VersioningSetting
	{
		get
		{
			return m_VersioningSetting;
		}
		set
		{
			m_VersioningSetting = value;
		}
	}

	public bool CheckInCheckOutRequired
	{
		get
		{
			return m_CheckInCheckOutRequired;
		}
		set
		{
			m_CheckInCheckOutRequired = value;
		}
	}

	public bool DefaultViewCustomized
	{
		get
		{
			return m_DefaultViewCustomized;
		}
		set
		{
			m_DefaultViewCustomized = value;
		}
	}

	public bool HasCustomDocumentTemplate
	{
		get
		{
			return m_HasCustomDocumentTemplate;
		}
		set
		{
			m_HasCustomDocumentTemplate = value;
		}
	}

	public bool HasCustomSortField
	{
		get
		{
			return m_HasCustomSortField;
		}
		set
		{
			m_HasCustomSortField = value;
		}
	}

	public bool HasGroupByView
	{
		get
		{
			return m_HasGroupByView;
		}
		set
		{
			m_HasGroupByView = value;
		}
	}

	public bool HasCustomFilter
	{
		get
		{
			return m_HasCustomFilter;
		}
		set
		{
			m_HasCustomFilter = value;
		}
	}

	public bool HasValidationFormulas
	{
		get
		{
			return m_HasValidationFormulas;
		}
		set
		{
			m_HasValidationFormulas = value;
		}
	}

	public bool HasWorkflows
	{
		get
		{
			return m_HasWorkflows;
		}
		set
		{
			m_HasWorkflows = value;
		}
	}

	public string FieldTypesString
	{
		get
		{
			return m_FieldTypesString;
		}
		set
		{
			m_FieldTypesString = value;
		}
	}

	public bool SystemList
	{
		get
		{
			return m_SystemList;
		}
		set
		{
			m_SystemList = value;
		}
	}

	public int CustomFilterCount
	{
		get
		{
			return m_CustomFilterCount;
		}
		set
		{
			m_CustomFilterCount = value;
		}
	}

	public int CustomSortCount
	{
		get
		{
			return m_CustomSortCount;
		}
		set
		{
			m_CustomSortCount = value;
		}
	}

	public int GroupByCount
	{
		get
		{
			return m_GroupByCount;
		}
		set
		{
			m_GroupByCount = value;
		}
	}

	internal SPListInfoUsageEntry()
	{
	}

	internal SPListInfoUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<Guid>("WebId", out m_WebId);
		info.TryGetValue<Guid>("ListId", out m_ListId);
		info.TryGetValue<int>("BaseType", out m_BaseType);
		info.TryGetValue<int>("ServerTemplate", out m_ServerTemplate);
		info.TryGetValue<DateTime>("Created", out m_Created);
		info.TryGetValue<Guid>("ScopeId", out m_ScopeId);
		info.TryGetValue<DateTime>("Modified", out m_Modified);
		info.TryGetValue<int>("Version", out m_Version);
		info.TryGetValue<Guid>("Template", out m_Template);
		info.TryGetValue<int>("ItemCount", out m_ItemCount);
		info.TryGetValue<bool>("Followable", out m_Followable);
		info.TryGetValue<int>("SampleType", out m_SampleType);
		info.TryGetValue<double>("SamplePercentage", out m_SamplePercentage);
		info.TryGetValue<ulong>("Flags", out m_Flags);
		info.TryGetValue<bool>("IrmEnabled", out m_IrmEnabled);
		info.TryGetValue<bool>("IrmExpire", out m_IrmExpire);
		info.TryGetValue<bool>("IrmReject", out m_IrmReject);
		info.TryGetValue<Guid>("ContentDBId", out m_ContentDBId);
		info.TryGetValue<int>("ContentTypeCount", out m_ContentTypesCount);
		info.TryGetValue<int>("CustomFieldsCount", out m_CustomFieldsCount);
		info.TryGetValue<int>("RequiredFieldsCount", out m_RequiredFieldsCount);
		info.TryGetValue<int>("ViewsCount", out m_ViewsCount);
		info.TryGetValue<int>("DefaultItemOpenSetting", out m_DefaultItemOpenSetting);
		info.TryGetValue<int>("VersioningSetting", out m_VersioningSetting);
		info.TryGetValue<bool>("DefaultViewCustomized", out m_DefaultViewCustomized);
		info.TryGetValue<bool>("HasCustomDocumentTemplate", out m_HasCustomDocumentTemplate);
		info.TryGetValue<bool>("HasCustomSortField", out m_HasCustomSortField);
		info.TryGetValue<bool>("HasGroupByView", out m_HasGroupByView);
		info.TryGetValue<bool>("HasCustomSortFilter", out m_HasCustomFilter);
		info.TryGetValue<bool>("CheckInCheckOutRequired", out m_CheckInCheckOutRequired);
		info.TryGetValue<bool>("HasValidationFormulas", out m_HasValidationFormulas);
		info.TryGetValue<bool>("HasWorkflows", out m_HasWorkflows);
		info.TryGetValue<string>("FieldTypesString", out m_FieldTypesString);
		info.TryGetValue<bool>("SystemList", out m_SystemList);
		info.TryGetValue<int>("CustomFilterCount", out m_CustomFilterCount);
		info.TryGetValue<int>("CustomSortCount", out m_CustomSortCount);
		info.TryGetValue<int>("GroupByCount", out m_GroupByCount);
	}

	public SPListInfoUsageEntry(object[] value)
		: base(value)
	{
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount];
		m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
		m_ListId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_BaseType = (int)value[SPUsageEntry.CommonColumnCount + 3];
		m_ServerTemplate = (int)value[SPUsageEntry.CommonColumnCount + 4];
		m_Created = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
		m_ScopeId = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
		m_Modified = (DateTime)value[SPUsageEntry.CommonColumnCount + 7];
		m_Version = (int)value[SPUsageEntry.CommonColumnCount + 8];
		m_Template = (Guid)value[SPUsageEntry.CommonColumnCount + 9];
		m_ItemCount = (int)value[SPUsageEntry.CommonColumnCount + 10];
		m_Followable = (bool)value[SPUsageEntry.CommonColumnCount + 11];
		m_SampleType = (int)value[SPUsageEntry.CommonColumnCount + 12];
		m_SamplePercentage = (double)value[SPUsageEntry.CommonColumnCount + 13];
		m_Flags = (ulong)value[SPUsageEntry.CommonColumnCount + 14];
		m_IrmEnabled = (bool)value[SPUsageEntry.CommonColumnCount + 15];
		m_IrmExpire = (bool)value[SPUsageEntry.CommonColumnCount + 16];
		m_IrmReject = (bool)value[SPUsageEntry.CommonColumnCount + 17];
		m_ContentDBId = (Guid)value[SPUsageEntry.CommonColumnCount + 18];
		m_ContentTypesCount = (int)value[SPUsageEntry.CommonColumnCount + 19];
		m_CustomFieldsCount = (int)value[SPUsageEntry.CommonColumnCount + 20];
		m_RequiredFieldsCount = (int)value[SPUsageEntry.CommonColumnCount + 21];
		m_ViewsCount = (int)value[SPUsageEntry.CommonColumnCount + 22];
		m_DefaultItemOpenSetting = (int)value[SPUsageEntry.CommonColumnCount + 23];
		m_VersioningSetting = (int)value[SPUsageEntry.CommonColumnCount + 24];
		m_DefaultViewCustomized = (bool)value[SPUsageEntry.CommonColumnCount + 25];
		m_HasCustomDocumentTemplate = (bool)value[SPUsageEntry.CommonColumnCount + 26];
		m_HasCustomSortField = (bool)value[SPUsageEntry.CommonColumnCount + 27];
		m_HasGroupByView = (bool)value[SPUsageEntry.CommonColumnCount + 28];
		m_HasCustomFilter = (bool)value[SPUsageEntry.CommonColumnCount + 29];
		m_CheckInCheckOutRequired = (bool)value[SPUsageEntry.CommonColumnCount + 30];
		m_HasValidationFormulas = (bool)value[SPUsageEntry.CommonColumnCount + 31];
		m_HasWorkflows = (bool)value[SPUsageEntry.CommonColumnCount + 32];
		m_FieldTypesString = (string)value[SPUsageEntry.CommonColumnCount + 33];
		m_SystemList = (bool)value[SPUsageEntry.CommonColumnCount + 34];
		m_CustomFilterCount = (int)value[SPUsageEntry.CommonColumnCount + 35];
		m_CustomSortCount = (int)value[SPUsageEntry.CommonColumnCount + 36];
		m_GroupByCount = (int)value[SPUsageEntry.CommonColumnCount + 37];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("WebId", m_WebId);
		info.AddValue("ListId", m_ListId);
		info.AddValue("BaseType", m_BaseType);
		info.AddValue("ServerTemplate", m_ServerTemplate);
		info.AddValue("Created", m_Created);
		info.AddValue("ScopeId", m_ScopeId);
		info.AddValue("Modified", m_Modified);
		info.AddValue("Version", m_Version);
		info.AddValue("Template", m_Template);
		info.AddValue("ItemCount", m_ItemCount);
		info.AddValue("Followable", m_Followable);
		info.AddValue("SampleType", m_SampleType);
		info.AddValue("SamplePercentage", m_SamplePercentage);
		info.AddValue("Flags", m_Flags);
		info.AddValue("IrmEnabled", m_IrmEnabled);
		info.AddValue("IrmExpire", m_IrmExpire);
		info.AddValue("IrmReject", m_IrmReject);
		info.AddValue("ContentDBId", m_ContentDBId);
		info.AddValue("ContentTypeCount", m_ContentTypesCount);
		info.AddValue("CustomFieldsCount", m_CustomFieldsCount);
		info.AddValue("RequiredFieldsCount", m_RequiredFieldsCount);
		info.AddValue("ViewsCount", m_ViewsCount);
		info.AddValue("DefaultItemOpenSetting", m_DefaultItemOpenSetting);
		info.AddValue("VersioningSetting", m_VersioningSetting);
		info.AddValue("DefaultViewCustomized", m_DefaultViewCustomized);
		info.AddValue("HasCustomDocumentTemplate", m_HasCustomDocumentTemplate);
		info.AddValue("HasCustomSortField", m_HasCustomSortField);
		info.AddValue("HasGroupByView", m_HasGroupByView);
		info.AddValue("HasCustomSortFilter", m_HasCustomFilter);
		info.AddValue("CheckInCheckOutRequired", m_CheckInCheckOutRequired);
		info.AddValue("HasValidationFormulas", m_HasValidationFormulas);
		info.AddValue("HasWorkflows", m_HasWorkflows);
		info.AddValue("FieldTypesString", m_FieldTypesString);
		info.AddValue("SystemList", m_SystemList);
		info.AddValue("CustomFilterCount", m_CustomFilterCount);
		info.AddValue("CustomSortCount", m_CustomSortCount);
		info.AddValue("GroupByCount", m_GroupByCount);
	}
}
