using System.Collections.Specialized;
using System.Data;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class ListPartInterfaceBase
{
	protected WebPart myParentWebPart;

	protected int maxConnections;

	private int connectionCount;

	private ConnectionRunAt runAt;

	private string interfaceName;

	private string interfaceType;

	private string interfaceParameter;

	private string menuName;

	private string description;

	protected SPViewFieldCollection viewFieldsCache;

	protected SPList list;

	protected bool fViewAndDataMatch;

	public SPViewFieldCollection ViewFields
	{
		get
		{
			return viewFieldsCache;
		}
		set
		{
			viewFieldsCache = value;
		}
	}

	public SPList List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public int MaxConnections
	{
		get
		{
			return maxConnections;
		}
		set
		{
			maxConnections = value;
		}
	}

	public int ConnectionCount
	{
		get
		{
			return connectionCount;
		}
		set
		{
			connectionCount = value;
		}
	}

	public ConnectionRunAt RunAt
	{
		get
		{
			return runAt;
		}
		set
		{
			runAt = value;
		}
	}

	public string InterfaceName
	{
		get
		{
			return interfaceName;
		}
		set
		{
			interfaceName = value;
		}
	}

	public string InterfaceType
	{
		get
		{
			return interfaceType;
		}
		set
		{
			interfaceType = value;
		}
	}

	public string InterfaceParameter
	{
		get
		{
			return interfaceParameter;
		}
		set
		{
			interfaceParameter = value;
		}
	}

	public string MenuName
	{
		get
		{
			return menuName;
		}
		set
		{
			menuName = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public virtual void FireInitIfAppropriate()
	{
	}

	public virtual void FireMainIfAppropriate()
	{
	}

	public virtual InitEventArgs GetInitEventArgs()
	{
		return null;
	}

	public virtual void EnsureNecessaryFields()
	{
	}

	public static bool FieldShouldBeHidden(string fieldName)
	{
		if (!(fieldName == "SelectTitle") && !(fieldName == "Edit"))
		{
			return fieldName == "URLNoMenu";
		}
		return true;
	}

	protected void MatchViewToData(ref DataTable dataTable)
	{
		if (fViewAndDataMatch || dataTable == null || viewFieldsCache == null)
		{
			return;
		}
		DataColumnCollection columns = dataTable.Columns;
		StringCollection stringCollection = viewFieldsCache.ToStringCollection();
		if (stringCollection == null || columns == null)
		{
			return;
		}
		int num = 0;
		while (num < stringCollection.Count)
		{
			if (FieldShouldBeHidden(stringCollection[num]))
			{
				stringCollection.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		if (columns.Count > stringCollection.Count)
		{
			while (stringCollection.Count < columns.Count && columns.CanRemove(columns[stringCollection.Count]))
			{
				columns.RemoveAt(stringCollection.Count);
			}
		}
		fViewAndDataMatch = true;
	}
}
