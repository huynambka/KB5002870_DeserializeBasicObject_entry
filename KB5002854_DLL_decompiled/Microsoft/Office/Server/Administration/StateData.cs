using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Administration;

internal sealed class StateData
{
	private int _lockId;

	private readonly StateKey _key;

	private byte[] _data;

	public byte[] Bytes => _data;

	public int LockId => _lockId;

	public bool HasValidLock => LockId > 0;

	internal StateData(StateKey key, int lockId, byte[] data)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322934u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateData.StateData() Invalid key.");
			throw new ArgumentNullException("key");
		}
		_key = key;
		_lockId = lockId;
		_data = data;
	}
}
