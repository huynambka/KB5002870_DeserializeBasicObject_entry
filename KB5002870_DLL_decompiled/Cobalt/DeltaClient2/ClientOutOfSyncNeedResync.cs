using System;

namespace Cobalt.DeltaClient2;

public class ClientOutOfSyncNeedResync : Exception
{
	public ClientOutOfSyncNeedResync()
	{
	}

	public ClientOutOfSyncNeedResync(string message)
		: base(message)
	{
	}
}
