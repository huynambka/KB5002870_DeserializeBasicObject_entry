using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPProcessContext : SPVolatileCache<object, object>
{
	private static SPReaderWriterLock s_Lock = new SPReaderWriterLock("Process Context Lock");

	private static SPProcessContext s_Current = new SPProcessContext();

	public static SPProcessContext Current => s_Current;

	public T Get<T>() where T : new()
	{
		using (s_Lock.AcquireUpgradableReaderLock())
		{
			Type typeFromHandle = typeof(T);
			T val = (T)base[typeFromHandle];
			if (val == null)
			{
				using (s_Lock.AcquireWriterLock())
				{
					val = (T)base[typeFromHandle];
					if (val == null)
					{
						val = new T();
						base[typeFromHandle] = val;
					}
				}
			}
			return val;
		}
	}

	private SPProcessContext()
		: base("Process Context")
	{
	}
}
