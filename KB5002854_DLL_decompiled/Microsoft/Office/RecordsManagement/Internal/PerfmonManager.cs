using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.RecordsManagement.Internal;

internal class PerfmonManager : IDisposable
{
	private ReaderWriterLock rwLock;

	private Dictionary<string, int> scopeToPerfmonInstanceMap;

	private POIDBase poid;

	private bool isDisposed;

	public PerfmonManager(POIDBase poid)
	{
		this.poid = poid;
		rwLock = new ReaderWriterLock();
		scopeToPerfmonInstanceMap = new Dictionary<string, int>();
	}

	public int PerfmonInstanceCreate(string displayName, Guid perfmonInstanceId)
	{
		string perfmonInstanceKey = getPerfmonInstanceKey(perfmonInstanceId);
		int value = 0;
		bool flag = false;
		rwLock.AcquireReaderLock(-1);
		try
		{
			flag = scopeToPerfmonInstanceMap.TryGetValue(perfmonInstanceKey, out value);
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		if (flag)
		{
			ULS.SendTraceTag(926298228u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Existing perfmon instance found in PerfmonManager.PerfmonInstanceCreate for web app (POID): {0} ({1})", displayName, poid.Id.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			rwLock.AcquireWriterLock(-1);
			try
			{
				if (!scopeToPerfmonInstanceMap.TryGetValue(perfmonInstanceKey, out value))
				{
					value = ULS.PerfmonInstanceCreate(poid, displayName);
					scopeToPerfmonInstanceMap.Add(perfmonInstanceKey, value);
				}
			}
			finally
			{
				rwLock.ReleaseWriterLock();
			}
		}
		return value;
	}

	public int PerfmonGetInstance(Guid perfmonInstanceId)
	{
		int value = 0;
		string perfmonInstanceKey = getPerfmonInstanceKey(perfmonInstanceId);
		rwLock.AcquireReaderLock(-1);
		try
		{
			if (!scopeToPerfmonInstanceMap.TryGetValue(perfmonInstanceKey, out value))
			{
				ULS.SendTraceTag(926298232u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Failed to get perfmon instance for perfmon instance id (POID): {0} ({1})", perfmonInstanceId.ToString(), poid.Id.ToString(CultureInfo.InvariantCulture));
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		return value;
	}

	public void PerfmonInstanceClose(Guid perfmonInstanceId)
	{
		int value = 0;
		string perfmonInstanceKey = getPerfmonInstanceKey(perfmonInstanceId);
		rwLock.AcquireWriterLock(-1);
		try
		{
			if (scopeToPerfmonInstanceMap.TryGetValue(perfmonInstanceKey, out value))
			{
				scopeToPerfmonInstanceMap.Remove(perfmonInstanceKey);
			}
			else
			{
				ULS.SendTraceTag(926298234u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Perfmon instance not found in PerfmonManager.PerfmonInstanceClose for perfmon instance id (POID): {0} ({1})", perfmonInstanceId, poid.Id.ToString(CultureInfo.InvariantCulture));
			}
		}
		finally
		{
			rwLock.ReleaseWriterLock();
		}
		if (value != 0)
		{
			ULS.PerfmonInstanceClose(value);
		}
	}

	~PerfmonManager()
	{
		dispose(isDisposing: false);
	}

	public void Dispose()
	{
		dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void dispose(bool isDisposing)
	{
		if (isDisposed)
		{
			return;
		}
		if (isDisposing)
		{
			rwLock.AcquireWriterLock(-1);
			try
			{
				foreach (int value in scopeToPerfmonInstanceMap.Values)
				{
					ULS.PerfmonInstanceClose(value);
				}
			}
			finally
			{
				rwLock.ReleaseWriterLock();
			}
		}
		isDisposed = true;
	}

	private string getPerfmonInstanceKey(Guid instanceId)
	{
		return poid.Id.ToString(CultureInfo.InvariantCulture) + ";" + instanceId.ToString();
	}
}
