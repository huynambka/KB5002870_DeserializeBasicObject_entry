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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FindFolderParentType
{
	private BaseFolderType[] foldersField;

	private int indexedPagingOffsetField;

	private bool indexedPagingOffsetFieldSpecified;

	private int numeratorOffsetField;

	private bool numeratorOffsetFieldSpecified;

	private int absoluteDenominatorField;

	private bool absoluteDenominatorFieldSpecified;

	private bool includesLastItemInRangeField;

	private bool includesLastItemInRangeFieldSpecified;

	private int totalItemsInViewField;

	private bool totalItemsInViewFieldSpecified;

	[XmlArray(Order = 0)]
	[XmlArrayItem("CalendarFolder", typeof(CalendarFolderType), IsNullable = false)]
	[XmlArrayItem("ContactsFolder", typeof(ContactsFolderType), IsNullable = false)]
	[XmlArrayItem("Folder", typeof(FolderType), IsNullable = false)]
	[XmlArrayItem("SearchFolder", typeof(SearchFolderType), IsNullable = false)]
	[XmlArrayItem("TasksFolder", typeof(TasksFolderType), IsNullable = false)]
	public BaseFolderType[] Folders
	{
		get
		{
			return foldersField;
		}
		set
		{
			foldersField = value;
		}
	}

	[XmlAttribute]
	public int IndexedPagingOffset
	{
		get
		{
			return indexedPagingOffsetField;
		}
		set
		{
			indexedPagingOffsetField = value;
		}
	}

	[XmlIgnore]
	public bool IndexedPagingOffsetSpecified
	{
		get
		{
			return indexedPagingOffsetFieldSpecified;
		}
		set
		{
			indexedPagingOffsetFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int NumeratorOffset
	{
		get
		{
			return numeratorOffsetField;
		}
		set
		{
			numeratorOffsetField = value;
		}
	}

	[XmlIgnore]
	public bool NumeratorOffsetSpecified
	{
		get
		{
			return numeratorOffsetFieldSpecified;
		}
		set
		{
			numeratorOffsetFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int AbsoluteDenominator
	{
		get
		{
			return absoluteDenominatorField;
		}
		set
		{
			absoluteDenominatorField = value;
		}
	}

	[XmlIgnore]
	public bool AbsoluteDenominatorSpecified
	{
		get
		{
			return absoluteDenominatorFieldSpecified;
		}
		set
		{
			absoluteDenominatorFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IncludesLastItemInRange
	{
		get
		{
			return includesLastItemInRangeField;
		}
		set
		{
			includesLastItemInRangeField = value;
		}
	}

	[XmlIgnore]
	public bool IncludesLastItemInRangeSpecified
	{
		get
		{
			return includesLastItemInRangeFieldSpecified;
		}
		set
		{
			includesLastItemInRangeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int TotalItemsInView
	{
		get
		{
			return totalItemsInViewField;
		}
		set
		{
			totalItemsInViewField = value;
		}
	}

	[XmlIgnore]
	public bool TotalItemsInViewSpecified
	{
		get
		{
			return totalItemsInViewFieldSpecified;
		}
		set
		{
			totalItemsInViewFieldSpecified = value;
		}
	}
}
