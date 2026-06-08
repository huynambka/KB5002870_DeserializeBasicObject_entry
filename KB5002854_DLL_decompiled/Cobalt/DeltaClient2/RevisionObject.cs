using System.Collections.Immutable;
using Cobalt.Base.IO;

namespace Cobalt.DeltaClient2;

public class RevisionObject
{
	public ObjectId Id { get; private set; }

	public Atom Data { get; private set; }

	public ImmutableList<ObjectId> References { get; private set; }

	public ImmutableList<CellId> CellReferences { get; private set; }

	public RevisionObject(ObjectId id, Atom data, ImmutableList<ObjectId> references, ImmutableList<CellId> cellReferences)
	{
		Id = id;
		Data = data;
		References = references;
		CellReferences = cellReferences;
	}
}
