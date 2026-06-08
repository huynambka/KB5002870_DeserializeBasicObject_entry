using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class HierarchyCollectionInternal : CacheBasedFilteredCollection
{
	private const string attrbHierRest = "HIERARCHY_ORIGIN";

	private const string attributeHierarchyFilterExpression = "( ((HIERARCHY_ORIGIN % 2) = 0) AND ( ( Convert(HIERARCHY_ORIGIN/ 2, 'System.Int32') % 2 ) = 1 ))";

	internal static string schemaName = "MDSCHEMA_HIERARCHIES";

	internal static string hierUNameRest = "HIERARCHY_UNIQUE_NAME";

	internal AdomdConnection connection;

	internal IDSFDataSet internalTableCollection;

	private Set axis;

	private Dimension parentDimension;

	private string cubeName;

	public Hierarchy this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (IsMetadata)
			{
				DataRow row = internalCollection[index];
				return GetHiearchyByRow(connection, row, parentDimension, base.Catalog, base.SessionId);
			}
			DataTable hierarchyTable = axis.AxisDataset[index];
			return new Hierarchy(connection, hierarchyTable, cubeName, axis.ParentAxis, index);
		}
	}

	public Hierarchy this[string index]
	{
		get
		{
			Hierarchy hierarchy = Find(index);
			if (null == hierarchy)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return hierarchy;
		}
	}

	public override int Count
	{
		get
		{
			if (IsMetadata)
			{
				return base.Count;
			}
			return internalTableCollection.Count;
		}
	}

	public override bool IsSynchronized => false;

	public override object SyncRoot
	{
		get
		{
			if (IsMetadata)
			{
				return base.SyncRoot;
			}
			return internalTableCollection.SyncRoot;
		}
	}

	private bool IsMetadata => axis == null;

	internal HierarchyCollectionInternal(AdomdConnection connection, Set axis, string cubeName)
		: base(connection)
	{
		this.connection = connection;
		this.axis = axis;
		this.cubeName = cubeName;
		internalTableCollection = axis.AxisDataset;
	}

	internal HierarchyCollectionInternal(AdomdConnection connection, Dimension parentDimension, bool isAttribute)
		: base(connection, InternalObjectType.InternalTypeHierarchy, parentDimension.ParentCube.metadataCache)
	{
		this.connection = connection;
		this.parentDimension = parentDimension;
		string text = null;
		if (isAttribute)
		{
			text = "( ((HIERARCHY_ORIGIN % 2) = 0) AND ( ( Convert(HIERARCHY_ORIGIN/ 2, 'System.Int32') % 2 ) = 1 ))";
		}
		Initialize((DataRow)((IAdomdBaseObject)parentDimension).MetadataData, text);
	}

	public Hierarchy Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		if (IsMetadata)
		{
			DataRow dataRow = FindObjectByName(index, (DataRow)((IAdomdBaseObject)parentDimension).MetadataData, Hierarchy.hierarchyNameColumn);
			if (dataRow == null && index == parentDimension.Name)
			{
				dataRow = FindObjectByName(null, (DataRow)((IAdomdBaseObject)parentDimension).MetadataData, Hierarchy.hierarchyNameColumn);
			}
			if (dataRow == null)
			{
				return null;
			}
			return GetHiearchyByRow(connection, dataRow, parentDimension, base.Catalog, base.SessionId);
		}
		if (Count == 0)
		{
			return null;
		}
		if (parentDimension == null)
		{
			parentDimension = this[0].ParentDimension;
		}
		Hierarchy hierarchy = parentDimension.hierarchies.Find(index);
		if (hierarchy != null && axis.AxisDataset.Contains(hierarchy.UniqueName))
		{
			return hierarchy;
		}
		return null;
	}

	public override IEnumerator GetEnumerator()
	{
		return new HierarchiesEnumerator(this);
	}

	public override void CopyTo(Array array, int index)
	{
		if (IsMetadata)
		{
			base.CopyTo(array, index);
		}
		else
		{
			internalTableCollection.CopyTo(array, index);
		}
	}

	internal static Hierarchy GetHiearchyByRow(AdomdConnection connection, DataRow row, Dimension parentDimension, string catalog, string sessionId)
	{
		return (Hierarchy)((!(row[0] is DBNull)) ? ((Hierarchy)row[0]) : (row[0] = new Hierarchy(connection, row, parentDimension, catalog, sessionId)));
	}
}
