namespace Cobalt.Base;

public interface IObjectWithId<out TId>
{
	TId Id { get; }
}
