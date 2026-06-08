namespace Cobalt;

public interface ICommitBuffer
{
	bool HasBufferedChanges { get; }

	void Commit();

	void Clear();
}
