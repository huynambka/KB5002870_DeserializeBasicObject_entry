using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProviderInitialData
{
	private string m_Title;

	private string m_Description;

	private string m_DefaultImageUrl;

	private string m_DefaultSipUrl;

	private bool m_IsPickerEnabled;

	private bool m_IsDetailedViewEnabled;

	private bool m_IsHierarchialDisplayEnabled;

	private bool m_IsResultTypeIsJson;

	private SPDefaultResultDisplayType m_resultDisplay;

	private string[] m_TableIndexer;

	private Dictionary<string, string> m_TableViewColumns;

	private SPProviderHierarchyTree[] m_Result;

	private SPProviderSchema[] m_InitialClaimData;

	private string[] m_ResultTypes;

	private string m_EntityTypes;

	private string m_contextUrl;

	[DataMember]
	public string EntityTypes
	{
		get
		{
			return m_EntityTypes;
		}
		set
		{
			m_EntityTypes = value;
		}
	}

	[DataMember]
	public string[] ResultTypes
	{
		get
		{
			return m_ResultTypes;
		}
		set
		{
			m_ResultTypes = value;
		}
	}

	[DataMember]
	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Title = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Description = value;
		}
	}

	[DataMember]
	public string ContextUrl
	{
		get
		{
			return m_contextUrl;
		}
		set
		{
			m_contextUrl = value;
		}
	}

	[DataMember]
	public string DefaultImageUrl
	{
		get
		{
			return m_DefaultImageUrl;
		}
		set
		{
			m_DefaultImageUrl = value;
		}
	}

	[DataMember]
	public string DefaultSipUrl
	{
		get
		{
			return m_DefaultSipUrl;
		}
		set
		{
			m_DefaultSipUrl = value;
		}
	}

	[DataMember]
	public bool DetailedViewEnabled
	{
		get
		{
			return m_IsDetailedViewEnabled;
		}
		set
		{
			m_IsDetailedViewEnabled = value;
		}
	}

	[DataMember]
	public bool HierarchialDisplayEnabled
	{
		get
		{
			return m_IsHierarchialDisplayEnabled;
		}
		set
		{
			m_IsHierarchialDisplayEnabled = value;
		}
	}

	[DataMember]
	public bool ResultTypeIsJson
	{
		get
		{
			return m_IsResultTypeIsJson;
		}
		set
		{
			m_IsResultTypeIsJson = value;
		}
	}

	[DataMember]
	public bool PickerEnabled
	{
		get
		{
			return m_IsPickerEnabled;
		}
		set
		{
			m_IsPickerEnabled = value;
		}
	}

	[DataMember]
	public SPDefaultResultDisplayType ResultDisplay
	{
		get
		{
			return m_resultDisplay;
		}
		set
		{
			m_resultDisplay = value;
		}
	}

	[DataMember]
	public string[] TableIndexer
	{
		get
		{
			return m_TableIndexer;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_TableIndexer = value;
		}
	}

	[DataMember]
	public Dictionary<string, string> TableViewColumns
	{
		get
		{
			return m_TableViewColumns;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_TableViewColumns = value;
		}
	}

	[DataMember]
	public SPProviderHierarchyTree[] InitialHierarchy
	{
		get
		{
			return m_Result;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Result = value;
		}
	}

	[DataMember]
	public SPProviderSchema[] InitialSchema
	{
		get
		{
			return m_InitialClaimData;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_InitialClaimData = value;
		}
	}

	public SPProviderInitialData()
	{
		m_IsDetailedViewEnabled = false;
		m_IsHierarchialDisplayEnabled = false;
		m_IsResultTypeIsJson = false;
		m_resultDisplay = SPDefaultResultDisplayType.TableView;
	}
}
