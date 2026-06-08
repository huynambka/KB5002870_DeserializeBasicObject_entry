using System;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class TestDataElementNode : DataElementNode, IEquatable<TestDataElementNode>
{
	private readonly DelayLoadedChildren<DataElementGraphNode> _children;

	public string Text { get; set; }

	public override int CountOfChildren => _children.Count;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 6000u);

	public override ulong SerializedSize
	{
		get
		{
			if (Text == null)
			{
				return 0uL;
			}
			return checked((ulong)Text.Length * 2);
		}
	}

	public TestDataElementNode(NewArgs newArgs = null)
		: base(newArgs)
	{
		_children = new DelayLoadedChildren<DataElementGraphNode>(this);
	}

	public TestDataElementNode(DataElementGraphNodeId id, string text, int refCount = 0)
		: this(new TestDataElement(id, SerialNumber.New(), ImmutableList<IndexNodeId>.Empty, ImmutableList<DataElementId>.Empty, text), refCount)
	{
		base.IsUnderConstruction = true;
	}

	public TestDataElementNode(string text, int refCount = 0)
		: this(new TestDataElement(DataElementGraphNodeId.New(), SerialNumber.New(), ImmutableList<IndexNodeId>.Empty, ImmutableList<DataElementId>.Empty, text), refCount)
	{
		base.IsUnderConstruction = true;
	}

	public TestDataElementNode(TestDataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
		Text = dataElement.Text;
		_children = new DelayLoadedChildren<DataElementGraphNode>(this, dataElement.References);
	}

	public void AddChild(DataElementGraphNode node)
	{
		_children.Add(node);
	}

	public bool Equals(TestDataElementNode other, bool checkSerialNumber)
	{
		if (other == null)
		{
			return false;
		}
		if (Id == other.Id && (!checkSerialNumber || base.SerialNumber == other.SerialNumber))
		{
			return Text.Equals(other.Text);
		}
		return false;
	}

	public TestDataElementNode WithChildren(params DataElementGraphNode[] children)
	{
		_children.AddRange(children);
		return this;
	}

	public bool Equals(TestDataElementNode other)
	{
		return Equals(other, checkSerialNumber: true);
	}

	public override string ToString()
	{
		return Text;
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		return _children.GetChild(index, onlyIfLoaded);
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		return _children.GetChildId(index);
	}

	public override int GetContentHash()
	{
		if (Text == null)
		{
			return 0;
		}
		return Text.GetHashCode();
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is TestDataElementNode testDataElementNode))
		{
			return false;
		}
		return Text.Equals(testDataElementNode.Text);
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		_children.ResolveDelayLoadedChildren(nodeGetter);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	protected override DataElement OnGetDataElement()
	{
		TestDataElement.Builder builder = new TestDataElement.Builder(Id.AsDataElementId, base.SerialNumber);
		builder.DataElementRefs.AddRange(from x in _children.ChildrenForceLoad.OfType<DataElementNode>()
			select x.Id.AsDataElementId);
		builder.IndexNodeRefs.AddRange(from x in _children.ChildrenForceLoad.OfType<IndexNode>()
			select x.Id.AsIndexNodeId);
		builder.Text = Text;
		return builder.FinishBuild();
	}
}
