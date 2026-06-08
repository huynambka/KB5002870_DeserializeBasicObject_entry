using System;

namespace Cobalt.StreamStorage;

public interface IObjectStorageUpdateTransaction : IDisposable
{
	void Commit();

	void Abort();
}
