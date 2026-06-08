using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003521 RID: 13601
	internal sealed class HandleManager<T> where T : class
	{
		// Token: 0x0601FB5C RID: 129884 RVA: 0x00AFE4E3 File Offset: 0x00AFC6E3
		internal HandleManager()
		{
			this.handles = new List<T>();
		}

		// Token: 0x1700A31E RID: 41758
		internal T this[int handle]
		{
			get
			{
				if (handle > 0 && handle <= this.handles.Count)
				{
					return this.handles[handle - 1];
				}
				return default(T);
			}
		}

		// Token: 0x0601FB5E RID: 129886 RVA: 0x00AFE530 File Offset: 0x00AFC730
		internal int AllocHandle(T obj)
		{
			this.handles.Add(obj);
			return this.handles.Count;
		}

		// Token: 0x0601FB5F RID: 129887 RVA: 0x00AFE558 File Offset: 0x00AFC758
		internal void FreeHandle(int handle)
		{
			if (handle > 0 && handle <= this.handles.Count)
			{
				this.handles[handle - 1] = default(T);
			}
		}

		// Token: 0x04019EA2 RID: 106146
		private List<T> handles;
	}
}
