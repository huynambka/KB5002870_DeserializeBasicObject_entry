using Cobalt.Serialization;

namespace Cobalt;

public abstract class SerializationElementProtocolReader : ProtocolReader
{
	public abstract SerializationReader SerializationReader { get; }
}
