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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class FindFolderType : BaseRequestType
{
	private FolderResponseShapeType folderShapeField;

	private BasePagingType itemField;

	private RestrictionType restrictionField;

	private BaseFolderIdType[] parentFolderIdsField;

	private FolderQueryTraversalType traversalField;

	[XmlElement(Order = 0)]
	public FolderResponseShapeType FolderShape
	{
		get
		{
			return folderShapeField;
		}
		set
		{
			folderShapeField = value;
		}
	}

	[XmlElement("FractionalPageFolderView", typeof(FractionalPageViewType), Order = 1)]
	[XmlElement("IndexedPageFolderView", typeof(IndexedPageViewType), Order = 1)]
	public BasePagingType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlElement(Order = 2)]
	public RestrictionType Restriction
	{
		get
		{
			return restrictionField;
		}
		set
		{
			restrictionField = value;
		}
	}

	[XmlArray(Order = 3)]
	[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public BaseFolderIdType[] ParentFolderIds
	{
		get
		{
			return parentFolderIdsField;
		}
		set
		{
			parentFolderIdsField = value;
		}
	}

	[XmlAttribute]
	public FolderQueryTraversalType Traversal
	{
		get
		{
			return traversalField;
		}
		set
		{
			traversalField = value;
		}
	}
}
