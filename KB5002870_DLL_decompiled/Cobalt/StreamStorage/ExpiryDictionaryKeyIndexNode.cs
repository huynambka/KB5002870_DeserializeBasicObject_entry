using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.StreamStorage;

public class ExpiryDictionaryKeyIndexNode : StorageObjectNode
{
	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 37u);

	public override string FriendlyName => "ExpiryDictionaryKeyIndex";

	public override string DiagnosticNodeString => "ExpiryDictionaryKeyIndex";

	public ExpiryDictionaryKeyIndexNode(DataElementGraphUpdate update)
		: base(update)
	{
	}

	public ExpiryDictionaryKeyIndexNode(DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	public static void Register()
	{
		IndexNode.Register(new DataElementGraphNodeType(IdSpace.Core, 37u), (DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges) => new ExpiryDictionaryKeyIndexNode(id, metadata, edges));
	}
}
