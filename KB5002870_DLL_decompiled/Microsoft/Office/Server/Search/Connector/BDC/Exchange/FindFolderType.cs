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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class FindFolderType : BaseRequestType
{
	private FolderResponseShapeType folderShapeField;

	private BasePagingType itemField;

	private RestrictionType restrictionField;

	private BaseFolderIdType[] parentFolderIdsField;

	private FolderQueryTraversalType traversalField;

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

	[XmlElement("FractionalPageFolderView", typeof(FractionalPageViewType))]
	[XmlElement("IndexedPageFolderView", typeof(IndexedPageViewType))]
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
