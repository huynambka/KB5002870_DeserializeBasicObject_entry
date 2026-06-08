namespace Cobalt.Serialization;

public abstract class ItemGroupReader
{
	public abstract int ItemGroupId { get; }

	public abstract bool MoreItems { get; }

	public abstract void EnsureFinished();
}
