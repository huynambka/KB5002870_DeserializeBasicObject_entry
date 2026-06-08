using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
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

	[XmlElement("ExtendedProperty", Order = 6)]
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

	[XmlElement(Order = 7)]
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

	[XmlElement(Order = 8)]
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
