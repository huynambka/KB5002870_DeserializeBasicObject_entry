using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001323 RID: 4899
	internal class SPProcessContext : SPVolatileCache<object, object>
	{
		// Token: 0x17003ADC RID: 15068
		// (get) Token: 0x0600C3FE RID: 50174 RVA: 0x004F1F77 File Offset: 0x004F0177
		public static SPProcessContext Current
		{
			get
			{
				return SPProcessContext.s_Current;
			}
		}

		// Token: 0x0600C3FF RID: 50175 RVA: 0x004F1F80 File Offset: 0x004F0180
		public T Get<T>() where T : new()
		{
			T t2;
			using (SPProcessContext.s_Lock.AcquireUpgradableReaderLock())
			{
				Type typeFromHandle = typeof(T);
				T t = (T)((object)base[typeFromHandle]);
				if (t == null)
				{
					using (SPProcessContext.s_Lock.AcquireWriterLock())
					{
						t = (T)((object)base[typeFromHandle]);
						if (t == null)
						{
							t = ((default(T) == null) ? new T() : default(T));
							base[typeFromHandle] = t;
						}
					}
				}
				t2 = t;
			}
			return t2;
		}

		// Token: 0x0600C400 RID: 50176 RVA: 0x004F2044 File Offset: 0x004F0244
		private SPProcessContext()
			: base("Process Context")
		{
		}

		// Token: 0x040072EE RID: 29422
		private static SPReaderWriterLock s_Lock = new SPReaderWriterLock("Process Context Lock");

		// Token: 0x040072EF RID: 29423
		private static SPProcessContext s_Current = new SPProcessContext();
	}
}
