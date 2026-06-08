using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt.CellStorage;

public sealed class ObjectPartition : ObjectPartitionBase
{
	public abstract class Data
	{
	}

	public class InlineData : Data
	{
		public Atom Data { get; private set; }

		public InlineData(Atom data)
		{
			Data = data;
		}
	}

	public class OdbData : Data
	{
		public ObjectDataBlobNode Node { get; private set; }

		public OdbData(ObjectDataBlobNode node)
		{
			Node = node;
		}
	}

	public IList<CellNodeX> CellReferences { get; private set; }

	public Data TheData { get; private set; }

	public ObjectPartition(ObjectPartitionId objectPartitionId, ImmutableList<ObjectId> objectReferences, IList<CellNodeX> cellReferences, Data theData, ObjectChangeFrequency objectChangeFrequency = ObjectChangeFrequency.Unknown)
		: base(objectPartitionId, objectReferences, objectChangeFrequency)
	{
		CellReferences = cellReferences;
		TheData = theData;
	}

	public ObjectPartition(ObjectStateInObjectGroup objectState, CellDataElementGraph graph)
		: base(objectState.ObjectPartitionId, objectState.ObjectRefs, objectState.ChangeFrequency)
	{
		ImmutableList<CellId> cellRefs = objectState.CellRefs;
		Func<CellId, CellNodeX> selector = (CellId x) => graph.GetNode<CellNodeX>(new DataElementGraphNodeId(x));
		CellReferences = ((IEnumerable<CellId>)cellRefs).Select(selector).ToList();
		ObjectStateInlinedData objectStateInlinedData = objectState as ObjectStateInlinedData;
		ObjectStateOdbData objectStateOdbData = objectState as ObjectStateOdbData;
		if (objectStateInlinedData != null)
		{
			TheData = new InlineData(objectStateInlinedData.Data);
			return;
		}
		if (objectStateOdbData != null)
		{
			TheData = new OdbData(graph.GetNode<ObjectDataBlobNode>(new DataElementGraphNodeId(objectStateOdbData.OdbId)));
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public ObjectPartition(ObjectId objectId, Atom theData, params ObjectId[] objectIds)
		: this(new ObjectPartitionId(objectId, PartitionId.Default), ImmutableList.Create<ObjectId>(objectIds), new CellNodeX[0], new InlineData(theData))
	{
	}

	public ObjectPartition(Atom theData)
		: this(ObjectId.New(), theData)
	{
	}

	public ObjectPartition(Atom theData, params CellNodeX[] childCells)
		: this(new ObjectPartitionId(ObjectId.New(), PartitionId.Default), ImmutableList<ObjectId>.Empty, childCells, new InlineData(theData))
	{
	}

	public ObjectPartition(Atom theData, params CellManifestNode[] childCells)
		: this(new ObjectPartitionId(ObjectId.New(), PartitionId.Default), ImmutableList<ObjectId>.Empty, childCells.Select((CellManifestNode x) => new CellNodeX(CellId.New()).WithChild(x)).ToArray(), new InlineData(theData))
	{
	}

	public ObjectPartition(ObjectPartition source, ObjectChangeFrequency objectChangeFrequency)
		: this(source.ObjectPartitionId, source.ObjectReferences, source.CellReferences, source.TheData, objectChangeFrequency)
	{
	}

	public override Atom GetData()
	{
		if (TheData is InlineData inlineData)
		{
			return inlineData.Data;
		}
		if (!(TheData is OdbData odbData))
		{
			throw new MissingCodeException();
		}
		return odbData.Node.Data;
	}

	public override IList<CellNodeX> GetCellReferences()
	{
		return CellReferences;
	}
}
