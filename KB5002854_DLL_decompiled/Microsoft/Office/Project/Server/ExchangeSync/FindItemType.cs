using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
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

	private string queryStringField;

	private ItemQueryTraversalType traversalField;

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

	[XmlElement("CalendarView", typeof(CalendarViewType))]
	[XmlElement("ContactsView", typeof(ContactsViewType))]
	[XmlElement("FractionalPageItemView", typeof(FractionalPageViewType))]
	[XmlElement("IndexedPageItemView", typeof(IndexedPageViewType))]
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

	[XmlElement("DistinguishedGroupBy", typeof(DistinguishedGroupByType))]
	[XmlElement("GroupBy", typeof(GroupByType))]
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

	public string QueryString
	{
		get
		{
			return queryStringField;
		}
		set
		{
			queryStringField = value;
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
