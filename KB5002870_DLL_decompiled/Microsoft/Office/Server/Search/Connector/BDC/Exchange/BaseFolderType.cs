using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(CalendarFolderType))]
[XmlInclude(typeof(ContactsFolderType))]
[XmlInclude(typeof(FolderType))]
[XmlInclude(typeof(SearchFolderType))]
[XmlInclude(typeof(TasksFolderType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BaseFolderType
{
	private FolderIdType folderIdField;

	private FolderIdType parentFolderIdField;

	private string folderClassField;

	private string displayNameField;

	private int totalCountField;

	private bool totalCountFieldSpecified;

	private int childFolderCountField;

	private bool childFolderCountFieldSpecified;

	private ExtendedPropertyType[] extendedPropertyField;

	private ManagedFolderInformationType managedFolderInformationField;

	private EffectiveRightsType effectiveRightsField;

	public FolderIdType FolderId
	{
		get
		{
			return folderIdField;
		}
		set
		{
			folderIdField = value;
		}
	}

	public FolderIdType ParentFolderId
	{
		get
		{
			return parentFolderIdField;
		}
		set
		{
			parentFolderIdField = value;
		}
	}

	public string FolderClass
	{
		get
		{
			return folderClassField;
		}
		set
		{
			folderClassField = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	public int TotalCount
	{
		get
		{
			return totalCountField;
		}
		set
		{
			totalCountField = value;
		}
	}

	[XmlIgnore]
	public bool TotalCountSpecified
	{
		get
		{
			return totalCountFieldSpecified;
		}
		set
		{
			totalCountFieldSpecified = value;
		}
	}

	public int ChildFolderCount
	{
		get
		{
			return childFolderCountField;
		}
		set
		{
			childFolderCountField = value;
		}
	}

	[XmlIgnore]
	public bool ChildFolderCountSpecified
	{
		get
		{
			return childFolderCountFieldSpecified;
		}
		set
		{
			childFolderCountFieldSpecified = value;
		}
	}

	[XmlElement("ExtendedProperty")]
	public ExtendedPropertyType[] ExtendedProperty
	{
		get
		{
			return extendedPropertyField;
		}
		set
		{
			extendedPropertyField = value;
		}
	}

	public ManagedFolderInformationType ManagedFolderInformation
	{
		get
		{
			return managedFolderInformationField;
		}
		set
		{
			managedFolderInformationField = value;
		}
	}

	public EffectiveRightsType EffectiveRights
	{
		get
		{
			return effectiveRightsField;
		}
		set
		{
			effectiveRightsField = value;
		}
	}
}
