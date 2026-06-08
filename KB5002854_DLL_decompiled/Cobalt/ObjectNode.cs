using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;

namespace Cobalt;

public abstract class ObjectNode : CellGraphNode
{
	private readonly ObjectId _objectId;

	private CellNode _parentCell;

	private int _parentCellConnectCount;

	private bool _isLoaded;

	private bool _isLoading;

	private bool _isDelayLoadConfigured;

	public ObjectId ObjectId => _objectId;

	public CellNode ParentCell => _parentCell;

	internal ObjectLoadStateInternal PersistedObjectLoadState { get; set; }

	public ObjectLoadState LoadState => PersistedObjectLoadState;

	public ObjectChangeFrequency ChangeFrequency { get; set; }

	public string Description { get; set; }

	public abstract ICollection<ObjectNode> ChildObjects { get; }

	public abstract int CountOfChildObjects { get; }

	public abstract ICollection<CellNode> ChildCells { get; }

	public abstract int CountOfChildCells { get; }

	public virtual ClassIdTable OnDefineChildClassIdTable => null;

	protected bool IsDelayLoadConfigured => _isDelayLoadConfigured;

	public bool IsLoaded => _isLoaded;

	protected ObjectNode()
	{
		_objectId = ObjectId.New();
	}

	protected ObjectNode(ObjectId objectId)
	{
		_objectId = objectId;
	}

	public virtual CellNode OnCreateChildCellForLoad(CellId childCellId)
	{
		throw new ErrorExceptionTag(23659804u, base.TheCellGraph.SchemaError);
	}

	public virtual ObjectNode OnCreateChildObjectForLoad(ObjectId childObjectId, ObjectLoadState objectLoadState, int iChild)
	{
		return ParentCell.OnCreateChildNodeForLoad(this, childObjectId, objectLoadState);
	}

	public virtual bool OnIsOkChild(CellGraphNode node)
	{
		return true;
	}

	public abstract void OnSaveObject(ObjectSaveState objectSaveState);

	protected override void OnAfterConnect(NodeParent nodeParent)
	{
		if (nodeParent.TheKind != NodeParent.Kind.Node)
		{
			throw new CatastrophicBugException();
		}
		CellGraphNode node = nodeParent.Node;
		CellNode cellNode;
		if (node is ObjectNode)
		{
			ObjectNode objectNode = (ObjectNode)node;
			if (_parentCell != null && objectNode.ParentCell != null && _parentCell != objectNode.ParentCell)
			{
				throw new CatastrophicBugException("Object cannot belong to multiple cells");
			}
			cellNode = objectNode.ParentCell;
		}
		else
		{
			if (!(node is CellNode))
			{
				throw new CatastrophicBugException();
			}
			if (_parentCell != null && _parentCell != node)
			{
				throw new CatastrophicBugException("Object cannot belong to multiple cells");
			}
			cellNode = (CellNode)node;
		}
		if (cellNode != null)
		{
			ConnectToParentCell(cellNode);
		}
		base.OnAfterConnect(nodeParent);
	}

	protected override void OnAfterDisconnect(NodeParent nodeParent)
	{
		base.OnAfterDisconnect(nodeParent);
		if (_parentCell != null)
		{
			DisconnectFromParentCell();
		}
	}

	private void ConnectToParentCell(CellNode parentCell)
	{
		if (_parentCell != null && _parentCell != parentCell)
		{
			throw new InvalidOperationException("Objects can only be connected to a single cell");
		}
		bool flag = false;
		if (_parentCell == null)
		{
			parentCell.OnChildObjectConnect(this);
			_parentCell = parentCell;
			flag = true;
		}
		checked
		{
			_parentCellConnectCount++;
			if (!flag)
			{
				return;
			}
			foreach (ObjectNode childObject in ChildObjects)
			{
				childObject.ConnectToParentCell(parentCell);
			}
		}
	}

	private void DisconnectFromParentCell()
	{
		checked
		{
			_parentCellConnectCount--;
			if (_parentCellConnectCount >= 1)
			{
				return;
			}
			_parentCell.OnChildObjectDisconnect(this);
			_parentCell = null;
			foreach (ObjectNode childObject in ChildObjects)
			{
				childObject.DisconnectFromParentCell();
			}
		}
	}

	public override void DisconnectChild(CellGraphNode node)
	{
		if (node is ObjectNode)
		{
			if (ChildObjects.Contains((ObjectNode)node))
			{
				OnDerivedBeforeRemoveChild(node);
				InternalRemoveChildObjectFromChildList((ObjectNode)node);
				OnDerivedAfterRemoveChild(node);
			}
			return;
		}
		if (node is CellNode)
		{
			if (ChildCells.Contains((CellNode)node))
			{
				OnDerivedBeforeRemoveChild(node);
				InternalRemoveChildCellFromChildList((CellNode)node);
				OnDerivedAfterRemoveChild(node);
			}
			return;
		}
		throw new MissingCodeException();
	}

	protected override void OnBeforeChildConnect(CellGraphNode child)
	{
		if (!OnIsOkChild(child))
		{
			if (base.TheCellGraph != null)
			{
				throw new ErrorExceptionTag(23659805u, base.TheCellGraph.SchemaError);
			}
			throw new ErrorExceptionTag(23659806u, ErrorValue.FdaSchemaInvalid);
		}
	}

	public override void SetDirty()
	{
		if (!_isLoading)
		{
			base.SetDirty();
		}
	}

	protected override void SetTopologyDirty()
	{
		if (ParentCell != null)
		{
			ParentCell.BumpChangeCount();
		}
		base.SetTopologyDirty();
	}

	internal virtual void OnLoadChildEdges(ICollection<ObjectNode> childObjects, ICollection<CellNode> childCells)
	{
		_isLoaded = false;
		if (!_isDelayLoadConfigured)
		{
			EnsureLoaded();
		}
	}

	protected abstract void OnLoadNodeState();

	protected abstract void InternalRemoveChildObjectFromChildList(ObjectNode objectNode);

	protected abstract void InternalRemoveChildCellFromChildList(CellNode cellNode);

	protected void UpdateChildrenCore(IEnumerable<ObjectNode> desiredChildObjects, IEnumerable<CellNode> desiredChildCells, Action setChildLists)
	{
		EnumerableWithFastContains<ObjectNode> desiredChildObjectsFast = new EnumerableWithFastContains<ObjectNode>(desiredChildObjects);
		EnumerableWithFastContains<CellNode> desiredChildCellsFast = new EnumerableWithFastContains<CellNode>(desiredChildCells);
		EnumerableWithFastContains<ObjectNode> currentChildObjects = new EnumerableWithFastContains<ObjectNode>(ChildObjects);
		EnumerableWithFastContains<CellNode> currentChildCells = new EnumerableWithFastContains<CellNode>(ChildCells);
		IEnumerable<ObjectNode> enumerable;
		IEnumerable<ObjectNode> enumerable2;
		if (CountOfChildObjects == 0)
		{
			enumerable = desiredChildObjectsFast;
			enumerable2 = Enumerable.Empty<ObjectNode>();
		}
		else
		{
			enumerable = desiredChildObjectsFast.Where((ObjectNode desiredChild) => !currentChildObjects.Contains(desiredChild)).ToList();
			enumerable2 = ChildObjects.Where((ObjectNode child) => !desiredChildObjectsFast.Contains(child)).ToList();
		}
		IEnumerable<CellNode> enumerable3;
		IEnumerable<CellNode> enumerable4;
		if (CountOfChildCells == 0)
		{
			enumerable3 = desiredChildCellsFast;
			enumerable4 = Enumerable.Empty<CellNode>();
		}
		else
		{
			enumerable3 = desiredChildCellsFast.Where((CellNode desiredChild) => !currentChildCells.Contains(desiredChild)).ToList();
			enumerable4 = ChildCells.Where((CellNode child) => !desiredChildCellsFast.Contains(child)).ToList();
		}
		foreach (ObjectNode item in enumerable)
		{
			OnDerivedBeforeAddChild(item);
		}
		foreach (CellNode item2 in enumerable3)
		{
			OnDerivedBeforeAddChild(item2);
		}
		foreach (ObjectNode item3 in enumerable2)
		{
			OnDerivedBeforeRemoveChild(item3);
		}
		foreach (CellNode item4 in enumerable4)
		{
			OnDerivedBeforeRemoveChild(item4);
		}
		setChildLists();
		foreach (ObjectNode item5 in enumerable)
		{
			OnDerivedAfterAddChild(item5);
		}
		foreach (CellNode item6 in enumerable3)
		{
			OnDerivedAfterAddChild(item6);
		}
		foreach (ObjectNode item7 in enumerable2)
		{
			OnDerivedAfterRemoveChild(item7);
		}
		foreach (CellNode item8 in enumerable4)
		{
			OnDerivedAfterRemoveChild(item8);
		}
	}

	protected Type GetChildClassType(ulong classId)
	{
		if (!GetClassIdTableForChildren().LookupByItem2(classId, out var item))
		{
			throw new ErrorExceptionTag(23659807u, base.TheGraph.SchemaError);
		}
		return item;
	}

	protected ClassIdTable GetClassIdTableForChildren(bool fromParent = false)
	{
		for (ObjectNode objectNode = this; objectNode != null; objectNode = objectNode.Parents.FirstOrDefault() as ObjectNode)
		{
			if (!fromParent && objectNode.OnDefineChildClassIdTable != null)
			{
				return objectNode.OnDefineChildClassIdTable;
			}
			fromParent = false;
			if (objectNode.Parents.FirstOrDefault() is CellNode cellNode)
			{
				if (cellNode.OnDefineClassIdTable == null)
				{
					throw new InvalidOperationException("No IdNamespace defined for topology");
				}
				return cellNode.OnDefineClassIdTable;
			}
		}
		throw new InvalidOperationException("No IdNamespace defined for topology");
	}

	protected void SetDelayLoad()
	{
		_isDelayLoadConfigured = true;
	}

	protected void EnsureLoaded()
	{
		if (!_isLoaded && !_isLoading)
		{
			_isLoading = true;
			try
			{
				OnLoadNodeState();
			}
			finally
			{
				_isLoading = false;
			}
			_isLoaded = true;
		}
	}
}
