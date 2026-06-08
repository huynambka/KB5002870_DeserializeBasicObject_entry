using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.StreamStorage;

public class ExpiryDictionaryTimeIndexNode : StorageObjectNode
{
	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 38u);

	public override string FriendlyName => "ExpiryDictionaryTimeIndex";

	public override string DiagnosticNodeString => "ExpiryDictionaryTimeIndex";

	public ExpiryDictionaryTimeIndexNode(DataElementGraphUpdate update)
		: base(update)
	{
	}

	public ExpiryDictionaryTimeIndexNode(DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	public static void Register()
	{
		IndexNode.Register(new DataElementGraphNodeType(IdSpace.Core, 38u), (DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges) => new ExpiryDictionaryTimeIndexNode(id, metadata, edges));
	}
}
