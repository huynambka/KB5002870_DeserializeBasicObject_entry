namespace AbsBlobStore;

public abstract class SerializationElementBase
{
	public abstract int ElementId { get; }

	public abstract void EnsureReadFinished();
}
