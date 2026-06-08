using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("TestDataElement")]
public class TestDataElement : DataElement
{
	public class Builder : BuilderBase
	{
		public string Text { get; set; }

		public List<IndexNodeId> IndexNodeRefs { get; private set; }

		public List<DataElementId> DataElementRefs { get; private set; }

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			IndexNodeRefs = new List<IndexNodeId>();
			DataElementRefs = new List<DataElementId>();
		}

		public TestDataElement FinishBuild()
		{
			return new TestDataElement(base.DataElementGraphNodeId, SerialNumber, ImmutableList.CreateRange<IndexNodeId>((IEnumerable<IndexNodeId>)IndexNodeRefs), ImmutableList.CreateRange<DataElementId>((IEnumerable<DataElementId>)DataElementRefs), Text);
		}
	}

	private readonly ImmutableList<IndexNodeId> _indexNodeRefs;

	private readonly ImmutableList<DataElementId> _dataElementRefs;

	public string Text { get; private set; }

	public override ImmutableList<DataElementId> DataElementReferences => _dataElementRefs;

	public override ImmutableList<IndexNodeId> IndexNodeReferences => _indexNodeRefs;

	public TestDataElement(DataElementGraphNodeId id, SerialNumber serialNumber, ImmutableList<IndexNodeId> indexNodeRefs, ImmutableList<DataElementId> dataElementRefs, string text)
		: base(id, DataElementType.Test, serialNumber, SerialNumber.Nil, 0uL)
	{
		_indexNodeRefs = indexNodeRefs;
		_dataElementRefs = dataElementRefs;
		Text = text;
	}

	public TestDataElement(ImmutableList<IndexNodeId> indexNodeRefs, ImmutableList<DataElementId> dataElementRefs, string text)
		: base(DataElementGraphNodeId.New(), DataElementType.Test, SerialNumber.New(), SerialNumber.Nil, 0uL)
	{
		_indexNodeRefs = indexNodeRefs;
		_dataElementRefs = dataElementRefs;
		Text = text;
	}

	public TestDataElement(string text, params TestDataElement[] dataElementChildren)
		: base(DataElementGraphNodeId.New(), DataElementType.Test, SerialNumber.New(), SerialNumber.Nil, 0uL)
	{
		_indexNodeRefs = ImmutableList<IndexNodeId>.Empty;
		_dataElementRefs = ImmutableList.CreateRange<DataElementId>(dataElementChildren.Select((TestDataElement x) => x.Id));
		Text = text;
	}

	public static TestDataElement Deserialize(DataElementGraphNodeId id, SerialNumber serialNumber, TestDataElementElement testDataElementElement, Action<Atom> sensitiveData = null)
	{
		return new TestDataElement(id, serialNumber, testDataElementElement.ChildKeys, testDataElementElement.ChildDataElements, testDataElementElement.Text);
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new TestDataElementNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new TestNodeFromDataElementCreator(this);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		throw new NotImplementedException();
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		writer.Write(new TestDataElementElement
		{
			Text = Text,
			ChildKeys = _indexNodeRefs,
			ChildDataElements = _dataElementRefs
		});
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new TestDataElement(base.DataElementGraphNodeId, serialNumber, _indexNodeRefs, _dataElementRefs, Text);
	}
}
