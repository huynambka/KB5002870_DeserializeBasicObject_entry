using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtColumnDefinitionCollection : IEnumerable
{
	protected const string WhereElementName = "Where";

	protected const string OrderByElementName = "OrderBy";

	internal const string EncodedId = "EncodedID";

	internal const string TypeId = "TypeId";

	internal const string TypeImage = "TypeImage";

	internal const string DocIcon = "DocIcon";

	internal const string Title = "Title";

	internal const string LastModified = "LastModified";

	internal const string CreatedBy = "CreatedBy";

	internal const string ItemLink = "ItemLink";

	internal const string Status = "Status";

	internal const string ParentObject = "Target";

	internal const string Category = "Category";

	internal const string ParentId = "ParentID";

	internal const string JobTitle = "Job Title";

	internal const string SourceUrls = "Source Urls";

	internal const string TargetUrl = "Target Url";

	internal const string SuccessUrls = "Successful Urls";

	internal const string FailedUrls = "Failed Urls";

	internal const string Instructions = "Recovery";

	private Dictionary<string, SPFieldType> ftypes = new Dictionary<string, SPFieldType>();

	private Dictionary<string, string> intlnames = new Dictionary<string, string>();

	private Dictionary<string, bool> filtable = new Dictionary<string, bool>();

	private Dictionary<string, bool> srtable = new Dictionary<string, bool>();

	private string ecbmenu = string.Empty;

	private int ecbmenunum;

	private int navColumnNumber;

	private int numberMandatoryColumns;

	protected Dictionary<string, SPFieldType> FldTypes => ftypes;

	protected Dictionary<string, string> InternalNames => intlnames;

	protected Dictionary<string, bool> Filterable => filtable;

	protected Dictionary<string, bool> Sortable => srtable;

	internal string MenuColumn
	{
		get
		{
			return ecbmenu;
		}
		set
		{
			ecbmenu = value;
		}
	}

	internal int MenuColumnNumber
	{
		get
		{
			return ecbmenunum;
		}
		set
		{
			ecbmenunum = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}

	internal int NavColumnNumber
	{
		get
		{
			return navColumnNumber;
		}
		set
		{
			navColumnNumber = value;
		}
	}

	internal Dictionary<string, SPFieldType>.KeyCollection ColumnNames => FldTypes.Keys;

	internal int MandatoryColumnCount
	{
		get
		{
			return numberMandatoryColumns;
		}
		set
		{
			numberMandatoryColumns = value;
		}
	}

	internal int Count => FldTypes.Count;

	internal string this[int index]
	{
		get
		{
			int num = 0;
			checked
			{
				if (index > Count - 1)
				{
					return string.Empty;
				}
				foreach (string columnName in ColumnNames)
				{
					if (num++ == index)
					{
						return columnName;
					}
				}
				return string.Empty;
			}
		}
	}

	internal SmtColumnDefinitionCollection()
	{
		AddMandatoryColumns();
	}

	protected int AddMandatoryColumns()
	{
		int num = 0;
		string text = "EncodedID";
		InternalNames.Add(text, text);
		FldTypes.Add(text, (SPFieldType)2);
		Filterable.Add(text, value: true);
		Sortable.Add(text, value: true);
		return MandatoryColumnCount = checked(num + 1);
	}

	protected void ClearMandatoryColumns()
	{
		InternalNames.Remove("EncodedID");
		FldTypes.Remove("EncodedID");
		Filterable.Remove("EncodedID");
		Sortable.Remove("EncodedID");
		MandatoryColumnCount = 0;
	}

	internal virtual bool IsFilterable(string columnName)
	{
		if (Filterable.ContainsKey(columnName))
		{
			return Filterable[columnName];
		}
		return false;
	}

	internal virtual bool IsSortable(string columnName)
	{
		if (Sortable.ContainsKey(columnName))
		{
			return Sortable[columnName];
		}
		return false;
	}

	internal SPFieldType GetColumnType(string columnName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (FldTypes.ContainsKey(columnName))
		{
			return FldTypes[columnName];
		}
		return (SPFieldType)24;
	}

	internal string GetInternalName(string externalName)
	{
		if (InternalNames.ContainsKey(externalName))
		{
			return InternalNames[externalName];
		}
		return string.Empty;
	}

	internal string GetExternalName(string internalName)
	{
		if (InternalNames.ContainsValue(internalName))
		{
			foreach (string key in InternalNames.Keys)
			{
				if (InternalNames[key].Equals(internalName))
				{
					return key;
				}
			}
		}
		return string.Empty;
	}

	public IEnumerator GetEnumerator()
	{
		return FldTypes.Keys.GetEnumerator();
	}

	internal bool AddFieldAsColumn(SPField fld)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (fld == null || fld.Hidden || string.IsNullOrEmpty(fld.Title) || InternalNames.ContainsKey(fld.Title))
		{
			return false;
		}
		InternalNames.Add(fld.Title, fld.InternalName);
		Filterable.Add(fld.Title, fld.Filterable);
		Sortable.Add(fld.Title, fld.Sortable);
		FldTypes.Add(fld.Title, fld.Type);
		return true;
	}
}
