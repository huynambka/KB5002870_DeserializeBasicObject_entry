using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Server.Diagnostics;

internal class SharedServicesPerfmonManager
{
	private int m_TotalsHandle;

	private Dictionary<string, int> m_Handles = new Dictionary<string, int>();

	private object m_Lock = new object();

	private bool m_Finalized;

	public int this[string sspName]
	{
		get
		{
			if (!m_Handles.TryGetValue(sspName, out var value))
			{
				lock (m_Lock)
				{
					if (m_Finalized)
					{
						return 0;
					}
					if (!m_Handles.TryGetValue(sspName, out value))
					{
						value = ULS.PerfmonInstanceCreate(POID.SspInstance_Obj, sspName + " - " + AppDomain.CurrentDomain.FriendlyName);
						m_Handles.Add(sspName, value);
					}
				}
			}
			return value;
		}
	}

	public int TotalsHandle
	{
		get
		{
			lock (m_Lock)
			{
				return m_TotalsHandle;
			}
		}
	}

	public SharedServicesPerfmonManager()
	{
		m_TotalsHandle = ULS.PerfmonInstanceCreate(POID.SspInstance_Obj, "_Total - " + AppDomain.CurrentDomain.FriendlyName);
	}

	~SharedServicesPerfmonManager()
	{
		int totalsHandle = m_TotalsHandle;
		m_TotalsHandle = 0;
		Thread.MemoryBarrier();
		lock (m_Lock)
		{
			ULS.PerfmonInstanceClose(totalsHandle);
			Dictionary<string, int> dictionary = new Dictionary<string, int>(m_Handles);
			m_Handles = new Dictionary<string, int>();
			foreach (int value in dictionary.Values)
			{
				ULS.PerfmonInstanceClose(value);
			}
			m_Finalized = true;
		}
	}
}
