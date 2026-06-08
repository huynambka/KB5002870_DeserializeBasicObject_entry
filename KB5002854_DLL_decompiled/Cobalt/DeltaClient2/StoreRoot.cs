using System.Collections.Generic;
using Cobalt.Base;

namespace Cobalt.DeltaClient2;

public class StoreRoot
{
	public static readonly StoreRoot Nil = new StoreRoot(ArrayGuid.Empty, new Dictionary<RootId, CellId>(0));

	public ArrayGuid SchemaId { get; private set; }

	public IDictionary<RootId, CellId> RootCells { get; private set; }

	public StoreRoot(ArrayGuid schemaId, IDictionary<RootId, CellId> rootCells)
	{
		SchemaId = schemaId;
		RootCells = rootCells;
	}

	public StoreRoot(ArrayGuid schemaId, RootId rootId, CellId rootCellId)
	{
		SchemaId = schemaId;
		RootCells = new Dictionary<RootId, CellId> { { rootId, rootCellId } };
	}
}
