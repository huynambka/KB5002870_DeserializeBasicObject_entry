using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataRecordset
{
	private long id;

	private string name;

	private DataConnection connection;

	private string commandQuery;

	private bool refreshOverwriteAll;

	private DateTime lastRefreshTime;

	private bool hasRefreshTime;

	private Document document;

	private Dictionary<string, DataColumn> dataColumns;

	private RefreshKeyTypes refreshKeyType;

	private Dictionary<string, PrimaryKeyEntry> primaryKeyData;

	private Dictionary<long, DataBindings> pageToDataBindings;

	internal long ID => id;

	internal string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	internal DateTime LastRefreshTime
	{
		set
		{
			hasRefreshTime = true;
			lastRefreshTime = value;
		}
	}

	internal string Command
	{
		get
		{
			return commandQuery;
		}
		set
		{
			commandQuery = value;
		}
	}

	internal DataConnection Connection
	{
		get
		{
			return connection;
		}
		set
		{
			connection = value;
		}
	}

	internal bool OverwriteUserChanges
	{
		get
		{
			return refreshOverwriteAll;
		}
		set
		{
			refreshOverwriteAll = value;
		}
	}

	internal RefreshKeyTypes RefreshKeyType
	{
		get
		{
			return refreshKeyType;
		}
		set
		{
			if (refreshKeyType != value && primaryKeyData.Count > 0)
			{
				primaryKeyData.Clear();
			}
			refreshKeyType = value;
		}
	}

	internal Dictionary<string, PrimaryKeyEntry>.ValueCollection PrimaryKeyData => primaryKeyData.Values;

	internal Document OwnerDocument => document;

	internal Dictionary<string, DataColumn> DataColumns => dataColumns;

	internal DataRecordset(long recordsetID, Document parentDocument)
	{
		id = recordsetID;
		pageToDataBindings = new Dictionary<long, DataBindings>();
		dataColumns = new Dictionary<string, DataColumn>();
		document = parentDocument;
		refreshKeyType = RefreshKeyTypes.RowOrder;
		primaryKeyData = new Dictionary<string, PrimaryKeyEntry>();
	}

	internal static bool HiddenFlagInOptions(int recordsetOptions)
	{
		if ((recordsetOptions & 1) != 0)
		{
			return true;
		}
		return false;
	}

	internal bool DataBindingsExistForPage(Page page)
	{
		return pageToDataBindings.ContainsKey(page.ID);
	}

	internal bool DataBindingsExistForBackGroundPages(Page page)
	{
		for (Page backgroundPage = page.BackgroundPage; backgroundPage != null; backgroundPage = backgroundPage.BackgroundPage)
		{
			if (pageToDataBindings.ContainsKey(backgroundPage.ID))
			{
				return true;
			}
		}
		return false;
	}

	internal DataColumn AddDataColumn(string columnID)
	{
		DataColumn value = null;
		if (dataColumns.TryGetValue(columnID, out value))
		{
			throw new ArgumentException(null, "columnID");
		}
		DataColumn dataColumn = new DataColumn(columnID);
		dataColumns.Add(columnID, dataColumn);
		return dataColumn;
	}

	internal void AddShapeDataBinding(long pageID, long shapeID, long rowID)
	{
		DataBindings value = null;
		if (pageToDataBindings.TryGetValue(pageID, out value))
		{
			value.AddBinding(rowID, shapeID);
			return;
		}
		value = new DataBindings();
		value.AddBinding(rowID, shapeID);
		pageToDataBindings.Add(pageID, value);
	}

	internal PrimaryKeyEntry AddPrimaryKeyEntry(string columnID)
	{
		if (refreshKeyType != RefreshKeyTypes.PrimaryKey)
		{
			throw new InvalidOperationException(string.Empty);
		}
		if (primaryKeyData == null)
		{
			throw new InvalidOperationException(string.Empty);
		}
		if (primaryKeyData.ContainsKey(columnID))
		{
			throw new ArgumentException(null, "columnID");
		}
		PrimaryKeyEntry primaryKeyEntry = new PrimaryKeyEntry(columnID);
		primaryKeyData.Add(columnID, primaryKeyEntry);
		return primaryKeyEntry;
	}

	internal bool TryGetDataBindingsForPage(Page page, out DataBindings dataBindings)
	{
		dataBindings = null;
		return pageToDataBindings.TryGetValue(page.ID, out dataBindings);
	}

	internal bool HasRefreshTime(ref DateTime refreshTime)
	{
		if (hasRefreshTime)
		{
			refreshTime = lastRefreshTime;
		}
		return hasRefreshTime;
	}

	internal Dictionary<long, DataBindings> GetPageToDataBindingsMap()
	{
		return pageToDataBindings;
	}

	internal IEnumerator<DataColumn> GetColumns()
	{
		return dataColumns.Values.GetEnumerator();
	}
}
