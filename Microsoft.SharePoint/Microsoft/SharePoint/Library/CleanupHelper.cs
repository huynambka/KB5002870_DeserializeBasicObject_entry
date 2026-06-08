using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x02002020 RID: 8224
	internal class CleanupHelper
	{
		// Token: 0x0601444A RID: 83018 RVA: 0x007D5F38 File Offset: 0x007D4138
		public static object CloseOrDispose(object obj, bool releaseComObject)
		{
			if (obj != null)
			{
				IClose close = obj as IClose;
				if (close != null)
				{
					close.Close();
				}
				else
				{
					IDisposable disposable = obj as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				if (releaseComObject && Marshal.IsComObject(obj))
				{
					Marshal.ReleaseComObject(obj);
				}
				obj = null;
			}
			return null;
		}
	}
}
