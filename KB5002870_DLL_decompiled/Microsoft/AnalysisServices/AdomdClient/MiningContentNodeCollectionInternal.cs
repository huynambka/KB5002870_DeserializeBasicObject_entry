using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningContentNodeCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_MODEL_CONTENT";

	internal static string modelNameRest = "MODEL_NAME";

	internal static string treeOperationRest = "TREE_OPERATION";

	internal static string nodeTypeRest = "NODE_TYPE";

	internal static string nodeUniqueNameRest = "NODE_UNIQUE_NAME";

	private MiningModel parentMiningModel;

	private MiningContentNode parentNode;

	private MiningNodeTreeOpType operation = MiningNodeTreeOpType.TreeopSelf;

	public MiningContentNode this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			MiningContentNode miningContentNodeByRow = GetMiningContentNodeByRow(nestedDataset, base.Connection, row, parentMiningModel, base.Catalog, base.SessionId);
			if (miningContentNodeByRow != null && operation == MiningNodeTreeOpType.TreeopChildren)
			{
				miningContentNodeByRow.SetParentNode(parentNode);
			}
			return miningContentNodeByRow;
		}
	}

	public MiningContentNode this[string index]
	{
		get
		{
			MiningContentNode miningContentNode = Find(index);
			if (null == miningContentNode)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningContentNode;
		}
	}

	internal MiningContentNodeCollectionInternal(AdomdConnection connection, MiningModel parentMiningModel)
		: base(connection)
	{
		this.parentMiningModel = parentMiningModel;
		ListDictionary restrictions = new ListDictionary
		{
			{ modelNameRest, parentMiningModel.Name },
			{ nodeTypeRest, 1 }
		};
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningContentNode, schemaName, restrictions, isNestedSchema: true);
		Initialize(objectMetadataCache);
	}

	internal MiningContentNodeCollectionInternal(AdomdConnection connection, MiningModel parentMiningModel, string nodeUniqueName)
		: base(connection)
	{
		this.parentMiningModel = parentMiningModel;
		ListDictionary restrictions = new ListDictionary
		{
			{ modelNameRest, parentMiningModel.Name },
			{ nodeUniqueNameRest, nodeUniqueName }
		};
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningContentNode, schemaName, restrictions, isNestedSchema: true);
		Initialize(objectMetadataCache);
	}

	internal MiningContentNodeCollectionInternal(AdomdConnection connection, MiningContentNode parentNode, MiningNodeTreeOpType operation)
		: base(connection)
	{
		this.parentNode = parentNode;
		parentMiningModel = parentNode.ParentMiningModel;
		this.operation = operation;
		ListDictionary restrictions = new ListDictionary
		{
			{ modelNameRest, parentMiningModel.Name },
			{ nodeUniqueNameRest, parentNode.UniqueName },
			{
				treeOperationRest,
				(int)operation
			}
		};
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningContentNode, schemaName, restrictions, isNestedSchema: true);
		Initialize(objectMetadataCache);
	}

	public MiningContentNode Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningContentNode.miningContentNodeNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		MiningContentNode miningContentNodeByRow = GetMiningContentNodeByRow(nestedDataset, base.Connection, dataRow, parentMiningModel, base.Catalog, base.SessionId);
		if (miningContentNodeByRow != null && operation == MiningNodeTreeOpType.TreeopChildren)
		{
			miningContentNodeByRow.SetParentNode(parentNode);
		}
		return miningContentNodeByRow;
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningContentNodesEnumerator(this);
	}

	internal static MiningContentNode GetMiningContentNodeByRow(DataSet dataSet, AdomdConnection connection, DataRow row, MiningModel parentMiningModel, string catalog, string sessionId)
	{
		MiningContentNode result;
		if (row[0] is DBNull)
		{
			DataTable dataTable = dataSet.Tables[0];
			DataRowCollection rows = dataTable.Rows;
			int index = (int)row[1];
			DataRow miningContentNodeRow = rows[index];
			result = (MiningContentNode)(row[0] = new MiningContentNode(connection, miningContentNodeRow, parentMiningModel, catalog, sessionId));
		}
		else
		{
			result = (MiningContentNode)row[0];
		}
		return result;
	}

	internal override void CheckCache()
	{
	}
}
