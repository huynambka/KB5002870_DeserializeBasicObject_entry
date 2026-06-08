namespace Cobalt.Base;

public interface ITransacted<T>
{
	T Object { get; }

	void Commit();

	void Abort();
}
