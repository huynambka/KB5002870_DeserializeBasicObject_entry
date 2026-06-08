using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropertyInfo
{
	private string m_strName = string.Empty;

	private string m_strDisplayName = string.Empty;

	private string m_strType = string.Empty;

	private bool m_bIsMultiValue;

	private int m_intLength;

	private bool m_bIsImported;

	private ChoiceTypes m_ctChoiceType;

	private bool m_bAllowPolicyOverride;

	private Privacy m_DefaultPrivacy = Privacy.NotSet;

	private bool m_bIsAlias;

	private bool m_bIsColleagueEventLog;

	private bool m_bIsRequired;

	private bool m_bIsUserEditable;

	private bool m_bIsVisibleOnEditor;

	private bool m_bIsVisibleOnViewer;

	private bool m_bReplicable;

	private bool m_bUserOverridePrivacy;

	private bool m_bIsSystem;

	private string m_strDescription = string.Empty;

	private int m_displayOrder;

	private int m_maximumShown;

	private bool m_bIsSearchable;

	private string m_strManagedPropertyName = string.Empty;

	private bool m_bIsAdminEditable;

	private Guid? m_termSetId = null;

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
		}
	}

	public string Description
	{
		get
		{
			return m_strDescription;
		}
		set
		{
			m_strDescription = value;
		}
	}

	public int DisplayOrder
	{
		get
		{
			return m_displayOrder;
		}
		set
		{
			m_displayOrder = value;
		}
	}

	public int MaximumShown
	{
		get
		{
			return m_maximumShown;
		}
		set
		{
			m_maximumShown = value;
		}
	}

	public bool IsAdminEditable
	{
		get
		{
			return m_bIsAdminEditable;
		}
		set
		{
			m_bIsAdminEditable = value;
		}
	}

	public bool IsSearchable
	{
		get
		{
			return m_bIsSearchable;
		}
		set
		{
			m_bIsSearchable = value;
		}
	}

	public bool IsSystem
	{
		get
		{
			return m_bIsSystem;
		}
		set
		{
			m_bIsSystem = value;
		}
	}

	public string ManagedPropertyName
	{
		get
		{
			return m_strManagedPropertyName;
		}
		set
		{
			m_strManagedPropertyName = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}

	public string Type
	{
		get
		{
			return m_strType;
		}
		set
		{
			m_strType = value;
		}
	}

	public bool AllowPolicyOverride
	{
		get
		{
			return m_bAllowPolicyOverride;
		}
		set
		{
			m_bAllowPolicyOverride = value;
		}
	}

	public Privacy DefaultPrivacy
	{
		get
		{
			return m_DefaultPrivacy;
		}
		set
		{
			m_DefaultPrivacy = value;
		}
	}

	public bool IsAlias
	{
		get
		{
			return m_bIsAlias;
		}
		set
		{
			m_bIsAlias = value;
		}
	}

	public bool IsColleagueEventLog
	{
		get
		{
			return m_bIsColleagueEventLog;
		}
		set
		{
			m_bIsColleagueEventLog = value;
		}
	}

	public bool IsRequired
	{
		get
		{
			return m_bIsRequired;
		}
		set
		{
			m_bIsRequired = value;
		}
	}

	public bool IsUserEditable
	{
		get
		{
			return m_bIsUserEditable;
		}
		set
		{
			m_bIsUserEditable = value;
		}
	}

	public bool IsVisibleOnEditor
	{
		get
		{
			return m_bIsVisibleOnEditor;
		}
		set
		{
			m_bIsVisibleOnEditor = value;
		}
	}

	public bool IsVisibleOnViewer
	{
		get
		{
			return m_bIsVisibleOnViewer;
		}
		set
		{
			m_bIsVisibleOnViewer = value;
		}
	}

	public bool IsReplicable
	{
		get
		{
			return m_bReplicable;
		}
		set
		{
			m_bReplicable = value;
		}
	}

	public bool UserOverridePrivacy
	{
		get
		{
			return m_bUserOverridePrivacy;
		}
		set
		{
			m_bUserOverridePrivacy = value;
		}
	}

	public int Length
	{
		get
		{
			return m_intLength;
		}
		set
		{
			m_intLength = value;
		}
	}

	public bool IsImported
	{
		get
		{
			return m_bIsImported;
		}
		set
		{
			m_bIsImported = value;
		}
	}

	public bool IsMultiValue
	{
		get
		{
			return m_bIsMultiValue;
		}
		set
		{
			m_bIsMultiValue = value;
		}
	}

	public ChoiceTypes ChoiceType
	{
		get
		{
			return m_ctChoiceType;
		}
		set
		{
			m_ctChoiceType = value;
		}
	}

	public Guid? TermSetId
	{
		get
		{
			return m_termSetId;
		}
		set
		{
			m_termSetId = value;
		}
	}

	public PropertyInfo()
	{
	}

	internal PropertyInfo(Property prop)
	{
		IsImported = prop.IsImported;
		Name = prop.Name;
		Length = prop.Length;
		IsMultiValue = prop.IsMultivalued;
		DisplayName = prop.DisplayName;
		Type = prop.Type;
		AllowPolicyOverride = prop.AllowPolicyOverride;
		DefaultPrivacy = prop.DefaultPrivacy;
		IsAlias = prop.IsAlias;
		IsColleagueEventLog = prop.IsColleagueEventLog;
		IsRequired = prop.IsRequired;
		IsUserEditable = prop.IsUserEditable;
		IsVisibleOnEditor = prop.IsVisibleOnEditor;
		IsVisibleOnViewer = prop.IsVisibleOnViewer;
		IsReplicable = prop.IsReplicable;
		UserOverridePrivacy = prop.UserOverridePrivacy;
		Description = prop.Description;
		DisplayOrder = prop.DisplayOrder;
		MaximumShown = prop.MaximumShown;
		IsAdminEditable = prop.IsAdminEditable;
		IsSearchable = prop.IsSearchable;
		IsSystem = prop.IsSystem;
		ManagedPropertyName = prop.ManagedPropertyName;
		TermSetId = prop.SubtypeProperty.CoreProperty.TermSetId;
		ChoiceType = prop.ChoiceType;
	}
}
