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
public class FindItemType : BaseRequestType
{
	private ItemResponseShapeType itemShapeField;

	private BasePagingType itemField;

	private BaseGroupByType item1Field;

	private RestrictionType restrictionField;

	private FieldOrderType[] sortOrderField;

	private BaseFolderIdType[] parentFolderIdsField;

	private ItemQueryTraversalType traversalField;

	[XmlElement(Order = 0)]
	public ItemResponseShapeType ItemShape
	{
		get
		{
			return itemShapeField;
		}
		set
		{
			itemShapeField = value;
		}
	}

	[XmlElement("CalendarView", typeof(CalendarViewType), Order = 1)]
	[XmlElement("ContactsView", typeof(ContactsViewType), Order = 1)]
	[XmlElement("FractionalPageItemView", typeof(FractionalPageViewType), Order = 1)]
	[XmlElement("IndexedPageItemView", typeof(IndexedPageViewType), Order = 1)]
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

	[XmlElement("DistinguishedGroupBy", typeof(DistinguishedGroupByType), Order = 2)]
	[XmlElement("GroupBy", typeof(GroupByType), Order = 2)]
	public BaseGroupByType Item1
	{
		get
		{
			return item1Field;
		}
		set
		{
			item1Field = value;
		}
	}

	[XmlElement(Order = 3)]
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

	[XmlArray(Order = 4)]
	[XmlArrayItem("FieldOrder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public FieldOrderType[] SortOrder
	{
		get
		{
			return sortOrderField;
		}
		set
		{
			sortOrderField = value;
		}
	}

	[XmlArray(Order = 5)]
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
	public ItemQueryTraversalType Traversal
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
