using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200154C RID: 5452
	internal class SPObjectCachedItemWeakReference<T> : WeakReference where T : class
	{
		// Token: 0x0600DF64 RID: 57188 RVA: 0x00582A2C File Offset: 0x00580C2C
		public SPObjectCachedItemWeakReference(T item, int sizeofItemInBytes)
			: base(item, false)
		{
			if (item == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963262063U, ULSCat.msoulscat_WSS_ObjectCache, "target", typeof(ArgumentNullException));
			}
			this.Target = item;
			this.sizeInBytes = sizeofItemInBytes;
		}

		// Token: 0x1700447D RID: 17533
		// (get) Token: 0x0600DF65 RID: 57189 RVA: 0x00582A7F File Offset: 0x00580C7F
		public int SizeOfItemInBytes
		{
			get
			{
				return this.sizeInBytes;
			}
		}

		// Token: 0x04008C6B RID: 35947
		private int sizeInBytes;
	}
}
