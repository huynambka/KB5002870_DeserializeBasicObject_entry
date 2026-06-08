using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class FormServerPerfmonManager
{
	private int _totalsHandle;

	private Dictionary<string, int> _handles = new Dictionary<string, int>(StringComparer.Ordinal);

	private object _lockObject = new object();

	private bool _finalized;

	internal int this[string instanceName]
	{
		get
		{
			if (!_handles.TryGetValue(instanceName, out var value))
			{
				lock (_lockObject)
				{
					if (_finalized)
					{
						return 0;
					}
					if (!_handles.TryGetValue(instanceName, out value))
					{
						value = ULS.PerfmonInstanceCreate(POID.IpfsInstance_Obj, instanceName);
						_handles.Add(instanceName, value);
					}
				}
			}
			return value;
		}
	}

	internal int TotalsHandle
	{
		get
		{
			lock (_lockObject)
			{
				return _totalsHandle;
			}
		}
	}

	internal FormServerPerfmonManager()
	{
		_totalsHandle = ULS.PerfmonInstanceCreate(POID.IpfsInstance_Obj, "_Total");
	}

	~FormServerPerfmonManager()
	{
		int totalsHandle = _totalsHandle;
		_totalsHandle = 0;
		Thread.MemoryBarrier();
		lock (_lockObject)
		{
			ULS.PerfmonInstanceClose(totalsHandle);
			Dictionary<string, int> dictionary = new Dictionary<string, int>(_handles);
			_handles = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (int value in dictionary.Values)
			{
				ULS.PerfmonInstanceClose(value);
			}
			_finalized = true;
		}
	}

	internal Dictionary<string, int> CloneInstanceHandles()
	{
		lock (_lockObject)
		{
			return new Dictionary<string, int>(_handles, StringComparer.Ordinal);
		}
	}
}
